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
public static class LanguageVisuals {
 static string real;
 public static void Run(){
  var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);
  var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});
  var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});
  group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
  SessionState.SetBool("LanguageHadPref",PlayerPrefs.HasKey("CatMerge.Language"));SessionState.SetString("LanguageOriginal",PlayerPrefs.GetString("CatMerge.Language","tr"));SessionState.SetBool("LanguageVisuals",true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();
 }
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool("LanguageVisuals",false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Capture;new GameObject("Hub Visual Capture").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("LanguageVisuals",false);if(SessionState.GetBool("LanguageHadPref",false))PlayerPrefs.SetString("CatMerge.Language",SessionState.GetString("LanguageOriginal","tr"));else PlayerPrefs.DeleteKey("CatMerge.Language");PlayerPrefs.Save();if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static IEnumerator Snap(string name){float deadline=Time.realtimeSinceStartup+5;while(CozySceneTransition.Busy&&Time.realtimeSinceStartup<deadline)yield return null;for(int i=0;i<8;i++)yield return null;ScreenCapture.CaptureScreenshot(Path.GetFullPath("CozyHubReports/"+name+".png"));for(int i=0;i<8;i++)yield return null;}
 static int checks;static bool errors;
 static void Check(bool value,string message){if(!value)throw new Exception(message);checks++;Debug.Log("SCROLL POLISH PASS: "+message);}
 static Text Find(string name)=>UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None).First(t=>t.name==name);
 static IEnumerator Capture(){
 Application.logMessageReceived+=(m,t,k)=>{if(k==LogType.Error||k==LogType.Exception)errors=true;};real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("CozyHubReports/LanguageSave-"+DateTime.UtcNow.Ticks);Directory.CreateDirectory(storage);var source=Path.Combine(real,"progression.json");if(File.Exists(source))File.Copy(source,Path.Combine(storage,"progression.json"),true);CampaignProgress.UseStorage(storage);SceneManager.LoadScene("MainMenu");yield return null;yield return null;
 var front=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();Check(front&&front.Initialized,"Front initialized");
 var table=JsonUtility.FromJson<CozyLocalization.Table>(Resources.Load<TextAsset>("Localization/CozyStrings").text);
 foreach(var entry in table.entries)Check(entry.values.Length==CozyLocalization.Codes.Length&&entry.values.All(v=>!string.IsNullOrEmpty(v)),"Six translations: "+entry.source);
 foreach(string code in CozyLocalization.Codes){int index=Array.IndexOf(CozyLocalization.Codes,code);front.OpenSettings();front.LanguageButtons[index].onClick.Invoke();yield return null;Check(CozyLocalization.Current==code&&PlayerPrefs.GetString("CatMerge.Language")==code,"Real language button saves "+code);Check(Find("Title").text==CozyLocalization.T("AYARLAR"),"Settings updates immediately "+code);CozyLocalization.ReloadPreference();Check(CozyLocalization.Current==code,"Language survives preference reload "+code);
 Check(CozyLocalization.T("BÖLÜM 29")==table.entries.First(e=>e.source=="BÖLÜM {0}").values[index].Replace("{0}","29"),"Dynamic level translated "+code);
 if(code=="zh"||code=="ja"){var font=CozyLocalization.FontFor();foreach(char c in string.Concat(table.entries.Select(e=>e.values[index])).Distinct())if(c>='\u3000'&&!char.IsWhiteSpace(c))Check(font.HasCharacter(c),"CJK glyph "+code+" "+c);}
 yield return Snap("LanguageSettings-"+code);front.CloseSettings();front.ShowHub(1);yield return null;yield return null;Check(Find("Title Text").text==CozyLocalization.T("MAĞAZA"),"Shop translated "+code);yield return Snap("LanguageShop-"+code);front.ShowHub(2);yield return null;yield return null;Check(Find("Title Text").text==CozyLocalization.T("SIRALAMA"),"Ranks translated "+code);
 GameManager.SelectedLevel=0;SceneManager.LoadScene("Game");yield return null;yield return null;var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;yield return null;Check(Find("Level").text==CozyLocalization.T("BÖLÜM 1"),"Gameplay translated "+code);var hud=game.GetComponent<CozyGameHUD>();hud.PauseButton.onClick.Invoke();yield return null;Check(Find("Modal Title").text==CozyLocalization.T("MİNİK BİR MOLA"),"Pause translated "+code);yield return Snap("LanguagePause-"+code);hud.ResumeButton.onClick.Invoke();game.FinishPhysics(true,"",1,1);yield return new WaitForSecondsRealtime(3.5f);yield return null;Check(Find("Crisp Result Heading").text==CozyLocalization.T("PERFECT!")||Find("Crisp Result Heading").text==CozyLocalization.T("GREAT!")||Find("Crisp Result Heading").text==CozyLocalization.T("BÖLÜM TAMAM!"),"Results translated "+code);yield return Snap("LanguageResult-"+code);
 SceneManager.LoadScene("MainMenu");yield return null;yield return null;front=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();Check(Find("Title Text").text==CozyLocalization.T("KEDİ YOLU"),"Language survives scene change "+code);
 }
 Check(!errors,"No runtime errors");File.WriteAllText("CozyHubReports/Languages.PASS.txt",checks+" checks PASS: six real language buttons, immediate UI updates, saved preference reload, scene persistence, dynamic HUD, pause/results/shop/ranks, CJK glyph coverage.");CampaignProgress.UseStorage(real);
 }
}
