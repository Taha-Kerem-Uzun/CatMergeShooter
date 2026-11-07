#if MEWLUME_PLAYTEST && DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace CatMerge {
/// <summary>Opt-in device smoke runner. Absent from ordinary production builds.</summary>
public sealed class CozyDevicePlaytest:MonoBehaviour {
 [Serializable]public class Result {public string utc,platform,device,gpu,reportPath;public int checks,shots,levels;public bool passed;public float durationSeconds,averageFrameMs;public long managedBytes;public string[] failures;}
 Result report=new Result();List<string> failures=new List<string>();string originalStorage,originalLanguage;float started,frameTime;int frames;bool running;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Boot(){
  bool requested=Environment.GetCommandLineArgs().Contains("-mewlume-smoke");
  #if UNITY_ANDROID && !UNITY_EDITOR
  try{using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))using(var intent=activity.Call<AndroidJavaObject>("getIntent")){requested|=intent.Call<bool>("getBooleanExtra","mewlume_smoke",false);if(requested)intent.Call<AndroidJavaObject>("removeExtra","mewlume_smoke")?.Dispose();}}catch(Exception e){Debug.LogWarning("Smoke argument: "+e.GetType().Name);}
  #endif
  if(requested&&!FindAnyObjectByType<CozyDevicePlaytest>()){var go=new GameObject("Device Playtest Runner");DontDestroyOnLoad(go);go.AddComponent<CozyDevicePlaytest>();}
 }
 void Check(bool ok,string label){report.checks++;if(!ok)throw new Exception(label);Debug.Log("DEVICE TEST PASS: "+label);}
 void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)failures.Add(message);}
 void Update(){if(running&&Time.unscaledDeltaTime<.2f){frameTime+=Time.unscaledDeltaTime;frames++;}}
 IEnumerator Start(){
  started=Time.realtimeSinceStartup;originalStorage=CampaignProgress.StorageRoot;originalLanguage=CozyLocalization.Current;
  report.utc=DateTime.UtcNow.ToString("o");report.platform=Application.platform.ToString();report.device=SystemInfo.deviceModel;report.gpu=SystemInfo.graphicsDeviceName;
  string root=Path.Combine(Application.persistentDataPath,"PlaytestReports",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(root);report.reportPath=Path.Combine(root,"DeviceSmoke.json");
  CampaignProgress.UseStorage(Path.Combine(root,"IsolatedSave"));CampaignProgress.State.highestUnlocked=400;CampaignProgress.State.coins=10000;CampaignProgress.Save();
  Application.logMessageReceived+=Log;running=true;
  var stack=new Stack<IEnumerator>();stack.Push(Tests());
  while(stack.Count>0){object next=null;bool done=false;try{done=!stack.Peek().MoveNext();if(!done)next=stack.Peek().Current;}catch(Exception e){failures.Add(e.ToString());break;}if(done){stack.Pop();continue;}if(next is IEnumerator nested){stack.Push(nested);continue;}yield return next;}
  running=false;Time.timeScale=1;Application.logMessageReceived-=Log;
  // Unload the test Game before restoring the user's storage root.
  SceneManager.LoadScene("MainMenu");yield return null;CampaignProgress.UseStorage(originalStorage);CozyLocalization.SetLanguage(originalLanguage,false);
  report.durationSeconds=Time.realtimeSinceStartup-started;report.averageFrameMs=frames>0?frameTime/frames*1000:0;report.managedBytes=GC.GetTotalMemory(false);report.failures=failures.ToArray();report.passed=failures.Count==0;
  File.WriteAllText(report.reportPath,JsonUtility.ToJson(report,true));Debug.Log("DEVICE TEST RESULT: "+(report.passed?"PASS":"FAIL")+" checks="+report.checks+" report="+report.reportPath);
  if(Environment.GetCommandLineArgs().Contains("-mewlume-quit"))Application.Quit(report.passed?0:1);
 }
 IEnumerator Tests(){
  // BootController may still be finishing its first scene transition.
  yield return null;yield return null;SceneManager.LoadScene("MainMenu");yield return null;yield return null;
  var front=FindAnyObjectByType<CozyFrontEnd>();Check(front&&front.Initialized,"Main menu initializes in a built player");Check(front.LanguageButtons.Length==46,"All language choices ship");
  front.OpenSettings();Check(front.SettingsOpen,"Settings opens");front.ToggleSound();front.ToggleMusic();Check(!CampaignProgress.State.soundEnabled&&!CampaignProgress.State.musicEnabled,"Independent audio controls persist");front.ToggleSound();front.ToggleMusic();front.CloseSettings();
  var audio=CozyAudio.Live;Check(audio&&audio.MusicSource.clip&&audio.MusicSource.loop,"Music and effects load in player");
  front.ShowCollection(CozyCosmeticKind.Bubble);yield return null;Check(GameObject.Find("Item Art")!=null,"Shop cosmetics load");Check(CozyStorePrices.Preview("catmerge.mini_paw","US").label=="$4.99"&&CozyStorePrices.Preview("catmerge.mini_paw","TR").currency=="TRY","Regional preview plan ships");
  Check(CozyCosmetics.Buy("bubble_strawberry",out _)&&CozyCosmetics.Buy("figure_teacup",out _)&&CozyCosmetics.Buy("background_blossom",out _),"Cosmetic purchase and equipped save work");
  foreach(int level in new[]{1,6,20,90,210,360}){
   GameManager.SelectedLevel=level-1;SceneManager.LoadScene("Game");yield return null;yield return null;yield return null;var game=FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;
   Check(game.physicsGame&&game.physicsGame.Initialized,"Physics loads L"+level);Check(game.GetComponent<CozyGameHUD>().Initialized,"HUD loads L"+level);Check(GameObject.Find("Equipped Figurine")!=null,"Equipped figure loads L"+level);
   game.Pause();Check(game.State==GameState.Paused&&Time.timeScale==0,"Pause L"+level);game.Pause();Check(game.State==GameState.ReadyToAim&&Time.timeScale==1,"Resume L"+level);
   foreach(var direction in game.levels.Current.physicsPuzzle.certificate.directions){Check(game.State==GameState.ReadyToAim,"Ready to launch L"+level);game.Shoot(direction);report.shots++;float deadline=Time.realtimeSinceStartup+20;while(game.State!=GameState.ReadyToAim&&game.State!=GameState.Won&&game.State!=GameState.Lost&&Time.realtimeSinceStartup<deadline)yield return null;Check(game.State==GameState.ReadyToAim||game.State==GameState.Won,"Shot resolves L"+level);if(game.State==GameState.Won)break;}
   Check(game.State==GameState.Won,"Real projectile route wins L"+level);Check(game.EarnedStars>=1,"Win reward L"+level);if(level>=6)Check(game.physicsGame.HighestCombo>=2,"Real combo L"+level);report.levels++;
   yield return new WaitForSecondsRealtime(3.2f);Check(game.GetComponent<AssetVictoryCanvas>()!=null,"Result screen loads L"+level);
  }
  Check(FindObjectsByType<CozyAudio>(FindObjectsSortMode.None).Length==1,"Single soundtrack across scene changes");Check(Screen.width>0&&Screen.height>0,"Rendering surface available");
 }
}
}
#endif
