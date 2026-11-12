using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CatMerge;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
// Automated playtest: a bot plays a spread of campaign levels with two skill profiles and writes a pacing report
// (shots, wins, dead time between shots, merge rate, miss streaks, pressure rows) to Documentation/Playtest/.
// Run: Unity.exe -projectPath . -executeMethod PlaytestBot.Run   (Unity closed; opens the Editor and exits).
public static class PlaytestBot {
 const string Key="PlaytestBot";const float PlaySpeed=1.32f,BotSpeed=3f;static string real;
 public static int[] Levels={1,2,3,4,6,9,12,16,20,26,35,50,80,120};
 static readonly StringBuilder csv=new StringBuilder("profile,level,result,reason,shots,budget,stages,stageCount,score,merges,maxCombo,mergeShotPct,maxMissStreak,pressureRows,avgResolve,maxResolve,playerSeconds,cups,performance,continuesOffered\n");
 static readonly List<string> notes=new List<string>();
 public static void Run(){var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
  string only=Environment.GetEnvironmentVariable("PLAYTEST_LEVELS");if(!string.IsNullOrEmpty(only))SessionState.SetString(Key+"Levels",only);
  SessionState.SetBool(Key,true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool(Key,false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Play;new GameObject("Playtest Bot").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Key,false);if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static IEnumerator Wait(float s){float until=Time.realtimeSinceStartup+s;while(Time.realtimeSinceStartup<until)yield return null;}
 static IEnumerator Until(Func<bool> c,float s){float until=Time.realtimeSinceStartup+s;while(!c()&&Time.realtimeSinceStartup<until)yield return null;}
 static string shotDir;
 static IEnumerator Snap(string name){for(int i=0;i<6;i++)yield return null;ScreenCapture.CaptureScreenshot(Path.Combine(shotDir,name+".png"));for(int i=0;i<6;i++)yield return null;}
 static IEnumerator Play(){
  real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("CommerceReports/PlaytestSave-"+DateTime.UtcNow.Ticks);Directory.CreateDirectory(storage);CampaignProgress.UseStorage(storage);
  shotDir=Path.GetFullPath("CommerceReports/PlaytestShots");Directory.CreateDirectory(shotDir);
  var s=CampaignProgress.State;s.highestUnlocked=400;s.coins=0;CampaignProgress.Save();
  var levels=Levels;string only=SessionState.GetString(Key+"Levels","");if(only.Length>0)levels=only.Split(',').Select(int.Parse).ToArray();
  foreach(var profile in new[]{"skilled","casual"})foreach(int n in levels){yield return PlayLevel(profile,n);}
  Directory.CreateDirectory("Documentation/Playtest");File.WriteAllText("Documentation/Playtest/playtest.csv",csv.ToString());File.WriteAllText("Documentation/Playtest/notes.txt",string.Join("\n",notes));
  Debug.Log("[PLAYTEST] done\n"+csv);
 }
 static IEnumerator PlayLevel(string profile,int n){
  var rng=new System.Random(n*977+(profile=="casual"?13:0));
  GameManager.SelectedLevel=n-1;SceneManager.LoadScene("Game");yield return Until(()=>SceneManager.GetActiveScene().name=="Game",8);yield return null;yield return null;
  var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();if(!game){notes.Add(profile+" L"+n+": no GameManager");yield break;}
  if(game.analytics)game.analytics.writeLocalLog=false;
  yield return Until(()=>game.physicsGame&&game.physicsGame.Initialized&&game.State==GameState.ReadyToAim,10);
  if(!game.physicsGame||!game.physicsGame.Initialized){notes.Add(profile+" L"+n+": physics not initialized");yield break;}
  var pg=game.physicsGame;int budget=game.Shots;int stageCount=game.levels.StageCount;
  bool snapLevel=profile=="skilled";if(snapLevel)yield return Snap($"L{n:000}-a-start");
  int shots=0,mergeShots=0,missStreak=0,maxMiss=0,offers=0;float resolveSum=0,resolveMax=0,started=Time.time;var resolves=new List<float>();
  while(game.State!=GameState.Won&&game.State!=GameState.Lost&&shots<80){
   if(game.State==GameState.LastChance){offers++;pg.DeclineContinue();yield return null;continue;}
   if(game.State!=GameState.ReadyToAim){yield return null;continue;}
   Time.timeScale=BotSpeed;int mergesBefore=pg.TotalMerges;
   var dir=Choose(game,profile,rng);pg.Shoot(dir);shots++;float shotAt=Time.time;
   yield return Until(()=>game.State==GameState.ReadyToAim||game.State==GameState.Won||game.State==GameState.Lost||game.State==GameState.LastChance,25);
   float resolve=(Time.time-shotAt)/PlaySpeed;resolves.Add(resolve);resolveSum+=resolve;resolveMax=Mathf.Max(resolveMax,resolve);
   if(pg.TotalMerges>mergesBefore){mergeShots++;missStreak=0;}else{missStreak++;maxMiss=Mathf.Max(maxMiss,missStreak);}
   if(snapLevel&&shots==6)yield return Snap($"L{n:000}-b-mid");
  }
  float playerSeconds=(Time.time-started)/PlaySpeed;
  if(snapLevel){yield return Wait(2.5f);yield return Snap($"L{n:000}-c-end");}
  string result=game.State==GameState.Won?"WIN":game.State==GameState.Lost?"LOSE":"STUCK";
  int stages=game.levels.StageIndex+1;
  csv.AppendLine(string.Join(",",profile,n,result,game.FailureReason??"",shots,budget,stages,stageCount,game.score.Score,pg.TotalMerges,pg.HighestCombo,shots>0?Mathf.RoundToInt(100f*mergeShots/shots):0,maxMiss,pg.Insertion!=null?pg.Insertion.Events:0,(shots>0?resolveSum/shots:0).ToString("0.00"),resolveMax.ToString("0.00"),playerSeconds.ToString("0"),game.EarnedStars,game.Performance.ToString("0.00"),offers));
  Debug.Log($"[PLAYTEST] {profile} L{n} {result} shots {shots}/{budget} stages {stages}/{stageCount} merges {pg.TotalMerges} combo {pg.HighestCombo} resolve avg {(shots>0?resolveSum/shots:0):0.00}s max {resolveMax:0.00}s");
  Time.timeScale=1;
 }
 // Skilled: shoots straight at a reachable cat of the loaded level, preferring ones already touching a twin.
 // Casual: same idea with aim noise and frequent hopeful random shots.
 static Vector2 Choose(GameManager game,string profile,System.Random rng){
  var pg=game.physicsGame;var w=pg.World;Vector2 origin=game.launcher.origin;int level=game.launcher.Current.level;float d=w.config.catDiameter;int mask=(1<<w.catLayer)|(1<<w.arenaLayer);
  Vector2 best=Vector2.zero;float bestScore=float.MinValue;
  foreach(var c in w.Cats){if(!c||c.Role!=PhysicsCatRole.BoardActive||c.merging||c.Node.Data.level!=level)continue;var to=c.Body.position-origin;if(to.y<.5f)continue;var dir=to.normalized;
   var hit=Physics2D.CircleCast(origin,d*.45f,dir,to.magnitude+1,mask);var first=hit.collider?hit.collider.GetComponent<PhysicsCat>():null;bool clear=first==c||(first&&first.Node.Data.level==level);
   int twins=w.Cats.Count(o=>o&&o!=c&&o.Role==PhysicsCatRole.BoardActive&&o.Node.Data.level==level&&Vector2.Distance(o.Body.position,c.Body.position)<d*1.25f);
   float score=(clear?10:0)+twins*4-to.magnitude*.2f;if(score>bestScore){bestScore=score;best=dir;}}
  float noise=profile=="casual"?6f:1.5f;bool random=best==Vector2.zero||(profile=="casual"&&rng.NextDouble()<.3);
  float angle=random?(float)(rng.NextDouble()*110-55):Vector2.SignedAngle(Vector2.up,best);angle+=(float)((rng.NextDouble()*2-1)*noise);
  return (Quaternion.Euler(0,0,angle)*Vector3.up).normalized;
 }
}
