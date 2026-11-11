using System;
using System.Collections;
using System.IO;
using System.Reflection;
using CatMerge;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
// Captures the visual refresh states (ready HUD, danger line, last chance, victory cup slots) at 720x1280.
public static class VisualRefreshCapture {
 const string Key="VisualRefreshCapture";static string real;
 public static void Run(){
  var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);
  var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});
  var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});
  group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
  SessionState.SetBool(Key,true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool(Key,false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Capture;new GameObject("Visual Refresh Capture").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Key,false);if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static IEnumerator Snap(string name){for(int i=0;i<10;i++)yield return null;Directory.CreateDirectory("Documentation/VisualRefresh");ScreenCapture.CaptureScreenshot(Path.GetFullPath("Documentation/VisualRefresh/"+name+".png"));for(int i=0;i<8;i++)yield return null;}
 static IEnumerator Wait(float seconds){float until=Time.realtimeSinceStartup+seconds;while(Time.realtimeSinceStartup<until)yield return null;}
 static IEnumerator Capture(){
  real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("CozyHubReports/VisualRefreshSave");if(Directory.Exists(storage))Directory.Delete(storage,true);Directory.CreateDirectory(storage);CampaignProgress.UseStorage(storage);CampaignProgress.State.coins=740;
  { var s=CampaignProgress.State;s.highestUnlocked=25;for(int i=0;i<24;i++)s.stars[i]=1+i%3;CozyDaily.Ensure();for(int q=0;q<CozyDaily.QuestCount;q++)s.questProgress[q]=q==0?CozyDaily.Target(q):q==1?CozyDaily.Target(q)/2:0;s.bestCombo=5;s.lifetimeMerges=312;CampaignProgress.Save();
   SceneManager.LoadScene("MainMenu");yield return Wait(2.5f);yield return Snap("05-HomeDaily");var front=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();typeof(CozyFrontEnd).GetMethod("OpenDailyQuests",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(front,null);yield return Wait(.5f);yield return Snap("06-DailyQuests");bool claimOk=CozyDaily.Claim(0)&&!CozyDaily.Claim(0)&&CampaignProgress.State.coins==740+CozyDaily.Reward(0);Debug.Log("VisualRefreshCapture: quest claim check "+claimOk);CampaignProgress.State.coins=740;CampaignProgress.Save(); }
  GameManager.SelectedLevel=0;SceneManager.LoadScene("Game");yield return null;yield return null;var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;yield return Wait(1.2f);yield return Snap("01-Ready");{var pg=game.physicsGame;pg.enabled=false;pg.aim.HelperUntil=Time.time+30;for(int i=0;i<12;i++){pg.aim.Refresh(game.launcher.origin,game.launcher.origin+new Vector2(1.6f,6f),true);yield return null;}ScreenCapture.CaptureScreenshot(Path.GetFullPath("Documentation/VisualRefresh/07-Aim.png"));for(int i=0;i<6;i++){pg.aim.Refresh(game.launcher.origin,game.launcher.origin+new Vector2(1.6f,6f),true);yield return null;}pg.enabled=true;}
  // Danger proximity: pull one settled cat just above the safety line.
  var world=game.physicsGame.World;PhysicsCat low=null;foreach(var c in world.Cats)if(c&&(!low||c.Body.position.y<low.Body.position.y))low=c;if(low){var spot=new Vector2(0,world.config.dangerLine+.75f);low.Body.position=spot;low.transform.position=spot;low.Body.simulated=false;}Debug.Log("VisualRefreshCapture: danger staged");yield return Wait(1.6f);var stage=game.GetComponent<CozyPlayStage>();Debug.Log("VisualRefreshCapture: heat="+typeof(CozyPlayStage).GetField("dangerHeat",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(stage));yield return Snap("02-Danger");
  // Last chance offer.
  typeof(GameManager).GetProperty("Shots").SetValue(game,0);typeof(PhysicsGameController).GetMethod("OfferLastChance",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game.physicsGame,new object[]{(Action)(()=>game.SetPhysicsState(GameState.ReadyToAim))});yield return Wait(.8f);yield return Snap("03-LastChance");Debug.Log("VisualRefreshCapture: last chance captured");
  bool resumed=game.physicsGame.ContinueWithCoins();yield return Wait(.6f);bool okResume=resumed&&game.State==GameState.ReadyToAim&&game.Shots==5&&CampaignProgress.State.coins==440;
  game.physicsGame.Complete(true);yield return Wait(7f);yield return Snap("04-Victory");
  SessionState.SetBool("PhysicsTestsPassed",okResume);Debug.Log("VisualRefreshCapture resume check: "+okResume);CampaignProgress.UseStorage(real);EditorApplication.ExitPlaymode();
 }
}
