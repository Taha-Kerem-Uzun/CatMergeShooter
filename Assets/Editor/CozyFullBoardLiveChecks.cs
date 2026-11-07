using System;
using System.Collections;
using System.IO;
using CatMerge;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CozyFullBoardLiveChecks {
 public static void Run(){
  SessionState.SetBool("FullBoardLive",true);
  SessionState.SetBool("PhysicsTestsPassed",false);
  UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
  EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]
 static void Watch(){
  EditorApplication.playModeStateChanged+=state=>{
   if(!SessionState.GetBool("FullBoardLive",false))return;
   if(state==PlayModeStateChange.EnteredPlayMode){
    PhysicsTestDriver.Run=CheckLevels;
    new GameObject("Full board checks").AddComponent<PhysicsTestDriver>();
   }
   if(state==PlayModeStateChange.EnteredEditMode){
    SessionState.SetBool("FullBoardLive",false);
    EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);
   }
  };
 }
 static IEnumerator CheckLevels(){
  CampaignProgress.UseStorage(Path.GetFullPath("FullBoardReports/Test-"+DateTime.UtcNow.Ticks));
  CampaignProgress.State.highestUnlocked=400;
  foreach(int level in new[]{1,20,40,90,210,360}){
   GameManager.SelectedLevel=level-1;
   SceneManager.LoadScene("Game");
   yield return null;
   yield return null;
   var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();
   game.analytics.writeLocalLog=false;
   foreach(var direction in game.levels.Current.physicsPuzzle.certificate.directions){
    game.Shoot(direction);
    float deadline=Time.realtimeSinceStartup+20;
    while(game.State!=GameState.ReadyToAim&&game.State!=GameState.Won&&game.State!=GameState.Lost&&Time.realtimeSinceStartup<deadline)yield return null;
    Debug.Log($"FULL BOARD LIVE L{level}: {game.State}, shots remaining {game.Shots}, score {game.score.Score}, combo {game.physicsGame.HighestCombo}");
    if(game.State!=GameState.ReadyToAim)break;
   }
   if(game.State!=GameState.Won)throw new Exception($"Live route L{level} ended in {game.State}");
  }
  File.WriteAllText("FullBoardReports/ConnectedLive.PASS.txt","Live winning routes passed on levels 1, 20, 40, 90, 210 and 360.");
 }
}
