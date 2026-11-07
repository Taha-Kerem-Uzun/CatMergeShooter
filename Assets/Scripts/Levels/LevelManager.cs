using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public class LevelManager:MonoBehaviour {
 public LevelData[] levels;public CampaignData campaign;public bool unlockAllForDebug;public int Created {get;private set;}public LevelData Current {get;private set;}public GoalProgress Progress {get;private set;}=new GoalProgress();
 public LevelGoal Objective {get;private set;}
 public int Count=>campaign?campaign.levels.Length:levels.Length;
 public LevelData Get(int index)=>campaign?campaign.levels[index]:levels[index];
 public bool Unlocked(int index)=>!campaign||unlockAllForDebug||CampaignProgress.Unlocked(index+1);
 public void Load(int index){if(Count<1)throw new System.InvalidOperationException("Campaign has no levels");index=Mathf.Clamp(index,0,Count-1);if(!Unlocked(index))index=CampaignProgress.State.highestUnlocked-1;GameManager.SelectedLevel=index;Current=Get(index);Objective=Current.usePhysics&&Current.useProgression?CampaignMission(Current):Current.objective;
 Created=0;Progress=new GoalProgress();}
 static LevelGoal CampaignMission(LevelData level){
  var goal=level.objective;
  var puzzle=level.physicsPuzzle;
  if(goal==null||puzzle==null)return goal;

  var tasks=goal.type==GoalType.MultiGoal
   ?new List<GoalCondition>(goal.children)
   :new List<GoalCondition>{new GoalCondition{type=goal.type,catLevel=goal.catLevel,amount=goal.amount}};
  int score=Mathf.Max(1,puzzle.parScore);
  int merges=Mathf.Max(1,puzzle.parMerges);
  int combo=puzzle.certificate?.highestCombo??puzzle.parCombo;
  var extra=new GoalCondition{type=GoalType.ReachScore,amount=score};

  if(level.levelNumber==1){
   tasks[0]=new GoalCondition{type=goal.type,catLevel=goal.catLevel,amount=Mathf.Max(2,goal.amount)};
   extra.amount=Mathf.Max(200,score);
  }else{
   switch(level.levelNumber%3){
    case 0:
     extra=new GoalCondition{type=GoalType.MergeCount,amount=merges};
     break;
    case 1 when level.levelNumber>=25&&combo>=2:
     extra=new GoalCondition{type=GoalType.ComboGoal,amount=2};
     break;
    case 1:
     extra=new GoalCondition{type=GoalType.MergeCount,amount=merges};
     break;
   }
  }

  for(int i=0;i<tasks.Count;i++){
   var task=tasks[i];
   if(task.type==GoalType.ComboGoal&&task.amount>2)tasks[i]=new GoalCondition{type=GoalType.ComboGoal,amount=2};
  }
  int matching=tasks.FindIndex(task=>task.type==extra.type);
  if(matching<0)tasks.Add(extra);
  else if(tasks[matching].amount<extra.amount)tasks[matching]=extra;
  return new LevelGoal{type=GoalType.MultiGoal,children=tasks.ToArray()};
 }
 public void Record(CatData cat){if(cat.level==Current.targetCatLevel)Created++;Progress.created[cat.level]++;}
 public bool Complete(int score){Progress.score=score;return Current.useProgression?Progress.Complete(Objective):Current.goalType==LevelGoalType.Score?score>=Current.targetScore:Created>=Current.targetCatAmount;}
}
}

