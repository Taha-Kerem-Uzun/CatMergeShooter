using System;
using System.Collections;
using System.Reflection;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.IO;
using CatMerge;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
public static class ComboPolishVisuals {
 static string real;
 public static void Run(){
  var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);
  var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});
  var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});
  group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
  SessionState.SetBool("LanguageHadPref",PlayerPrefs.HasKey("CatMerge.Language"));SessionState.SetString("LanguageOriginal",PlayerPrefs.GetString("CatMerge.Language","tr"));SessionState.SetBool("ComboPolishVisuals",true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool("ComboPolishVisuals",false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Capture;new GameObject("Hub Visual Capture").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("ComboPolishVisuals",false);if(SessionState.GetBool("LanguageHadPref",false))PlayerPrefs.SetString("CatMerge.Language",SessionState.GetString("LanguageOriginal","tr"));else PlayerPrefs.DeleteKey("CatMerge.Language");PlayerPrefs.Save();if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static IEnumerator Snap(string name){float deadline=Time.realtimeSinceStartup+5;while(CozySceneTransition.Busy&&Time.realtimeSinceStartup<deadline)yield return null;for(int i=0;i<8;i++)yield return null;ScreenCapture.CaptureScreenshot(Path.GetFullPath("ComboReports/"+name+".png"));for(int i=0;i<8;i++)yield return null;}
 static int checks;static bool errors;
 static void Check(bool value,string message){if(!value)throw new Exception(message);checks++;Debug.Log("SCROLL POLISH PASS: "+message);}
 static Text Find(string name)=>UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None).First(t=>t.name==name);
 static IEnumerator Capture(){Application.logMessageReceived+=(m,t,k)=>{if(k==LogType.Error||k==LogType.Exception)errors=true;};real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("ComboReports/VisualSave-"+DateTime.UtcNow.Ticks);Directory.CreateDirectory(storage);var save=Path.Combine(real,"progression.json");if(File.Exists(save))File.Copy(save,Path.Combine(storage,"progression.json"));CampaignProgress.UseStorage(storage);CampaignProgress.State.highestUnlocked=400;CozyLocalization.SetLanguage("tr",false);
 GameManager.SelectedLevel=359;SceneManager.LoadScene("Game");yield return null;yield return null;var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;var sides=game.GetComponent<CozyComboSides>();Check(sides&&sides.CapacityCount==160,"Pooled side effects initialized");yield return Snap("ComboLateLayout");int score=game.score.Score;int previous=0;float size=0,life=0;foreach(int combo in new[]{2,3,5}){game.GetComponent<ComboFeedback>().Merge(new PhysicsMergeEvent{source=game.Cat(4),result=game.Cat(5),combo=combo,position=new Vector2(0,2)},100);Check(sides.LastCount>previous&&sides.LastSize>size&&sides.LastLifetime>life,"Combo scales count size duration "+combo);previous=sides.LastCount;size=sides.LastSize;life=sides.LastLifetime;yield return new WaitForSecondsRealtime(.15f);yield return Snap("ComboSides-"+combo);yield return new WaitForSecondsRealtime(3.6f);Check(sides.ActiveCount==0,"Effects expire "+combo);}
 int objects=sides.GetComponentsInChildren<Image>(true).Length;for(int i=0;i<100;i++)sides.Play(8);Check(sides.ActiveCount<=96&&sides.GetComponentsInChildren<Image>(true).Length==objects,"Repeated combos reuse bounded image pool");Check(sides.GetComponentsInChildren<Image>(true).Where(i=>i.name.StartsWith("Pastel Side Spark")).All(i=>!i.raycastTarget),"Effect images never block aiming");game.Pause();int active=sides.ActiveCount;yield return new WaitForSecondsRealtime(.3f);Check(sides.ActiveCount==active,"Particles freeze while paused");game.Pause();yield return new WaitForSecondsRealtime(2);Check(sides.ActiveCount==0&&game.score.Score==score,"Cosmetics do not change score and fade after resume");
 foreach(int n in new[]{20,90,210,360}){GameManager.SelectedLevel=n-1;SceneManager.LoadScene("Game");yield return null;yield return null;game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;Check(game.levels.Current.levelNumber==n,"Requested level loaded "+n);foreach(var direction in game.levels.Current.physicsPuzzle.certificate.directions){game.Shoot(direction);float deadline=Time.realtimeSinceStartup+15;while(game.State!=GameState.ReadyToAim&&game.State!=GameState.Won&&game.State!=GameState.Lost&&Time.realtimeSinceStartup<deadline)yield return null;if(game.State==GameState.Won)break;}Check(game.State==GameState.Won,"Live new combo layout wins L"+n);Check(game.physicsGame.HighestCombo>=2,"Actual chain merge L"+n);}
 Check(!errors,"No runtime errors");File.WriteAllText("ComboReports/Visuals.PASS.txt",checks+" checks PASS: scalable side effects, fixed pool, no input blocking, pause/fade, cosmetics preserve score, four live revised levels won with real combos.");CampaignProgress.UseStorage(real);}
}

