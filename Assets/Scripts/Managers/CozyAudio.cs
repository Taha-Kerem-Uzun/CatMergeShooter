using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace CatMerge {
/// <summary>One persistent soundtrack and seven bounded 2D effect lanes.</summary>
public sealed class CozyAudio : MonoBehaviour {
 static CozyAudio live;
 public static CozyAudio Live {get {if(!live){var go=new GameObject("Cozy Audio");live=go.AddComponent<CozyAudio>();}return live;}}
 public AudioSource MusicSource {get;private set;}
 public int PlayedCount {get;private set;}
 public int MeowCount {get;private set;}
 public SoundEvent LastEvent {get;private set;}
 public int VoiceCount=>voices.Length;
 readonly AudioSource[] voices=new AudioSource[7];
 readonly float[] nextAllowed=new float[12];
 readonly AudioClip[] clips=new AudioClip[12];
 readonly AudioClip[] meows=new AudioClip[3];
 float nextMeow,nextButtons;int meowIndex;bool focused=true;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset(){live=null;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Boot(){_ = Live;}
 void Awake(){
  if(live&&live!=this){Destroy(gameObject);return;}live=this;DontDestroyOnLoad(gameObject);
  string[] names={"Shoot","Bounce","Attach","Merge","Combo2","Win","Lose","Combo2","Combo3","ComboBig","Button","TurboShoot"};
  for(int i=0;i<clips.Length;i++){clips[i]=Resources.Load<AudioClip>("CozyAudio/"+names[i]);nextAllowed[i]=-1;}
  for(int i=0;i<3;i++)meows[i]=Resources.Load<AudioClip>("CozyAudio/Meow"+(i+1));
  MusicSource=Source("Garden Music");MusicSource.clip=Resources.Load<AudioClip>("CozyAudio/CozyGardenLoop");MusicSource.loop=true;MusicSource.volume=0;MusicSource.mute=!CampaignProgress.State.musicEnabled;
  for(int i=0;i<voices.Length;i++){voices[i]=Source("Soft Effect "+i);voices[i].mute=!CampaignProgress.State.soundEnabled;}
  if(MusicSource.clip)MusicSource.Play();SceneManager.sceneLoaded+=SceneLoaded;BindButtons();
 }
 AudioSource Source(string name){var go=new GameObject(name);go.transform.SetParent(transform,false);var s=go.AddComponent<AudioSource>();s.playOnAwake=false;s.spatialBlend=0;s.dopplerLevel=0;s.priority=80;return s;}
 public void Reward(bool trophy,int step){
  if(!CampaignProgress.State.soundEnabled||!focused)return;
  var voice=voices[trophy?5:6];
  var clip=Resources.Load<AudioClip>("CozyAudio/"+(trophy?"Combo3":"Button"));
  if(!clip)return;
  voice.pitch=trophy?(.9f+Mathf.Min(step,2)*.09f):(1f+Mathf.Min(step,8)*.035f);
  voice.PlayOneShot(clip,trophy?.42f:.3f);
 }
 void SceneLoaded(Scene s,LoadSceneMode mode){BindButtons();}
 void BindButtons(){foreach(var b in FindObjectsByType<Button>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(!b.GetComponent<CozyButtonSound>())b.gameObject.AddComponent<CozyButtonSound>();}
 void Update(){
  var state=CampaignProgress.State;MusicSource.mute=!state.musicEnabled||!focused;
  MusicSource.volume=Mathf.MoveTowards(MusicSource.volume,state.musicEnabled?.55f:0,Time.unscaledDeltaTime*.5f);
  foreach(var voice in voices)voice.mute=!state.soundEnabled||!focused;
  if(Time.unscaledTime>=nextButtons){nextButtons=Time.unscaledTime+2f;BindButtons();}
 }
 void OnApplicationFocus(bool value){focused=value;if(!value){foreach(var v in voices)if(v)v.Stop();if(MusicSource)MusicSource.mute=true;}}
 void OnApplicationPause(bool value){OnApplicationFocus(!value);}
 void OnDestroy(){SceneManager.sceneLoaded-=SceneLoaded;if(live==this)live=null;}
 public void Pet(){if(!CampaignProgress.State.soundEnabled||!focused||Time.unscaledTime<nextMeow)return;nextMeow=Time.unscaledTime+.8f;Emit(6,meows[meowIndex++%meows.Length],.38f);MeowCount++;}
 public bool Play(SoundEvent type){
  int i=(int)type;if(i<0||i>=clips.Length||!CampaignProgress.State.soundEnabled||!focused||!clips[i])return false;
  float now=Time.unscaledTime;if(now<nextAllowed[i])return false;
  bool celebration=type==SoundEvent.Combo||type==SoundEvent.Combo2||type==SoundEvent.Combo3||type==SoundEvent.ComboBig;
  int lane=type==SoundEvent.Button?0:type==SoundEvent.Attach||type==SoundEvent.Bounce?1:(type==SoundEvent.Shoot||type==SoundEvent.TurboShoot)?2:type==SoundEvent.Merge?3:celebration?4:5;
  float wait=lane==1?.16f:lane==0?.055f:.10f;nextAllowed[i]=now+wait;
  if(lane==1){nextAllowed[(int)SoundEvent.Attach]=now+wait;nextAllowed[(int)SoundEvent.Bounce]=now+wait;}
  if(celebration)voices[3].Stop();
  float volume=lane==1?.42f:lane==0?.62f:lane==2?.75f:lane==5?.60f:.55f;
  Emit(lane,clips[i],volume);PlayedCount++;LastEvent=type;
  if((type==SoundEvent.Merge||celebration)&&now>=nextMeow){nextMeow=now+.8f;Emit(6,meows[meowIndex++%meows.Length],.42f);MeowCount++;}
  return true;
 }
 void Emit(int lane,AudioClip clip,float volume){if(!clip)return;var v=voices[lane];v.Stop();v.clip=clip;v.volume=volume;v.pitch=1;v.mute=false;v.Play();}
}
}
