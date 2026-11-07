using System;
using System.Collections;
using System.Reflection;
using System.IO;
using CatMerge;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
public static class CozyHubVisuals {
 static string real;
 public static void Run(){
  var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);
  var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});
  var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});
  group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
  SessionState.SetBool("CozyHubVisuals",true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool("CozyHubVisuals",false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Capture;new GameObject("Hub Visual Capture").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("CozyHubVisuals",false);if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static IEnumerator Snap(string name){for(int i=0;i<8;i++)yield return null;ScreenCapture.CaptureScreenshot(Path.GetFullPath("CozyHubReports/"+name+".png"));for(int i=0;i<8;i++)yield return null;}
 static IEnumerator Capture(){real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("CozyHubReports/VisualSave");Directory.CreateDirectory(storage);var source=Path.Combine(real,"progression.json");if(File.Exists(source))File.Copy(source,Path.Combine(storage,"progression.json"),true);CampaignProgress.UseStorage(storage);SceneManager.LoadScene("MainMenu");yield return null;yield return null;var front=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();yield return Snap("Map");front.ShowHub(1);yield return Snap("Shop");front.ShowHub(2);yield return Snap("Records");GameManager.SelectedLevel=0;SceneManager.LoadScene("Game");yield return null;yield return null;yield return Snap("Helpers");CampaignProgress.UseStorage(real);}
}
