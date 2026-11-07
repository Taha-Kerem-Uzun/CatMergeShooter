using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using CatMerge;

public static class CozyFullBoards {
 public static void Run(){
  SessionState.SetBool("FullBoardRun",true);
  SessionState.SetBool("FullBoardPassed",false);
  UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
  EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]
 static void Watch(){
  EditorApplication.playModeStateChanged+=state=>{
   if(!SessionState.GetBool("FullBoardRun",false))return;
   if(state==PlayModeStateChange.EnteredPlayMode){
    try{Build();SessionState.SetBool("FullBoardPassed",true);}
    catch(Exception error){Debug.LogException(error);}
    EditorApplication.ExitPlaymode();
   }
   if(state==PlayModeStateChange.EnteredEditMode){
    SessionState.SetBool("FullBoardRun",false);
    EditorApplication.Exit(SessionState.GetBool("FullBoardPassed",false)?0:1);
   }
  };
 }
 static void Build(){
  bool repair=File.Exists("FullBoardReports/ConnectedCounts.tsv");
  var campaign=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");
  var config=campaign.config.physics;
  var prefab=AssetDatabase.LoadAssetAtPath<PhysicsCat>("Assets/Prefabs/Cats/PhysicsCat.prefab");
  var sprite=AssetDatabase.LoadAssetAtPath<CatNode>("Assets/Prefabs/Cats/Cat.prefab").GetComponent<SpriteRenderer>().sprite;
  var changes=new List<(LevelData original, LevelData copy)>();
  foreach(var original in campaign.levels){
   var level=UnityEngine.Object.Instantiate(original);
   var puzzle=level.physicsPuzzle;
   var route=puzzle.certificate.directions;
   int start=puzzle.cats.Length;
   var rows=puzzle.cats.Select(cat=>cat.position.y).Distinct().OrderBy(y=>y).ToArray();
   var gap=rows.Zip(rows.Skip(1),(lower,upper)=>(lower,upper)).OrderByDescending(pair=>pair.upper-pair.lower).First();
   if(repair&&gap.upper-gap.lower<=1.55f){UnityEngine.Object.DestroyImmediate(level);continue;}
   if(!repair&&gap.upper-gap.lower>1.7f){
    var previous=puzzle.cats;
    puzzle.cats=previous.Select(cat=>{
     if(cat.position.y<=gap.lower)cat.position.y+=.42f;
     return cat;
    }).ToArray();
    var trial=PhysicsPuzzleVerifier.Simulate(level,config,prefab,sprite,route);
    if(trial.won&&trial.combo>=puzzle.certificate.highestCombo)gap.lower+=.42f;
    else puzzle.cats=previous;
   }
   var candidateRows=new List<float>();
   if(gap.upper-gap.lower>1.55f){
    int bridgeRows=Mathf.Max(1,Mathf.RoundToInt((gap.upper-gap.lower)/.98f)-1);
    for(int i=1;i<=bridgeRows;i++)candidateRows.Add(Mathf.Lerp(gap.lower,gap.upper,i/(float)(bridgeRows+1)));
   }
   int bridgeCount=candidateRows.Count;
   if(!repair)for(int i=0;i<5;i++)candidateRows.Add(6.14f-i*.99f);
   int extra=repair?2:level.levelNumber<=10?2:6;
   var bridgeSlots=Enumerable.Range(0,17).OrderBy(column=>Mathf.Abs(column-8))
    .SelectMany(column=>Enumerable.Range(0,bridgeCount).Select(row=>(row,column)));
   var otherSlots=Enumerable.Range(bridgeCount,candidateRows.Count-bridgeCount)
    .SelectMany(row=>Enumerable.Range(0,17).Select(column=>(row,column)));
   foreach(var (row,column) in bridgeSlots.Concat(otherSlots)){
     if(puzzle.cats.Length>=start+extra)break;
     float x=(column-8)*.51f, y=candidateRows[row];
     var position=new Vector2(x,y);
     if(puzzle.cats.Any(cat=>Vector2.Distance(cat.position,position)<.94f))continue;
     if(!puzzle.cats.Any(cat=>Vector2.Distance(cat.position,position)<(repair?1.28f:1.16f)))continue;
     var previous=puzzle.cats;
     int color=Enumerable.Range(1,6).OrderBy(tier=>puzzle.cats.Count(cat=>cat.level==tier&&Vector2.Distance(cat.position,position)<1.4f)).ThenBy(tier=>(tier+column+row)%6).First();
     puzzle.cats=previous.Append(new PhysicsCatSpawn(x,y,color)).ToArray();
     var trial=PhysicsPuzzleVerifier.Simulate(level,config,prefab,sprite,route);
     if(!trial.won||trial.combo<puzzle.certificate.highestCombo){puzzle.cats=previous;continue;}
     puzzle.certificate=new PhysicsSolutionCertificate{verified=true,directions=route,shotsUsed=route.Length,score=trial.score,highestCombo=trial.combo,fingerprint=PhysicsLevelValidator.Fingerprint(level,config)};
   }
   if(puzzle.cats.Length==start){UnityEngine.Object.DestroyImmediate(level);continue;}
   var errors=PhysicsLevelValidator.Validate(level,true,config);
   if(errors.Count>0)throw new Exception($"Level {level.levelNumber}: {string.Join(", ",errors)}");
   changes.Add((original,level));
   if(level.levelNumber%50==0)Debug.Log($"FULL BOARD verified through {level.levelNumber}");
  }
  Directory.CreateDirectory("FullBoardReports");
  File.WriteAllLines(repair?"FullBoardReports/BridgeRepairs.tsv":"FullBoardReports/ConnectedCounts.tsv",changes.Select(c=>$"{c.original.levelNumber}\t{c.original.physicsPuzzle.cats.Length}\t{c.copy.physicsPuzzle.cats.Length}"));
  foreach(var change in changes){change.original.physicsPuzzle=change.copy.physicsPuzzle;EditorUtility.SetDirty(change.original);}
  AssetDatabase.SaveAssets();
  Debug.Log($"FULL BOARD PASS: {changes.Count} expanded levels");
 }
}
