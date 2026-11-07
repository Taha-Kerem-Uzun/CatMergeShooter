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
public static class SettingsShopVisuals {
 static string real;
 public static void Run(){
  var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);
  var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});
  var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});
  group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
  SessionState.SetBool("SettingsShopVisuals",true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool("SettingsShopVisuals",false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Capture;new GameObject("Hub Visual Capture").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("SettingsShopVisuals",false);if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static IEnumerator Snap(string name){float deadline=Time.realtimeSinceStartup+5;while(CozySceneTransition.Busy&&Time.realtimeSinceStartup<deadline)yield return null;for(int i=0;i<8;i++)yield return null;ScreenCapture.CaptureScreenshot(Path.GetFullPath("CozyHubReports/"+name+".png"));for(int i=0;i<8;i++)yield return null;}
 static int checks;static bool errors;
 static void Check(bool value,string message){if(!value)throw new Exception(message);checks++;Debug.Log("SCROLL POLISH PASS: "+message);}
 static IEnumerator Capture(){
 Application.logMessageReceived+=(m,t,k)=>{if(k==LogType.Error||k==LogType.Exception)errors=true;};real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("CozyHubReports/SettingsShopSave-"+DateTime.UtcNow.Ticks);Directory.CreateDirectory(storage);var source=Path.Combine(real,"progression.json");if(File.Exists(source))File.Copy(source,Path.Combine(storage,"progression.json"),true);CampaignProgress.UseStorage(storage);SceneManager.LoadScene("MainMenu");yield return null;yield return null;
 var front=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();Check(front&&front.Initialized,"Front initialized");Check(CozyHDArt.Live.settings&&CozyHDArt.Live.settings.rect.height==1536,"New full-resolution settings art assigned");
 bool sound=CampaignProgress.State.soundEnabled,music=CampaignProgress.State.musicEnabled;front.OpenSettings();yield return Snap("CozySettings");front.ToggleSound();Check(CampaignProgress.State.soundEnabled!=sound&&CampaignProgress.State.musicEnabled==music,"Sound toggle independent");front.ToggleMusic();Check(CampaignProgress.State.musicEnabled!=music,"Music toggle works");yield return Snap("CozySettingsToggled");front.CloseSettings();front.OpenSettings();Check(front.SettingsOpen,"Settings reopen");front.ToggleSound();front.ToggleMusic();front.CloseSettings();front.ShowHub(1);yield return null;yield return null;Canvas.ForceUpdateCanvases();
 var cards=front.GetComponentsInChildren<RectTransform>(true).Where(t=>t.name.StartsWith("Bundle Card ")).ToArray();
 // UI is hosted on its own canvas outside the component hierarchy.
 cards=UnityEngine.Object.FindObjectsByType<RectTransform>(FindObjectsSortMode.None).Where(t=>t.name.StartsWith("Bundle Card ")).ToArray();Check(cards.Length==3,"Three bundle cards");
 foreach(var card in cards){foreach(var text in card.GetComponentsInChildren<Text>()){var r=text.rectTransform;Check(text.fontSize>=22,"Readable shop font "+text.name);if(text.name.EndsWith(" Amount")||text.name.EndsWith(" Label")||text.name=="Bundle Title"){float top=-r.anchoredPosition.y-r.rect.height/2;Check(top>=77&&top+r.rect.height<=247,"Text stays inside painted card "+text.name);Check(text.preferredWidth<=r.rect.width+1&&text.preferredHeight<=r.rect.height+1,"Text fits without clipping "+text.text);}}Check(!card.GetComponentInChildren<Button>().interactable,"Unavailable purchases remain disabled");}
 yield return Snap("CozyShopReadable");Check(!errors,"No runtime errors");File.WriteAllText("CozyHubReports/SettingsShop.PASS.txt",checks+" checks PASS: new settings artwork, independent toggles, three readable cards, content inside painted borders, checkout gating, no runtime errors.");CampaignProgress.UseStorage(real);
 }
}
