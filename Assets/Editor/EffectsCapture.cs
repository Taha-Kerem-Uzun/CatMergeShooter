using System;using System.Collections;using System.IO;using CatMerge;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.SceneManagement;
// Captures frame sequences of the in-game effects (shot, merge burst, combo x2/x3/x4, turbo) for visual review.
// Run: Unity.exe -projectPath . -executeMethod EffectsCapture.Run   (Unity closed). Frames go to CommerceReports/Effects/<tag>.
public static class EffectsCapture {
 const string Key="EffectsCapture";static string real,dir;
 public static void Run(){PlaytestBot_Size();string tag=Environment.GetEnvironmentVariable("FX_TAG");SessionState.SetString(Key+"Tag",string.IsNullOrEmpty(tag)?"before":tag);SessionState.SetBool(Key,true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 static void PlaytestBot_Size(){}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool(Key,false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Capture;new GameObject("Effects Capture").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Key,false);if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static IEnumerator Until(Func<bool> c,float s){float until=Time.realtimeSinceStartup+s;while(!c()&&Time.realtimeSinceStartup<until)yield return null;}
 static IEnumerator WaitGame(float s){float until=Time.time+s;while(Time.time<until)yield return null;}
 static IEnumerator Snap(string name){yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(dir,name+".png"));yield return null;}
 static IEnumerator Seq(string name,Action trigger,params float[] at){trigger();float start=Time.time;foreach(float t in at){while(Time.time-start<t)yield return null;yield return Snap(name+"-"+(int)(t*1000));}yield return WaitGame(1.6f);}
 static IEnumerator Capture(){
  real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("CommerceReports/FxSave-"+DateTime.UtcNow.Ticks);Directory.CreateDirectory(storage);CampaignProgress.UseStorage(storage);CampaignProgress.State.highestUnlocked=400;CampaignProgress.Save();
  dir=Path.GetFullPath("CommerceReports/Effects/"+SessionState.GetString(Key+"Tag","before"));Directory.CreateDirectory(dir);
  GameManager.SelectedLevel=11;SceneManager.LoadScene("Game");yield return Until(()=>SceneManager.GetActiveScene().name=="Game",8);yield return null;
  var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();yield return Until(()=>game.physicsGame&&game.physicsGame.Initialized&&game.State==GameState.ReadyToAim,10);
  var pg=game.physicsGame;var fx=game.GetComponent<ComboFeedback>();Time.timeScale=1;yield return WaitGame(1f);
  var data=game.Cat(2);Vector2 mid=new Vector2(0,1.2f);
  yield return Seq("shot",()=>fx.Shot(game.launcher.origin),.05f,.2f,.45f);
  for(int combo=1;combo<=4;combo++){int c=combo;yield return Seq("merge-x"+c,()=>fx.Merge(new PhysicsMergeEvent{source=game.Cat(1),result=data,position=mid,count=3,combo=c},120*c),.06f,.18f,.4f,.8f);}
  // A real shot into the board: capture the flight, impact and any merge pop.
  Time.timeScale=1;var target=pg.World.Cats.Find(x=>x&&x.Role==PhysicsCatRole.BoardActive&&x.Node.Data.level==game.launcher.Current.level);
  Vector2 dirShot=target?(target.Body.position-game.launcher.origin).normalized:Vector2.up;
  yield return Seq("realshot",()=>pg.Shoot(dirShot),.1f,.25f,.45f,.7f,1f,1.4f);
  SessionState.SetBool("PhysicsTestsPassed",true);
 }
}
