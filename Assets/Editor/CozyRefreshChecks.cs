using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using CatMerge;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class CozyRefreshChecks {
 public static void Run(){
 if(!Application.isBatchMode){  var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);
  var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});
  var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});
  group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
}
 Directory.CreateDirectory("RefreshReports");
  SessionState.SetBool("CozyRefreshChecks",true);
  SessionState.SetBool("PhysicsTestsPassed",false);
  UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
  EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]static void Watch(){
  EditorApplication.playModeStateChanged+=state=>{
   if(!SessionState.GetBool("CozyRefreshChecks",false))return;
   if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Check;new GameObject("Refresh checks").AddComponent<PhysicsTestDriver>();}
   if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("CozyRefreshChecks",false);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}
  };
 }
 static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
 static IEnumerator Check(){
  var streak=new CozyPawStreak();
  Require(!streak.Resolve(true)&&streak.Charge==1,"First successful shot charge");
  Require(!streak.Resolve(false)&&streak.Charge==0,"Miss resets unfinished streak");
  Require(!streak.Resolve(true)&&!streak.Resolve(true)&&streak.Resolve(true),"Three successful shots award turbo");
  Require(!streak.Resolve(false)&&streak.Charge==3,"Earned reward survives a miss");
  Require(!streak.Resolve(true),"Reward not duplicated");streak.Consume();
  Require(streak.Charge==0&&!streak.Resolve(true)&&!streak.Resolve(true)&&streak.Resolve(true),"Turbo recharges after consumption");
  CampaignProgress.UseStorage(Path.GetFullPath("RefreshReports/Test-"+DateTime.UtcNow.Ticks));CampaignProgress.State.highestUnlocked=400;
  foreach(int number in new[]{121,210,360,400}){
   GameManager.SelectedLevel=number-1;SceneManager.LoadScene("Game");yield return null;yield return null;
   var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;
   var physics=game.physicsGame;Require(physics.World.Cats.Count>=26,"Too few cats L"+number);
   var aim=physics.aim;var origin=game.launcher.origin;
   aim.Refresh(origin,origin+Vector2.up*20,true);
   Require(Vector3.Distance(aim.line.GetPosition(0),aim.line.GetPosition(1))<=physics.World.config.catDiameter*5.75f+.01f,"Normal aim too long");
   Require(!aim.bounceLine.enabled,"Unassisted bounce revealed");
   aim.HelperUntil=Time.time+30;aim.Refresh(origin,origin+Vector2.up*20,true);
   Require(Vector3.Distance(aim.line.GetPosition(0),aim.line.GetPosition(1))>3f,"Aim helper not extended");
   aim.HelperUntil=0;aim.Refresh(origin,origin+Vector2.up,false);
   Require(!aim.line.enabled&&!aim.bounceLine.enabled,"Aim visibility leak");
   if(!Application.isBatchMode && (number==1||number==40)){for(int frame=0;frame<15;frame++)yield return null;ScreenCapture.CaptureScreenshot(Path.GetFullPath("RefreshReports/Board-"+number+".png"));for(int frame=0;frame<5;frame++)yield return null;}
   if(!Application.isBatchMode && number==40){
    var fx=game.GetComponent<ComboFeedback>();fx.Merge(new PhysicsMergeEvent{source=game.Cat(1),result=game.Cat(2),combo=4,position=new Vector2(0,2)},100);
    yield return new WaitForSeconds(.24f);ScreenCapture.CaptureScreenshot(Path.GetFullPath("RefreshReports/Fireworks.png"));for(int frame=0;frame<5;frame++)yield return null;
   }
   int successfulTurns=0,usedShots=0;aim.enabled=false;game.input.enabled=false;
   foreach(var direction in game.levels.Current.physicsPuzzle.certificate.directions){
    usedShots++;game.Shoot(direction);float deadline=Time.realtimeSinceStartup+20;
    while(game.State!=GameState.ReadyToAim&&game.State!=GameState.Won&&game.State!=GameState.Lost&&Time.realtimeSinceStartup<deadline)yield return null;
    if(game.State==GameState.ReadyToAim){if(successfulTurns<3)successfulTurns=physics.World.MergeCount>0?successfulTurns+1:0;Require(physics.PawStreak.Charge==Math.Min(3,successfulTurns),"Runtime streak mismatch");if(successfulTurns>=3)Require(physics.TurboAvailable,"Runtime turbo missing");}
    if(game.State!=GameState.ReadyToAim)break;
   }
   Require(usedShots>=4,"Level ended too early L"+number);
   Require(game.State==GameState.Won,"Dense live route failed L"+number+" "+game.State);
   var feedback=game.GetComponent<ComboFeedback>();Require(feedback.LastBurstCount>=22&&feedback.LastBurstLifetime>=.82f,"Firework feedback not enlarged");
   Debug.Log("REFRESH LIVE PASS L"+number+" cats="+game.levels.Current.physicsPuzzle.cats.Length+" merges="+physics.TotalMerges);
  }
  Debug.Log("REFRESH CHECKS PASS: 15 runtime wins, short aim/helper, streak reset/recharge and fireworks.");
 }
}




