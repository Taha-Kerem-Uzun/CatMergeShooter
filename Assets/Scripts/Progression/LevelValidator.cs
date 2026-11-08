using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace CatMerge {
public static class LevelValidator {
 public static List<string> Validate(LevelData l,bool requireCertificate=true){var e=new List<string>();if(!l){e.Add("Level missing");return e;}if(l.usePhysics)return PhysicsLevelValidator.Validate(l,requireCertificate);if(!l.useProgression)return e;if(l.layout==null||l.spawn==null||l.balance==null||l.stars==null||l.initialBoard==null||l.layout.modifiers==null||l.layout.mask==null){e.Add("Missing level data");return e;}var b=l.layout;if(l.levelNumber<1||l.levelNumber>400)e.Add("Invalid level number");if(l.chapterNumber!=(l.levelNumber-1)/10+1)e.Add("Invalid chapter number");
 var catalog=Resources.LoadAll<CatData>("Cats");for(int i=1;i<=6;i++){var cat=Array.Find(catalog,c=>c.level==i);if(!cat||(i<6&&(!cat.nextLevelCat||cat.nextLevelCat.level!=i+1)))e.Add("Cat catalog missing or broken upgrade at L"+i);}
 if(l.stars.twoStarsRemaining<0||l.stars.threeStarsRemaining>1||l.stars.twoStarsRemaining>l.stars.threeStarsRemaining)e.Add("Invalid star thresholds");
 if(l.objective==null)e.Add("Goal missing");else ValidateGoal(l.objective,e);
 if(l.spawn==null||l.spawn.weights==null||l.spawn.weights.Length!=6||l.spawn.weights.Any(w=>float.IsNaN(w)||float.IsInfinity(w)||w<0)||l.spawn.weights.Sum()<=0)e.Add("Spawn pool empty or invalid");else if(LevelBalanceCalculator.Expected(l.spawn)<=0)e.Add("ExpectedShotValue <= 0");
 if(l.spawn.bagSize<1||l.spawn.pityAfter<1)e.Add("Invalid bag settings");if(l.maximumShots>2000)e.Add("Shot budget exceeds safe limit");if(l.maximumShots<=0)e.Add("maximumShots <= 0");if(l.pressureThreshold<4)e.Add("Pressure threshold below 4");if(b.columns<4||b.rows<5||b.spacing<=0)e.Add("Invalid grid dimensions");if(l.initialBoard==null||l.initialBoard.Length>=b.columns*b.rows)e.Add("Board full or missing");else{
 var cells=new HashSet<Vector2Int>();foreach(var c in l.initialBoard){var cell=new Vector2Int(c.column,c.row);if(c.column<0||c.column>=b.columns||c.row<0||c.row>=b.rows||!cells.Add(cell))e.Add("Invalid board mask / duplicate cell");if(c.level<1||c.level>8)e.Add("Target cat level unavailable");if(b.top-c.row*b.spacing*.8660254f-b.spacing*.46f<=b.dangerLine)e.Add("Danger line already crossed");}
 if(b.mask==null||b.mask.Distinct().Count()!=b.mask.Length||b.mask.Any(c=>!cells.Contains(c))||b.mask.Length!=cells.Count)e.Add("Invalid board mask");var mods=new HashSet<Vector2Int>();foreach(var m in b.modifiers)if(!cells.Contains(m.Cell)||!mods.Add(m.Cell)||m.hits<=0||m.kind==BlockerKind.None||!Enum.IsDefined(typeof(BlockerKind),m.kind))e.Add("Invalid blocker layout");if(l.objective!=null&&l.objective.type==GoalType.ClearBlockers&&b.modifiers.Count(m=>m.kind==BlockerKind.Crate)<l.objective.amount)e.Add("Blocker goal impossible: insufficient crates");
 }
 if(l.balance!=null&&l.maximumShots<l.balance.recommendedShots*.8f)e.Add("Actual shots significantly below recommended");
 if(requireCertificate&&(l.solution==null||!l.solution.verified||l.solution.contentHash!=LevelSolver.Fingerprint(l)))e.Add("Missing or stale solution certificate; solvability not established");return e.Distinct().ToList();}
 static void ValidateGoal(GoalCondition g,List<string> e,int depth){if(g.type==GoalType.MultiGoal){e.Add("Nested MultiGoal is unsupported; use flat conditions");return;}ValidateGoal(g.AsGoal(),e,depth);}
 static void ValidateGoal(LevelGoal g,List<string> e,int depth=0){if(depth>4){e.Add("Goal tree too deep or cyclic");return;}if(!Enum.IsDefined(typeof(GoalType),g.type))e.Add("Unknown goal type");if(g.type==GoalType.ClearSpecificCats&&g.catLevel==8)e.Add("Target impossible: L8 cannot merge away");if(g.amount<=0)e.Add("Goal amount <= 0");if(g.catLevel<1||g.catLevel>8)e.Add("Target cat level unavailable");if((g.type==GoalType.CreateCat||g.type==GoalType.CreateMultipleCats)&&g.catLevel==1)e.Add("Target impossible: merge cannot create L1");if(g.type==GoalType.ComboGoal&&(g.amount<2||g.amount>5))e.Add("Combo goal impossible");if(g.type==GoalType.MultiGoal){if(g.children==null||g.children.Length<2)e.Add("Multi goal missing children");else foreach(var c in g.children){if(c==null)e.Add("Goal missing");else ValidateGoal(c,e,depth+1);}}}
 public static int EstimateMinimumActionsToComplete(LevelData l)=>l.usePhysics?PhysicsLevelValidator.EstimateMinimumActionsToComplete(l):Mathf.Max(1,Mathf.CeilToInt((float)l.balance.theoreticalShots));
 public static IEnumerable<string> Warnings(LevelData l){if(l.usePhysics){foreach(var warning in PuzzlePacing.Warnings(l,null))yield return warning;yield break;}if(l.maximumShots<l.balance.recommendedShots)yield return "Actual Shots below recommended value. Level may be unfair.";yield return "Difficulty is a design estimate, not a measured first-attempt win rate.";if(l.objective.type==GoalType.ReachScore)yield return "Score primitive value is a conservative heuristic; replay certificate establishes reachability.";}
}
}





