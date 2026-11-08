using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace CatMerge {
public static class ProgressionRules {
 public static List<Vector2Int> Group(GridManager grid,Dictionary<Vector2Int,int> nodes,Dictionary<Vector2Int,BoardModifier> modifiers,Vector2Int start){var list=new List<Vector2Int>();if(!nodes.TryGetValue(start,out int level)||modifiers.ContainsKey(start))return list;var queue=new Queue<Vector2Int>();var visited=new HashSet<Vector2Int>{start};queue.Enqueue(start);while(queue.Count>0){var c=queue.Dequeue();list.Add(c);foreach(var n in grid.Neighbors(c))if(nodes.TryGetValue(n,out int v)&&v==level&&!modifiers.ContainsKey(n)&&visited.Add(n))queue.Enqueue(n);}return list;}
 public static Vector2Int Center(GridManager grid,List<Vector2Int> cells){Vector2 center=Vector2.zero;foreach(var c in cells)center+=grid.Position(c);center/=cells.Count;float best=float.MaxValue;var result=cells[0];foreach(var c in cells){float d=(grid.Position(c)-center).sqrMagnitude;if(d<best){best=d;result=c;}}return result;}
 public static List<Vector2Int> Damage(Dictionary<Vector2Int,BoardModifier> modifiers,IEnumerable<Vector2Int> targets){var crates=new List<Vector2Int>();foreach(var c in targets.Distinct()){if(!modifiers.TryGetValue(c,out var mod))continue;mod.hits--;if(mod.hits>0)modifiers[c]=mod;else{modifiers.Remove(c);if(mod.kind==BlockerKind.Crate)crates.Add(c);}}return crates;}
 public static int Pressure(int pressure,int combo)=>combo>1?0:combo==1?Math.Max(0,pressure-2):pressure+1;
 public static int Score(int level)=>new[]{0,100,250,500,1000,2000,4000,6500,10000}[level];
 public static int RowCat(int seed,int row,int column){uint x=(uint)(seed+row*7919+column*104729);x^=x<<13;x^=x>>17;x^=x<<5;return (int)(x%3)+1;}
}
public sealed class LevelSimulation {
 public Dictionary<Vector2Int,int> nodes=new Dictionary<Vector2Int,int>();public Dictionary<Vector2Int,BoardModifier> modifiers=new Dictionary<Vector2Int,BoardModifier>();public GoalProgress progress=new GoalProgress();public int pressure,rowsAdded,shots,merges;public bool failed;public List<SolutionShot> path=new List<SolutionShot>();
 public LevelSimulation(LevelData level){foreach(var c in level.initialBoard)nodes.Add(new Vector2Int(c.column,c.row),c.level);foreach(var m in level.layout.modifiers)modifiers.Add(m.Cell,m);}
 LevelSimulation(){}
 public LevelSimulation Clone()=>new LevelSimulation{nodes=new Dictionary<Vector2Int,int>(nodes),modifiers=new Dictionary<Vector2Int,BoardModifier>(modifiers),progress=progress.Clone(),pressure=pressure,rowsAdded=rowsAdded,shots=shots,merges=merges,failed=failed,path=new List<SolutionShot>(path)};
 public bool Landing(GridManager grid,Vector2 origin,Vector2 direction,out Vector2Int cell,out Vector2Int? contact){cell=default;contact=null;for(int i=0;i<10;i++){var hit=ShotGeometry.Cast(grid,nodes.Keys,origin,direction,100);if(hit.wall){direction.x=-direction.x;origin=hit.point+direction*.001f;continue;}contact=hit.cell;float best=float.MaxValue;bool found=false;foreach(var c in contact.HasValue?grid.Neighbors(contact.Value):grid.Cells()){if(nodes.ContainsKey(c)||(!contact.HasValue&&c.y!=0))continue;float d=(grid.Position(c)-hit.point).sqrMagnitude;if(d<best){best=d;cell=c;found=true;}}return found;}return false;}
 public bool Step(LevelData level,GridManager grid,int cat,Vector2 direction){if(failed||shots>=level.maximumShots)return false;if(!Landing(grid,level.layout.launcher,direction,out var cell,out var contact))return false;
 shots++;path.Add(new SolutionShot{direction=direction,catLevel=cat});if(contact.HasValue){foreach(var removed in ProgressionRules.Damage(modifiers,new[]{contact.Value})){nodes.Remove(removed);progress.blockers++;}}
 nodes.Add(cell,cat);int combo=0;
 while(nodes.TryGetValue(cell,out int current)&&current<8){var group=ProgressionRules.Group(grid,nodes,modifiers,cell);if(group.Count<3)break;cell=ProgressionRules.Center(grid,group);combo++;merges++;progress.cleared[current]+=group.Count;progress.created[current+1]++;progress.score+=ProgressionRules.Score(current)*combo;progress.highestCombo=Math.Max(progress.highestCombo,combo);
 var around=group.SelectMany(c=>grid.Neighbors(c)).Where(c=>!group.Contains(c)).ToArray();foreach(var removed in ProgressionRules.Damage(modifiers,around)){nodes.Remove(removed);progress.blockers++;}foreach(var c in group)nodes.Remove(c);nodes[cell]=current+1;
 }
 if(progress.Complete(level.objective))return true;
 if(level.pressureEnabled){pressure=ProgressionRules.Pressure(pressure,combo);if(pressure>=level.pressureThreshold){pressure=0;rowsAdded++;var moved=new Dictionary<Vector2Int,int>();foreach(var p in nodes){var c=p.Key+Vector2Int.up;if(!grid.Valid(c)){failed=true;return true;}moved[c]=p.Value;}nodes=moved;modifiers=modifiers.ToDictionary(p=>p.Key+Vector2Int.up,p=>{var m=p.Value;m.row++;return m;});for(int x=0;x<grid.columns;x++)nodes.Add(new Vector2Int(x,0),ProgressionRules.RowCat(level.seed,rowsAdded,x));}}
 foreach(var c in nodes.Keys)if(grid.Position(c).y-grid.spacing*.46f<=level.layout.dangerLine)failed=true;
 if(shots>=level.maximumShots)failed=true;return true;
 }
 public float Value(LevelData level){float v=progress.Fraction(level.objective)*10000+progress.score*.015f+merges*18-nodes.Count*2-pressure*3;foreach(var p in nodes){if(modifiers.ContainsKey(p.Key))continue;v+=p.Value*.1f;}return v;}
}
public static class LevelSolver {
 public static SolutionCertificate Solve(LevelData level,GridManager grid,int width,int shotLimit){var bag=new WeightedCatBag(level.spawn,level.seed);var spawn=new int[level.maximumShots];for(int i=0;i<spawn.Length;i++)spawn[i]=bag.Next();var beam=new List<LevelSimulation>{new LevelSimulation(level)};
 for(int step=0;step<Math.Min(shotLimit,spawn.Length);step++){var candidates=new List<LevelSimulation>();foreach(var state in beam){var seen=new HashSet<Vector2Int>();var directions=new List<Vector2>();for(int angle=-74;angle<=74;angle+=4){float a=angle*Mathf.Deg2Rad;directions.Add(new Vector2(Mathf.Sin(a),Mathf.Cos(a)));}
 // Exact directions toward exposed free hex neighbors improve narrow pocket coverage.
 foreach(var c in state.nodes.Keys)foreach(var n in grid.Neighbors(c))if(!state.nodes.ContainsKey(n)){var d=(grid.Position(n)-level.layout.launcher).normalized;if(d.y>=.2f)directions.Add(d);}
 foreach(var direction in directions){if(!state.Landing(grid,level.layout.launcher,direction,out var landing,out var contact)||!seen.Add(landing))continue;var next=state.Clone();if(!next.Step(level,grid,spawn[step],direction))continue;if(next.progress.Complete(level.objective))return new SolutionCertificate{verified=true,contentHash=Fingerprint(level),shots=next.path.ToArray(),score=next.progress.score,highestCombo=next.progress.highestCombo};if(!next.failed)candidates.Add(next);}}
 beam=candidates.OrderByDescending(s=>s.Value(level)).Take(width).ToList();if(beam.Count==0)break;}
 return new SolutionCertificate();
 }
 public static bool Replay(LevelData level,GridManager grid){if(level.solution==null||!level.solution.verified||level.solution.contentHash!=Fingerprint(level))return false;var state=new LevelSimulation(level);var bag=new WeightedCatBag(level.spawn,level.seed);foreach(var shot in level.solution.shots){int cat=bag.Next();if(cat!=shot.catLevel||!state.Step(level,grid,cat,shot.direction))return false;if(state.progress.Complete(level.objective))return true;if(state.failed)return false;}return false;}
 public static string Fingerprint(LevelData l){var copy=JsonUtility.ToJson(new CertificateInput(l));using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(copy))).Replace("-","");}
 [Serializable]class CertificateInput {public int shots,seed;public bool pressure;public int threshold;public InitialCat[] board;public BoardLayoutData layout;public LevelSpawnProfile spawn;public LevelGoal goal;public CertificateInput(LevelData l){shots=l.maximumShots;seed=l.seed;pressure=l.pressureEnabled;threshold=l.pressureThreshold;board=l.initialBoard;layout=l.layout;spawn=l.spawn;goal=l.objective;}}
}
}
