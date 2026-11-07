using System;
using UnityEngine;
namespace CatMerge {
public static class LevelBalanceCalculator {
 public static double BaseValue(int level)=>Math.Pow(3,level-1);
 public static double Expected(LevelSpawnProfile profile){double total=0,value=0;for(int i=0;i<profile.weights.Length;i++){total+=profile.weights[i];value+=profile.weights[i]*BaseValue(i+1);}return total>0?value/total:0;}
 public static double Primitive(GoalCondition g)=>Primitive(g.AsGoal());
 public static double Primitive(LevelGoal g){switch(g.type){case GoalType.ReachScore:return g.amount/100.0*3;case GoalType.ComboGoal:return BaseValue(g.amount+1);case GoalType.ClearBlockers:return g.amount*3;case GoalType.ClearSpecificCats:return BaseValue(g.catLevel)*g.amount;case GoalType.MultiGoal:double sum=0;foreach(var c in g.children)sum+=Primitive(c);return sum;default:return BaseValue(g.catLevel)*g.amount;}}
 public static void Calculate(LevelData l,GameBalanceConfig config,float target){var b=l.balance;int n=l.levelNumber;b.primitiveGoalValue=Primitive(l.objective);b.initialPrimitiveValue=0;foreach(var c in l.initialBoard)b.initialPrimitiveValue+=BaseValue(c.level);
 // Credit only a capped portion of eligible starting mass; spatial loss is validated by replay.
 b.expectedShotValue=Expected(l.spawn);double eligible=0;foreach(var c in l.initialBoard)if(c.level<l.objective.HighestCat())eligible+=BaseValue(c.level);double creditCap=n<=30?0:n<=120?.5:n<=220?.65:.8;b.initialBoardCredit=l.objective.type==GoalType.ReachScore?0:Math.Min(eligible,b.primitiveGoalValue*creditCap);b.requiredPrimitiveValue=Math.Max(0,b.primitiveGoalValue-b.initialBoardCredit);b.theoreticalShots=b.requiredPrimitiveValue/Math.Max(.0001,b.expectedShotValue);b.targetFirstAttemptWinRate=n<=20?new Vector2(.9f,1):n<=60?new Vector2(.8f,.9f):n<=120?new Vector2(.7f,.85f):n<=220?new Vector2(.6f,.75f):n<=320?new Vector2(.5f,.65f):new Vector2(.4f,.6f);b.efficiency=config.difficulty.Efficiency(n);b.safetyMargin=config.difficulty.Safety(n);b.blockerPenalty=l.layout.modifiers.Length*1.5f;b.boardDensity=l.initialBoard.Length/(float)(l.layout.columns*l.layout.rows);b.complexityPenalty=(int)l.layout.shape*.35f+(l.objective.type==GoalType.MultiGoal?3:0);b.safetyBuffer=n<=30?7:n<=100?5:3;
 int raw=(int)Math.Ceiling(b.theoreticalShots*b.efficiency+b.blockerPenalty+b.complexityPenalty+b.safetyBuffer);b.recommendedShots=Math.Max(n<=30?config.minimumShotsEarly:config.minimumShotsLate,(int)Math.Ceiling(raw*b.safetyMargin));b.targetDifficulty=target;
 float midpoint=(config.difficulty.Density(n).x+config.difficulty.Density(n).y)/2;
 b.difficultyScore=Mathf.Clamp(target+(b.boardDensity-midpoint)*20+b.complexityPenalty*.1f+b.blockerPenalty*.1f+Mathf.Max(0,b.recommendedShots-l.maximumShots)*.5f-(Mathf.Max(0,l.maximumShots-b.recommendedShots)*.04f),1,100);
 }
}
}



