using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CatMerge;
using UnityEditor;
using UnityEngine;

public static class VariedCampaignSetup {
 public static void Run(){
  SessionState.SetBool("VariedCampaign",true);
  UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
  EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]
 static void Watch(){
  EditorApplication.playModeStateChanged+=state=>{
   if(!SessionState.GetBool("VariedCampaign",false))return;
   if(state==PlayModeStateChange.EnteredPlayMode){
    try{Generate();SessionState.SetBool("VariedCampaignPassed",true);}
    catch(Exception error){Debug.LogException(error);SessionState.SetBool("VariedCampaignPassed",false);}
    EditorApplication.ExitPlaymode();
   }
   if(state==PlayModeStateChange.EnteredEditMode){
    SessionState.SetBool("VariedCampaign",false);
    EditorApplication.Exit(SessionState.GetBool("VariedCampaignPassed",false)?0:1);
   }
  };
 }
 static void Generate(){
  var campaign=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");
  var prefab=AssetDatabase.LoadAssetAtPath<PhysicsCat>("Assets/Prefabs/Cats/PhysicsCat.prefab");
  var sprite=AssetDatabase.LoadAssetAtPath<CatNode>("Assets/Prefabs/Cats/Cat.prefab").GetComponent<SpriteRenderer>().sprite;
  Directory.CreateDirectory("VarietyReports");
  var report=new List<string>{"Level\tShape\tCats\tShots\tUpperTargets\tGoal"};
  foreach(var original in campaign.levels){
   var level=UnityEngine.Object.Instantiate(original);
   bool accepted=false;
   for(int attempt=0;attempt<12&&!accepted;attempt++){
    var directions=Arrange(level,attempt);
    var trial=PhysicsPuzzleVerifier.Simulate(level,campaign.config.physics,prefab,sprite,directions);
    if(!trial.won)continue;
    if(level.physicsPuzzle.cats.Length<26)continue;
    var p=level.physicsPuzzle;
    p.parShots=directions.Length;p.parMerges=trial.merges;p.parScore=trial.score;p.parCombo=trial.combo;
    p.estimatedMinimumActions=directions.Length;p.minimumMeaningfulActions=Math.Min(2,directions.Length);
    p.oneShotCompletionRisk=false;
    p.certificate=new PhysicsSolutionCertificate{verified=true,directions=directions,shotsUsed=directions.Length,score=trial.score,highestCombo=trial.combo};
    p.certificate.fingerprint=PhysicsLevelValidator.Fingerprint(level,campaign.config.physics);
    var errors=PhysicsLevelValidator.Validate(level,true,campaign.config.physics);
    if(errors.Count>0){Debug.LogWarning("Retry L"+level.levelNumber+": "+string.Join(", ",errors));continue;}
    accepted=true;
    EditorUtility.CopySerialized(level,original);EditorUtility.SetDirty(original);
    report.Add($"{level.levelNumber}\t{(level.levelNumber+attempt)%8}\t{p.cats.Length}\t{directions.Length}\t{p.cats.Count(c=>c.position.y>=4.5f)}\t{level.objective.Description}");
    AssetDatabase.SaveAssetIfDirty(original);
    Debug.Log("VARIETY VERIFIED L"+level.levelNumber+" "+level.objective.Description);
   }
   UnityEngine.Object.DestroyImmediate(level);
   if(!accepted)throw new Exception("Could not validate varied level "+original.levelNumber);
  }
  File.WriteAllLines("VarietyReports/Levels.tsv",report);
  AssetDatabase.SaveAssets();
 }
 static Vector2[] Arrange(LevelData level,int attempt){
  int n=level.levelNumber;
  var random=new System.Random(level.seed+attempt*1709);
  int shape=(n+attempt)%8;
  int lanes=n==1?2:(n<=30?2:n<=120?3:4)+(n+attempt)%3;
  int maxSource=n<8?2:n<30?3:n<121?4:5;
  var cats=new List<PhysicsCatSpawn>();
  var targets=new List<Vector2>();
  var sources=new List<int>();
  var requirements=new SortedDictionary<int,int>();
  for(int i=0;i<lanes;i++){
   float x=Mathf.Lerp(lanes==2?-2.4f:-3.2f,lanes==2?2.4f:3.2f,i/(float)(lanes-1));
   x+=(float)(random.NextDouble()-.5)*.18f;
   float u=i/(float)(lanes-1);
   float y;
   switch(shape){
    case 0:y=Mathf.Lerp(2.7f,4.9f,u);break;
    case 1:y=3.1f+1.6f*Mathf.Sin(u*Mathf.PI);break;
    case 2:y=4.9f-1.8f*Mathf.Sin(u*Mathf.PI);break;
    case 3:y=i%2==0?3.1f:4.8f;break;
    case 4:y=Mathf.Lerp(4.9f,2.7f,u);break;
    case 5:y=4.3f+(i%2==0?.5f:-.5f);break;
    case 6:y=3.4f+(float)random.NextDouble()*1.5f;break;
    default:y=4.7f-Mathf.Abs(u-.5f)*2f;break;
   }
   y+=(float)(random.NextDouble()-.5)*.12f-.65f;
   int primary=1+(n*3+attempt)%maxSource;
   int secondary=1+(primary+n%2)%maxSource;
   int source=n==1?1:(i%2==0?primary:secondary);
   float tilt=shape%3==0?(i%2==0?.24f:-.24f):0f;
   var bottom=new Vector2(x,y);
   cats.Add(new PhysicsCatSpawn(x,y,source));
   cats.Add(new PhysicsCatSpawn(x+tilt,y+(tilt==0f?.94f:.91f),source));
   targets.Add(bottom);sources.Add(source);
   if(!requirements.ContainsKey(source+1))requirements[source+1]=0;
   requirements[source+1]++;
  }
  var order=Enumerable.Range(0,lanes).ToArray();
  if(n%3==0)Array.Reverse(order);
  if(n%3==1)order=order.OrderBy(i=>Mathf.Abs(targets[i].x)).ToArray();
  var route=order.Select(i=>(targets[i]-level.layout.launcher).normalized).ToArray();
  for(int row=0;row<8;row++)for(int column=0;column<10;column++){
   if(cats.Count>=30+n%5)break;
   float x=-4.27f+column*.948f,y=5.95f-row*.96f;
   var point=new Vector2(x,y);
   if(cats.Any(c=>Vector2.Distance(c.position,point)<.94f))continue;
   bool corridor=false;
   foreach(var target in targets){
    var delta=target-level.layout.launcher;
    float along=Vector2.Dot(point-level.layout.launcher,delta)/delta.sqrMagnitude;
    if(along>=0f&&along<1f&&Vector2.Distance(point,level.layout.launcher+delta*along)<1.08f){corridor=true;break;}
   }
   if(corridor)continue;
   int rank=1+(column*2+row*3+n)%5;
   if(cats.Any(c=>c.level==rank&&Vector2.Distance(c.position,point)<1.02f))continue;
   cats.Add(new PhysicsCatSpawn(x,y,rank));
  }
  var goals=requirements.Select(pair=>new GoalCondition{type=GoalType.CreateCat,catLevel=pair.Key,amount=pair.Value}).ToArray();
  if(n>1&&shape%4==1)
   goals=requirements.Select(pair=>new GoalCondition{type=GoalType.ClearSpecificCats,catLevel=pair.Key-1,amount=pair.Value*3}).ToArray();
  else if(n>1&&shape%4==2){
   var catalog=Resources.LoadAll<CatData>("Cats");
   int score=requirements.Sum(pair=>catalog.First(cat=>cat.level==pair.Key-1).mergeScore*pair.Value);
   goals=new[]{goals[goals.Length-1],new GoalCondition{type=GoalType.ReachScore,amount=score}};
  }
  level.objective=goals.Length==1?goals[0].AsGoal():new LevelGoal{type=GoalType.MultiGoal,children=goals};
  level.targetCatLevel=goals.Max(g=>g.catLevel);level.targetCatAmount=goals.Where(g=>g.catLevel==level.targetCatLevel).Sum(g=>g.amount);
  level.maximumShots=lanes+10;
  level.spawn=new LevelSpawnProfile{weights=new float[]{30,26,maxSource>=3?24:0,maxSource>=4?20:0,maxSource>=5?12:0,0},bagSize=20,pityAfter=4,usefulMaxLevel=maxSource};
  level.tutorial=n==1;level.usePhysics=level.useProgression=true;
  level.pressureEnabled=n>1;level.missesPerPressureEvent=n<6?3:2;
  level.physicsPuzzle=new PhysicsPuzzleData{
   template=(PhysicsPuzzleTemplate)(n%10),cats=cats.ToArray(),openingCats=order.Select(i=>sources[i]).ToArray(),
   suggestedDirection=route[0],minimumMeaningfulActions=2,estimatedMinimumActions=lanes,
   startingBoardMergePotential=lanes,comboPotential=2,estimatedDurationSeconds=35+lanes*7,
   obstacles=Array.Empty<PhysicsObstacleSpawn>()
  };
  return route;
 }
}
