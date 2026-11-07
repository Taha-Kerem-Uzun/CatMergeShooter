using System;
using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public enum GoalType { CreateCat, CreateMultipleCats, ReachScore, ClearSpecificCats, ComboGoal, ClearBlockers, MultiGoal, MergeCount }
[Serializable] public class GoalCondition {public GoalType type;public int catLevel=2,amount=1;public LevelGoal AsGoal()=>new LevelGoal{type=type,catLevel=catLevel,amount=amount};public string Description=>AsGoal().Description;public int HighestCat()=>catLevel;}
[Serializable] public class LevelGoal {
 public GoalType type=GoalType.CreateCat;[Range(1,6)]public int catLevel=2;[Min(1)]public int amount=1;public GoalCondition[] children=Array.Empty<GoalCondition>();
 public string Description {get {switch(type){case GoalType.ReachScore:return "Score "+amount;case GoalType.ComboGoal:return "Combo x"+amount;case GoalType.MergeCount:return "Merge "+amount+" groups";case GoalType.ClearBlockers:return "Clear "+amount+" blockers";case GoalType.ClearSpecificCats:return "Merge away "+amount+" L"+catLevel;case GoalType.MultiGoal:return string.Join(" + ",Array.ConvertAll(children,g=>g.Description));default:return "Create "+amount+" x L"+catLevel;}}}
 public int HighestCat(){int v=catLevel;if(type==GoalType.MultiGoal){v=1;foreach(var g in children)v=Math.Max(v,g.HighestCat());}return v;}
}
[Serializable] public class GoalProgress {
 public int score,highestCombo,blockers,totalMerges;public int[] created=new int[7],cleared=new int[7];
 public GoalProgress Clone()=>new GoalProgress{score=score,highestCombo=highestCombo,blockers=blockers,totalMerges=totalMerges,created=(int[])created.Clone(),cleared=(int[])cleared.Clone()};
 public bool Complete(GoalCondition g)=>Complete(g.AsGoal());
 public bool Complete(LevelGoal g){switch(g.type){case GoalType.MergeCount:return totalMerges>=g.amount;case GoalType.ReachScore:return score>=g.amount;case GoalType.ComboGoal:return highestCombo>=g.amount;case GoalType.ClearBlockers:return blockers>=g.amount;case GoalType.ClearSpecificCats:return cleared[g.catLevel]>=g.amount;case GoalType.MultiGoal:foreach(var child in g.children)if(!Complete(child))return false;return g.children.Length>0;default:return created[g.catLevel]>=g.amount;}}
 public float Fraction(GoalCondition g)=>Fraction(g.AsGoal());
 public float Fraction(LevelGoal g){switch(g.type){case GoalType.MergeCount:return Mathf.Min(1,totalMerges/(float)g.amount);case GoalType.ReachScore:return Mathf.Min(1,score/(float)g.amount);case GoalType.ComboGoal:return Mathf.Min(1,highestCombo/(float)g.amount);case GoalType.ClearBlockers:return Mathf.Min(1,blockers/(float)g.amount);case GoalType.ClearSpecificCats:return Mathf.Min(1,cleared[g.catLevel]/(float)g.amount);case GoalType.MultiGoal:float total=0;foreach(var child in g.children)total+=Fraction(child);return total/Mathf.Max(1,g.children.Length);default:return Mathf.Min(1,created[g.catLevel]/(float)g.amount);}}
}
public enum BoardShape {Rectangle,Triangle,Diamond,VShape,TwoIslands,NarrowCenter,WideTop,EmptyCenter,Asymmetric}
public enum BlockerKind {None,Locked,Crate,Ice}
[Serializable]public struct BoardModifier {public int column,row,hits;public BlockerKind kind;public Vector2Int Cell=>new Vector2Int(column,row);}
[Serializable]public class BoardLayoutData {
 public BoardShape shape;public int columns=9,rows=12;public float spacing=1,top=6.3f,dangerLine=-4.6f;public Vector2 launcher=new Vector2(0,-6.2f);
 public Vector2Int[] mask=Array.Empty<Vector2Int>();public BoardModifier[] modifiers=Array.Empty<BoardModifier>();
}
[Serializable]public class LevelSpawnProfile {
 public string profileName="Early";public float[] weights={70,25,5,0,0,0};[Range(10,100)]public int bagSize=20;[Min(1)]public int pityAfter=6;public int usefulMaxLevel=2;
 public bool Useful(int level)=>level<=usefulMaxLevel;
 public static LevelSpawnProfile For(int number,int target){return new LevelSpawnProfile{profileName=number<=60?"Early":number<=120?"Early-Mid":number<=220?"Mid":"Late",weights=number<=60?new float[]{70,25,5,0,0,0}:number<=120?new float[]{60,30,10,0,0,0}:number<=220?new float[]{55,30,12,3,0,0}:new float[]{45,30,18,7,0,0},usefulMaxLevel=Mathf.Max(1,target-1)};}
}
[Serializable]public class LevelBalanceMetrics {
 public double primitiveGoalValue,initialPrimitiveValue,initialBoardCredit,requiredPrimitiveValue,expectedShotValue,theoreticalShots;public float efficiency,safetyMargin,blockerPenalty,complexityPenalty,safetyBuffer,targetDifficulty,difficultyScore,boardDensity;public Vector2 targetFirstAttemptWinRate;public int recommendedShots,adjustmentIterations;public string[] warnings=Array.Empty<string>();
}
[Serializable]public class SolutionShot {public Vector2 direction;public int catLevel;}
[Serializable]public class SolutionCertificate {public int version=1;public bool verified;public string contentHash;public SolutionShot[] shots=Array.Empty<SolutionShot>();public int score,highestCombo;}
[Serializable]public class StarThresholds { [Range(0,1)]public float twoStarsRemaining=.2f,threeStarsRemaining=.35f;[Min(0)]public int threeStarsScore; }
}


