using System;
using System.Collections;
using System.IO;
using CatMerge;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class LongStageChecks {
 public static void Run(){SessionState.SetBool("LongStageChecks",true);SessionState.SetBool("PhysicsTestsPassed",false);UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=s=>{if(!SessionState.GetBool("LongStageChecks",false))return;if(s==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Check;new GameObject("Long stage checks").AddComponent<PhysicsTestDriver>();}if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("LongStageChecks",false);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static void Require(bool value,string text){if(!value)throw new Exception(text);Debug.Log("LONG STAGE PASS: "+text);}
 static IEnumerator Check(){Application.runInBackground=true;Require(CozyLocalization.SuggestedLanguage(SystemLanguage.Japanese)=="ja"&&CozyLocalization.SuggestedLanguage(SystemLanguage.English)=="en","Device language targeting");string previousLanguage=CozyLocalization.Current;CozyLocalization.SetLanguage("ja",false);Require(CozyLocalization.T("BÖLÜM 12 · 1/2").Contains("ステージ")&&CozyLocalization.T("FIRÇA ×1")=="ブラシ ×1","Japanese stage and brush localization");CozyLocalization.SetLanguage(previousLanguage,false);CampaignProgress.UseStorage(Path.GetFullPath("LongStageReports/Save-"+DateTime.UtcNow.Ticks));CampaignProgress.State.highestUnlocked=400;
  var campaign=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");string before=JsonUtility.ToJson(campaign.levels[0]);
  foreach(int number in new[]{1,57,400}){GameManager.SelectedLevel=number-1;SceneManager.LoadScene("Game");yield return null;yield return null;var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;int totalShots=0,startCoins=CampaignProgress.State.coins;Require(game.Shots==(number<20?18:24),"Generous shot budget L"+number);
   for(int stage=0;stage<game.levels.StageCount;stage++){Require(game.levels.StageIndex==stage,"Stage progression L"+number);Require(game.physicsGame.World.Cats.Count>=36,"Dense stage "+stage);var directions=game.levels.Current.physicsPuzzle.certificate.directions;int shotsAtStart=game.Shots;
    foreach(var direction in directions){totalShots++;game.Shoot(direction);float deadline=Time.realtimeSinceStartup+20;while(game.State!=GameState.ReadyToAim&&game.State!=GameState.Won&&game.State!=GameState.Lost&&Time.realtimeSinceStartup<deadline)yield return null;if(game.levels.StageIndex!=stage||game.State!=GameState.ReadyToAim)break;}
    Require(game.Shots<shotsAtStart,"Shots consumed normally");
    if(stage<game.levels.StageCount-1){Require(game.State==GameState.ReadyToAim&&game.levels.StageIndex==stage+1,"Intermediate stage does not win L"+number);Require(CampaignProgress.State.coins==startCoins,"No intermediate currency reward");Require(game.levels.Progress.totalMerges==0&&game.levels.ObjectiveScore(game.score.Score)==0,"Stage goals reset, total score retained");}
   }
   Require(game.State==GameState.Won,"Full long level wins L"+number);Require(totalShots>=8,"Longer meaningful play L"+number+" shots="+totalShots);Require(game.levels.Current.levelNumber==number,"Original level identity retained");
  }
  Require(JsonUtility.ToJson(campaign.levels[0])==before,"Campaign assets unchanged by runtime stages");Debug.Log("LONG STAGE CHECKS COMPLETE");
 }
}



