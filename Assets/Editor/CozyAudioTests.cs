using System;
using System.Collections;
using System.IO;
using CatMerge;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class CozyAudioTests {
 static int checks;static bool errors;static string real;
 static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);checks++;Debug.Log("AUDIO PASS: "+msg);}
 public static void Run(){SessionState.SetBool("CozyAudioTests",true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod] static void Watch(){EditorApplication.playModeStateChanged+=s=>{if(!SessionState.GetBool("CozyAudioTests",false))return;if(s==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Tests;new GameObject("Audio Tests").AddComponent<PhysicsTestDriver>();}if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("CozyAudioTests",false);if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)&&!errors?0:1);}};}
 static IEnumerator Tests(){
  Application.logMessageReceived+=(m,t,k)=>{if(k==LogType.Error||k==LogType.Exception)errors=true;};
  real=CampaignProgress.StorageRoot;CampaignProgress.UseStorage(Path.GetFullPath("AudioReports/TestSave-"+DateTime.UtcNow.Ticks));
  var audio=CozyAudio.Live;
  // Batch mode may report no focus, while real app focus must still gate playback.
  audio.SendMessage("OnApplicationFocus",true);yield return null;
  Check(audio.MusicSource.clip&&audio.MusicSource.loop,"Loop loaded and enabled");
  Check(audio.VoiceCount==7&&audio.GetComponentsInChildren<AudioSource>().Length==8,"Fixed seven-voice pool plus one music source");
  foreach(string name in new[]{"Shoot","Bounce","Attach","Merge","Combo2","Combo3","ComboBig","Win","Lose","Button","Meow1","Meow2","Meow3","CozyGardenLoop"}){
   var clip=Resources.Load<AudioClip>("CozyAudio/"+name);Check(clip&&clip.length>0,"Imported "+name);
   var importer=(AudioImporter)AssetImporter.GetAtPath("Assets/Resources/CozyAudio/"+name+".wav");Check(importer.defaultSampleSettings.loadType==(name=="CozyGardenLoop"?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad),"Memory policy "+name);
  }
  CampaignProgress.SetAudioSettings(false,true);yield return null;int before=audio.PlayedCount;
  Check(!audio.Play(SoundEvent.Merge)&&audio.PlayedCount==before&&!audio.MusicSource.mute,"Effects off keeps music on");
  CampaignProgress.SetAudioSettings(true,false);yield return null;
  Check(audio.MusicSource.mute&&audio.Play(SoundEvent.Merge),"Music off keeps effects on");
  Check(audio.MeowCount==1,"Merge triggers meow");Check(!audio.Play(SoundEvent.Merge),"Repeated merge is rate limited");
  yield return new WaitForSecondsRealtime(.18f);Check(audio.Play(SoundEvent.Attach)&&!audio.Play(SoundEvent.Bounce),"Shared contact limiter");
  foreach(var e in new[]{SoundEvent.Combo2,SoundEvent.Combo3,SoundEvent.ComboBig}){yield return new WaitForSecondsRealtime(.12f);Check(audio.Play(e)&&audio.LastEvent==e,"Distinct cue "+e);}
  before=audio.PlayedCount;for(int i=0;i<1000;i++)audio.Play(SoundEvent.Bounce);Check(audio.PlayedCount-before<=1&&audio.GetComponentsInChildren<AudioSource>().Length==8,"Collision stress stays bounded");
  yield return new WaitForSecondsRealtime(.12f);
  var buttonObject=new GameObject("Audio Test Button",typeof(RectTransform),typeof(Image),typeof(Button),typeof(CozyButtonFeedback));var button=buttonObject.GetComponent<Button>();before=audio.PlayedCount;button.onClick.Invoke();Check(audio.PlayedCount==before+1,"Button plays exactly once");button.interactable=false;yield return new WaitForSecondsRealtime(.1f);before=audio.PlayedCount;button.onClick.Invoke();Check(audio.PlayedCount==before,"Disabled button remains silent");UnityEngine.Object.Destroy(buttonObject);
  var same=audio.MusicSource;GameManager.SelectedLevel=0;SceneManager.LoadScene("Game");yield return null;yield return null;audio.SendMessage("OnApplicationFocus",true);
  var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;
  Check(game.physicsGame.Initialized&&game.audioManager.musicSource==same,"Gameplay shares persistent music");
  Check(UnityEngine.Object.FindObjectsByType<CozyAudio>(FindObjectsSortMode.None).Length==1,"No duplicate soundtrack after scene change");
  before=audio.PlayedCount;game.Shoot(Vector2.up);Check(audio.PlayedCount>before&&audio.LastEvent==SoundEvent.Shoot,"Actual cat launch calls sound");
  Time.timeScale=0;yield return new WaitForSecondsRealtime(.12f);Check(audio.Play(SoundEvent.Button),"Pause menu sounds use unscaled time");Time.timeScale=1;
  audio.SendMessage("OnApplicationFocus",false);Check(!audio.Play(SoundEvent.Win)&&audio.MusicSource.mute,"Background app is silent");audio.SendMessage("OnApplicationFocus",true);
  CampaignProgress.SetAudioSettings(false,false);var root=CampaignProgress.StorageRoot;CampaignProgress.UseStorage(root);Check(!CampaignProgress.State.soundEnabled&&!CampaignProgress.State.musicEnabled,"Independent settings persist");
  SceneManager.LoadScene("MainMenu");yield return null;yield return null;Check(CozyAudio.Live.MusicSource==same,"Return to menu retains soundtrack");
  Check(!errors,"No logged exceptions");Directory.CreateDirectory("AudioReports");File.WriteAllText("AudioReports/AudioTests.PASS.txt",checks+" checks passed; real save untouched");CampaignProgress.UseStorage(real);
 }
}
