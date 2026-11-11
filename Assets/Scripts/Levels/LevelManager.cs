using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public class LevelManager:MonoBehaviour {
 public LevelData[] levels;public CampaignData campaign;public bool unlockAllForDebug;public int Created {get;private set;}public LevelData Current {get;private set;}public GoalProgress Progress {get;private set;}=new GoalProgress();
 public LevelGoal Objective {get;private set;}
 LevelData baseLevel,runtimeLevel;int baseIndex,scoreBase,parScore,parMerges,parShots,parCombo;
 public int StageIndex {get;private set;}
 public int StageCount=>baseLevel&&baseLevel.usePhysics?(baseLevel.levelNumber<20?2:3):1;
 public int StageShotBudget=>StageCount*6+6;
 public int ObjectiveScore(int score)=>Mathf.Max(0,score-scoreBase);
 public void BeginStages(){if(!Current.usePhysics)return;baseLevel=Current;StageIndex=0;scoreBase=0;parScore=parMerges=parShots=parCombo=0;SetStage(baseLevel);}
 void SetStage(LevelData source){if(runtimeLevel)Destroy(runtimeLevel);runtimeLevel=Instantiate(source);Current=runtimeLevel;Current.levelNumber=baseLevel.levelNumber;Current.maximumShots=StageShotBudget;Current.tutorial=baseLevel.tutorial;Current.pressureEnabled=baseLevel.pressureEnabled;Current.missesPerPressureEvent=baseLevel.missesPerPressureEvent;Current.milestone=baseLevel.milestone;Objective=source.objective;Progress=new GoalProgress();Created=0;var p=source.physicsPuzzle;parScore+=p.parScore;parMerges+=p.parMerges;parShots+=p.parShots;parCombo=Mathf.Max(parCombo,p.parCombo);}
 public bool AdvanceStage(int score){if(StageIndex+1>=StageCount)return false;StageIndex++;scoreBase=score;int index=baseIndex+StageIndex*7;if(index>=Count)index=Mathf.Max(0,baseIndex-StageIndex*7);SetStage(Get(index));return true;}
 public void PrepareReward(){if(!runtimeLevel)return;Current.physicsPuzzle=JsonUtility.FromJson<PhysicsPuzzleData>(JsonUtility.ToJson(Current.physicsPuzzle));Current.physicsPuzzle.parScore=parScore;Current.physicsPuzzle.parMerges=parMerges;Current.physicsPuzzle.parShots=parShots;Current.physicsPuzzle.parCombo=parCombo;}
 void OnDestroy(){if(runtimeLevel)Destroy(runtimeLevel);}

 public int Count=>campaign?campaign.levels.Length:levels.Length;
 public LevelData Get(int index)=>campaign?campaign.levels[index]:levels[index];
 public bool Unlocked(int index)=>!campaign||unlockAllForDebug||CampaignProgress.Unlocked(index+1);
 public void Load(int index){if(Count<1)throw new System.InvalidOperationException("Campaign has no levels");index=Mathf.Clamp(index,0,Count-1);if(!Unlocked(index)&&!CozyTournament.Active)index=CampaignProgress.State.highestUnlocked-1;GameManager.SelectedLevel=index;baseIndex=index;baseLevel=Get(index);StageIndex=0;scoreBase=0;Current=baseLevel;Objective=Current.usePhysics&&Current.useProgression?CampaignMission(Current):Current.objective;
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
  if(puzzle.parShots>=6)return goal;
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
 public bool Complete(int score){Progress.score=ObjectiveScore(score);return Current.useProgression?Progress.Complete(Objective):Current.goalType==LevelGoalType.Score?score>=Current.targetScore:Created>=Current.targetCatAmount;}
}
}


