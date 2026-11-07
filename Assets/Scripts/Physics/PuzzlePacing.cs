using System;
using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public static class PuzzlePacing {
 public static void Apply(LevelData level,PhysicsBalanceConfig config=null){int n=level.levelNumber;level.tutorial=n==1;level.pressureEnabled=n!=1;level.missesPerPressureEvent=n==1?4:n<=5?3:2;if(n==1){level.physicsPuzzle.minimumMeaningfulActions=1;level.physicsPuzzle.estimatedMinimumActions=1;level.physicsPuzzle.estimatedDurationSeconds=20;level.physicsPuzzle.startingBoardMergePotential=1;level.physicsPuzzle.comboPotential=1;return;}
 var p=level.physicsPuzzle;int basis=n<=30?1:n<=120?2:n<=220?3:4;bool advanced=n>=6||n==3||n==5;bool chainIntro=n==6||n==10;int lanes=3;var cats=new List<PhysicsCatSpawn>();
 for(int i=0;i<lanes;i++){float x=(i-1)*2.8f;cats.Add(new PhysicsCatSpawn(x,1.4f,basis));cats.Add(new PhysicsCatSpawn(x,2.34f,basis));if(advanced)cats.Add(new PhysicsCatSpawn(x+.83f,1.87f,basis+1));}
 if(chainIntro)cats.Add(new PhysicsCatSpawn(-3.63f,1.87f,basis+1));
 // Separated upper context islands do not begin with a matching triple.
 for(int i=0;i<7;i++)cats.Add(new PhysicsCatSpawn(-3.9f+i*1.28f,5.3f,1+i%4));
 p.cats=cats.ToArray();p.obstacles=n==4?new[]{new PhysicsObstacleSpawn{position=new Vector2(.1f,-.3f),size=new Vector2(1.3f,.35f)}}:Array.Empty<PhysicsObstacleSpawn>();
 var opening=new List<int>();for(int i=0;i<3;i++){opening.Add(basis);if(advanced&&!(chainIntro&&i==0))opening.Add(basis+1);}for(int i=0;i<12;i++)opening.Add(i%2==0?basis:basis+1);p.openingCats=opening.ToArray();
 level.objective=advanced?new LevelGoal{type=GoalType.MultiGoal,children=new[]{new GoalCondition{type=GoalType.CreateCat,catLevel=basis+1,amount=3},new GoalCondition{type=GoalType.CreateCat,catLevel=basis+2,amount=n>=6?3:1}}}:new LevelGoal{type=GoalType.CreateCat,catLevel=basis+1,amount=3};
 if(n==9)level.objective.children=new[]{new GoalCondition{type=GoalType.CreateCat,catLevel=basis+1,amount=3},new GoalCondition{type=GoalType.CreateCat,catLevel=basis+2,amount=3},new GoalCondition{type=GoalType.ReachScore,amount=1050}};
 level.targetCatLevel=advanced?basis+2:basis+1;level.targetCatAmount=3;level.maximumShots=n<=5?16:n<=30?22:24;
 int range=n<=5?1:n<=10?2:n<=30?3:4;p.minimumMeaningfulActions=config&&config.minimumActionsByLevelRange.Length>range?config.minimumActionsByLevelRange[range]:n<=5?3:n<=10?5:6;p.estimatedMinimumActions=advanced?(chainIntro?5:n>=6?6:4):3;p.startingBoardMergePotential=3;p.oneShotCompletionRisk=false;p.expectedMisses=n<=5?1:2;p.expectedPressureRows=p.expectedMisses/level.missesPerPressureEvent;p.comboPotential=advanced?2:1;p.estimatedDurationSeconds=n<=5?45:n<=10?70:95;
 p.parShots=p.estimatedMinimumActions;p.parMerges=advanced?(n>=6?6:4):3;p.parCombo=advanced?2:1;p.parScore=advanced?1200:300;p.suggestedDirection=(new Vector2(-2.8f,1.4f)-level.layout.launcher).normalized;
 CozyComboLayout.Apply(level);
 level.lesson=new[]{"Aim, push, and make three merges","Build L2 cats, then push them into L3","Bank around the deflector; make three merges","Merge protects the board; a miss brings more cats","Build three L3 cats; look for a chain","Find open lanes and reposition cats","Control the board: misses bring new cats","Create L3 cats and reach the score target","Soft milestone: set up a double combo"}[Math.Min(8,n-2)];
 }
 // Pacing estimate is a design heuristic, not a proof of a global minimum.
 // The physical solver separately samples all direct/bank angles for one-shot wins.
 public static int EstimateMinimumActionsToComplete(LevelData l)=>l.tutorial||l.physicsPuzzle.oneShotCompletionRisk||OpeningPotential.CouldFinishInOneShot(l)?1:Math.Max(1,l.physicsPuzzle.estimatedMinimumActions);
 public static List<string> Warnings(LevelData l,PhysicsBalanceConfig c){var result=new List<string>();var p=l.physicsPuzzle;if(!l.tutorial&&(OpeningPotential.CouldFinishInOneShot(l)||p.oneShotCompletionRisk||p.estimatedMinimumActions<=1))result.Add("ONE_SHOT_COMPLETION_RISK");if(p.startingBoardMergePotential>0&&p.estimatedMinimumActions<=1)result.Add("STARTING_BOARD_TOO_CLOSE_TO_OBJECTIVE");if(!l.tutorial&&l.maximumShots>p.estimatedMinimumActions*8)result.Add("OBJECTIVE_TOO_SMALL_FOR_SHOT_BUDGET");if(c&&c.PressureCount(l.levelNumber)>3&&l.levelNumber<=30)result.Add("PRESSURE_TOO_AGGRESSIVE");foreach(var cat in p.cats)if(cat.position.y-.46f<(c?c.dangerLine:-4.6f)+1){result.Add("DANGER_LINE_TOO_CLOSE");break;}if(p.comboPotential<2&&!l.tutorial)result.Add("NO_COMBO_OPPORTUNITY");if(p.certificate!=null&&p.certificate.verified&&p.certificate.shotsUsed<p.minimumMeaningfulActions)result.Add("BELOW_MEANINGFUL_ACTION_TARGET");return result;}
}
}
