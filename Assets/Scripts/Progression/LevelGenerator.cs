using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace CatMerge {
public static class LevelGenerator {
 public static LevelData Generate(int number,GameBalanceConfig config,GridManager grid,float previous){var l=ScriptableObject.CreateInstance<LevelData>();l.name="Level"+number.ToString("000");l.useProgression=true;l.levelNumber=number;l.chapterNumber=(number-1)/10+1;l.seed=config.generationSeed+number*997;l.relief=number%10==6;l.milestone=number%10==0;l.satisfying=number%6==0||l.milestone;l.introduction=number==1||number==11||number==21||number==41||number==51||number==61||number==71||number==81;
 l.lesson=number<=10?"Basic merge + next cat":number<=20?"Aim, bounce, gentle pressure":number<=30?"Simple shapes + pressure":number<=40?"Board shapes":number<=50?"Locked cats":number<=60?"Crates":number<=70?"Ice cats":number<=80?"Multiple goals":number<=90?"Chain planning":"Mixed mechanics";
 int target=number<=5?2:number<=20?3:number<=60?(number%4==0?4:3):number<=120?(number%15==0?5:number%3==0?4:3):number<=220?(number%3==0?5:4):number%20==0?6:number%3==0?5:4;if(l.introduction)target=Math.Min(target,number<=30?3:4);
 l.targetCatLevel=target;l.targetCatAmount=1;l.objective=new LevelGoal{type=GoalType.CreateCat,catLevel=target,amount=1};if(number>20&&number%7==2)l.objective=new LevelGoal{type=GoalType.ReachScore,amount=number<=60?250:number<=120?600:number<=220?1000:1800,catLevel=target};
 if(number>40&&number%9==3)l.objective=new LevelGoal{type=GoalType.ClearSpecificCats,catLevel=Math.Min(3,target-1),amount=3};
 if(number>=81&&number%6==0)l.objective=new LevelGoal{type=GoalType.ComboGoal,amount=2,catLevel=target};
 if(number>=71&&number%10==4)l.objective=new LevelGoal{type=GoalType.MultiGoal,catLevel=target,children=new[]{new GoalCondition{type=GoalType.CreateCat,catLevel=target,amount=1},new GoalCondition{type=GoalType.ReachScore,catLevel=target,amount=250}}};
 if(number>=100&&number%11==0)l.objective=new LevelGoal{type=GoalType.CreateMultipleCats,catLevel=Math.Min(4,target),amount=2};
 if(l.objective.type==GoalType.CreateCat){l.objective.amount=number<=5?1:number<=120?(target>=5?1:2):number<=220?(target>=5?1:3):(target>=6?1:target==5?2:4);l.objective.type=l.objective.amount>1?GoalType.CreateMultipleCats:GoalType.CreateCat;}
 if(l.objective.type==GoalType.ClearSpecificCats&&number>120)l.objective.amount=9;
 if(l.objective.type==GoalType.MultiGoal&&number>220){l.objective.children[0].amount=2;l.objective.children[1].amount=1000;}
 if(number>=71&&number<=74)l.objective=new LevelGoal{type=GoalType.MultiGoal,catLevel=target,children=new[]{new GoalCondition{type=GoalType.CreateCat,catLevel=target,amount=1},new GoalCondition{type=GoalType.ReachScore,catLevel=target,amount=number<=72?100:500}}};
 if(number>=81&&number<=84)l.objective=new LevelGoal{type=GoalType.ComboGoal,catLevel=target,amount=2};
 int introStart=number>=81&&number<=84?81:number>=71&&number<=74?71:number>=61&&number<=64?61:number>=51&&number<=54?51:number>=41&&number<=44?41:number>=21&&number<=24?21:number>=11&&number<=14?11:0;if(introStart>0)l.lesson+=" / "+new[]{"Introduction","Practice","Use","Combine"}[number-introStart];
 l.targetCatAmount=l.objective.amount;
 l.spawn=LevelSpawnProfile.For(number,target);l.layout=new BoardLayoutData();l.layout.shape=number<=20?BoardShape.Rectangle:number<=30?(number%2==0?BoardShape.WideTop:BoardShape.Rectangle):(BoardShape)((number/3)%9);if(number>=21&&number<=24)l.layout.shape=BoardShape.WideTop;l.pressureEnabled=number>=11;l.pressureThreshold=config.difficulty.Threshold(number);float targetD=config.difficulty.Target(number,previous);
 string originalGoal=JsonUtility.ToJson(l.objective);
 for(int iteration=0;iteration<Mathf.Clamp(config.maximumAdjustments,1,10);iteration++){
  l.objective=JsonUtility.FromJson<LevelGoal>(originalGoal);if(iteration>=7&&l.objective.type==GoalType.CreateMultipleCats)l.objective.amount=Math.Max(1,l.objective.amount-1);l.seed=config.generationSeed+number*997+iteration*17;BuildLayout(l,config,iteration);l.balance.adjustmentIterations=iteration;LevelBalanceCalculator.Calculate(l,config,targetD);l.maximumShots=l.balance.recommendedShots+iteration*2;LevelBalanceCalculator.Calculate(l,config,targetD);
  float maxJump=number<=50?2:number<=150?3:4;if(number>1&&l.balance.difficultyScore>previous+maxJump){l.maximumShots+=Mathf.CeilToInt((l.balance.difficultyScore-previous-maxJump)/.04f)+1;LevelBalanceCalculator.Calculate(l,config,targetD);}
  var errors=LevelValidator.Validate(l,false);if(errors.Count>0)continue;l.solution=LevelSolver.Solve(l,grid,config.solverBeamWidth,config.solverShotLimit);if(l.solution.verified&&Mathf.Abs(l.balance.difficultyScore-targetD)<=config.difficultyTolerance){l.balance.warnings=LevelValidator.Warnings(l).ToArray();return l;}
 }
 UnityEngine.Object.DestroyImmediate(l);throw new InvalidOperationException("No verified solution for level "+number+" after "+config.maximumAdjustments+" bounded adjustments");
 }
 static void BuildLayout(LevelData l,GameBalanceConfig config,int attempt){int n=l.levelNumber;var bounds=config.difficulty.Density(n);float density=Mathf.Lerp(bounds.x,bounds.y,(l.relief||l.introduction)? .15f : .5f);density=Mathf.Max(bounds.x,density-attempt*.005f);int count=Mathf.RoundToInt(density*108);var map=new Dictionary<Vector2Int,int>();var candidates=new List<Vector2Int>();for(int r=0;r<7;r++)for(int c=0;c<9;c++)candidates.Add(new Vector2Int(c,r));
 // Rank shape positions, then reserve exposed matching pairs/chain pockets below them.
 float Rank(Vector2Int c){float x=Mathf.Abs(c.x-4);switch(l.layout.shape){case BoardShape.Triangle:return c.y*2+x;case BoardShape.Diamond:return Mathf.Abs(c.y-2)*2+x;case BoardShape.VShape:return Mathf.Abs(c.y-x)*2+c.y*.3f;case BoardShape.TwoIslands:return c.y*2+(c.x==4?20:0);case BoardShape.NarrowCenter:return c.y*2+x*2;case BoardShape.WideTop:return c.y*3+x*.1f;case BoardShape.EmptyCenter:return c.y*2+(c.x>=3&&c.x<=5?15:0);case BoardShape.Asymmetric:return c.y*2+c.x*.25f;default:return c.y*3;}}
 foreach(var c in candidates.OrderBy(Rank).Take(count))map[c]=1+(c.x/2+c.y/2+attempt)%Math.Min(3,Math.Max(2,l.targetCatLevel));
 int bottom=Math.Min(6,map.Keys.Max(c=>c.y)+1);int baseLevel=Math.Min(4,l.targetCatLevel-1);if(l.spawn.weights[baseLevel-1]<=0)baseLevel=Math.Min(3,baseLevel);
 // Two reachable pairs provide a fair foothold. Extra upper-level pairs create chain payoff.
 foreach(int x in new[]{2,5}){map[new Vector2Int(x,bottom)]=baseLevel;map[new Vector2Int(x+1,bottom)]=baseLevel;}
 if(l.satisfying||l.targetCatLevel>baseLevel+1||l.objective.type==GoalType.ComboGoal){map[new Vector2Int(2,bottom-1)]=baseLevel+1;map[new Vector2Int(3,bottom-1)]=baseLevel+1;if(l.targetCatLevel==6){map[new Vector2Int(1,bottom-1)]=5;map[new Vector2Int(1,bottom)]=5;}}
 // Keep requested density exact after adding teaching pockets; remove only farthest top filler.
 var reserved=new HashSet<Vector2Int>(map.Keys.Where(c=>c.y>=bottom-1&&c.x>=1&&c.x<=6));foreach(var c in map.Keys.Where(c=>!reserved.Contains(c)).OrderBy(c=>c.y).ThenBy(c=>c.x).ToArray()){if(map.Count<=count)break;map.Remove(c);}
 while(map.Count<count){var c=candidates.First(p=>!map.ContainsKey(p));map[c]=1+(c.x+c.y)%3;}
 var mods=new List<BoardModifier>();BlockerKind kind=n>=61&&n%3==1?BlockerKind.Ice:n>=51&&n%3==0?BlockerKind.Crate:n>=41?BlockerKind.Locked:BlockerKind.None;if(n>=41&&n<=44)kind=BlockerKind.Locked;if(n>=51&&n<=54)kind=BlockerKind.Crate;if(n>=61&&n<=64)kind=BlockerKind.Ice;
 if(n<=220&&(l.objective.type==GoalType.ComboGoal||l.objective.type==GoalType.MultiGoal))kind=BlockerKind.None;int budget=kind==BlockerKind.None?0:l.introduction?1:n<=100?2:n<=220?3:4;if(n==42||n==52||n==62)budget=Math.Min(1,budget);if(attempt>4&&budget>0)budget=Math.Max(1,budget-1);
 foreach(var c in map.Keys.Where(c=>c.x==0||c.x==8).OrderByDescending(c=>c.y).Take(budget))mods.Add(new BoardModifier{column=c.x,row=c.y,kind=kind,hits=kind==BlockerKind.Ice?2:1});
 if(n>=51&&n%13==0){if(mods.Count==0){var c=map.Keys.First();mods.Add(new BoardModifier{column=c.x,row=c.y,kind=BlockerKind.Crate,hits=1});}for(int i=0;i<mods.Count;i++){var m=mods[i];m.kind=BlockerKind.Crate;m.hits=1;mods[i]=m;}l.objective=new LevelGoal{type=GoalType.ClearBlockers,amount=1,catLevel=l.targetCatLevel};}
 l.layout.modifiers=mods.ToArray();l.initialBoard=map.OrderBy(p=>p.Key.y).ThenBy(p=>p.Key.x).Select(p=>new InitialCat(p.Key.x,p.Key.y,p.Value)).ToArray();l.layout.mask=l.initialBoard.Select(c=>new Vector2Int(c.column,c.row)).ToArray();
 }
}
}






