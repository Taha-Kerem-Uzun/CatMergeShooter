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
public static class Global46ComboCheck {
 static string real;
 public static void Run(){
  var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);
  var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});
  var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});
  group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
  SessionState.SetBool("LanguageHadPref",PlayerPrefs.HasKey("CatMerge.Language"));SessionState.SetString("LanguageOriginal",PlayerPrefs.GetString("CatMerge.Language","tr"));SessionState.SetBool("Global46ComboCheck",true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool("Global46ComboCheck",false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Capture;new GameObject("Hub Visual Capture").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("Global46ComboCheck",false);if(SessionState.GetBool("LanguageHadPref",false))PlayerPrefs.SetString("CatMerge.Language",SessionState.GetString("LanguageOriginal","tr"));else PlayerPrefs.DeleteKey("CatMerge.Language");PlayerPrefs.Save();if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static IEnumerator Snap(string name){float deadline=Time.realtimeSinceStartup+5;while(CozySceneTransition.Busy&&Time.realtimeSinceStartup<deadline)yield return null;for(int i=0;i<8;i++)yield return null;ScreenCapture.CaptureScreenshot(Path.GetFullPath("CozyHubReports/"+name+".png"));for(int i=0;i<8;i++)yield return null;}
 static int checks;static bool errors;
 static void Check(bool value,string message){if(!value)throw new Exception(message);checks++;Debug.Log("SCROLL POLISH PASS: "+message);}
 static Text Find(string name)=>UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None).First(t=>t.name==name);
 static IEnumerator Capture(){Application.logMessageReceived+=(m,t,k)=>{if(k==LogType.Error||k==LogType.Exception)errors=true;};real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("CozyHubReports/Combo46Save-"+DateTime.UtcNow.Ticks);Directory.CreateDirectory(storage);CampaignProgress.UseStorage(storage);CampaignProgress.State.highestUnlocked=400;CozyLocalization.SetLanguage("ar",false);GameManager.SelectedLevel=30;SceneManager.LoadScene("Game");yield return null;yield return null;var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;Check(game.levels.Current.levelNumber==31,"Actual level 31 loaded");int attempts=0;while(game.launcher.Current.level!=1&&attempts++<20)game.launcher.Advance();game.physicsGame.RefreshHelperPreviews();Check(game.launcher.Current.level==1,"L31 white ready");yield return Snap("Global46WhiteCat31");game.Shoot(Vector2.up);Check(game.physicsGame.World.Cats.Any(c=>c.Role==PhysicsCatRole.Projectile&&c.Node.Data.level==1),"Actual white projectile fired");game.GetComponent<ComboFeedback>().Merge(new PhysicsMergeEvent{source=game.Cat(1),result=game.Cat(2),combo=3,position=Vector2.zero},100);yield return new WaitForSecondsRealtime(.1f);yield return Snap("Global46Combo-ar");Check(UnityEngine.Object.FindAnyObjectByType<CozyComboLocaleLayer>(),"Complex combo uses localized canvas");Check(UnityEngine.Object.FindObjectsByType<CozyShapedText>(FindObjectsSortMode.None).Any(t=>t.name.StartsWith("Localized combo")&&t.UsingAdvanced),"Combo text uses advanced shaping");SceneManager.LoadScene("MainMenu");yield return null;yield return null;var front=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();front.OpenSettings();yield return Snap("Global46Settings-ar");front.OpenLanguageMenu();yield return Snap("Global46Picker-ar");Check(!errors,"No runtime errors");File.WriteAllText("CozyHubReports/Global46Combo.PASS.txt",checks+" checks PASS: actual white projectile, shaped combo captions, final RTL settings/picker.");CampaignProgress.UseStorage(real);}
}

