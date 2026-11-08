using System;
using System.Collections;
using System.Reflection;
using System.IO;
using CatMerge;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class CozyHomeArtVisual {
 public static void Run(){
  var a=typeof(Editor).Assembly;var type=a.GetType("UnityEditor.GameViewSizes");var instance=typeof(ScriptableSingleton<>).MakeGenericType(type).GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);var group=type.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(a.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});var st=a.GetType("UnityEditor.GameViewSizeType");var ctor=a.GetType("UnityEditor.GameViewSize").GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{st,typeof(int),typeof(int),typeof(string)},null);group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{ctor.Invoke(new[]{Enum.Parse(st,"FixedResolution"),(object)720,1280,"Cat Home QA"})});var view=EditorWindow.GetWindow(a.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null)-1);view.Focus();
  SessionState.SetString("HomeArtOldLanguage",CozyLocalization.Current);SessionState.SetBool("HomeArtVisual",true);SessionState.SetBool("PhysicsTestsPassed",false);UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=s=>{if(!SessionState.GetBool("HomeArtVisual",false))return;if(s==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Capture;new GameObject("Home Art QA").AddComponent<PhysicsTestDriver>();}if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("HomeArtVisual",false);CozyLocalization.SetLanguage(SessionState.GetString("HomeArtOldLanguage","tr"));EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static IEnumerator Snap(string name){for(int i=0;i<14;i++)yield return null;ScreenCapture.CaptureScreenshot(Path.GetFullPath("HomeArtReports/"+name+".png"));for(int i=0;i<8;i++)yield return null;}
 static IEnumerator Capture(){Application.runInBackground=true;Directory.CreateDirectory("HomeArtReports");CampaignProgress.UseStorage(Path.GetFullPath("HomeArtReports/Save-"+DateTime.UtcNow.Ticks));CampaignProgress.State.highestUnlocked=400;CampaignProgress.State.discoveredCats=63;CozyLocalization.SetLanguage("tr");SceneManager.LoadScene("MainMenu");yield return null;yield return null;
  foreach(string name in new[]{"Cushion","Bowl","ScratchTree","Yarn","Brush","AlbumCard"})if(!CozyHomeArt.Get(name))throw new Exception("Missing sprite "+name);if(!CozyHomeArt.Room)throw new Exception("Missing room art");
  var menu=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();menu.OpenCatHome(false);yield return Snap("Album");menu.OpenCatHome(true);yield return Snap("EmptyRoom");CampaignProgress.State.roomFurniture=7;menu.OpenCatHome(true);yield return Snap("DecoratedRoom");
  GameManager.SelectedLevel=4;SceneManager.LoadScene("Game");yield return null;yield return null;yield return Snap("YarnAndBrush");if(!GameObject.Find("Illustrated yarn ball"))throw new Exception("Missing yarn graphic");Debug.Log("HOME ART VISUAL PASS: six sprites, room, album, furniture, yarn and brush.");
 }
}

