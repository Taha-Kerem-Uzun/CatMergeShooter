using UnityEngine;
namespace CatMerge {
public enum SoundEvent{Shoot,Bounce,Attach,Merge,Combo,Win,Lose,Combo2,Combo3,ComboBig,Button,TurboShoot}
[RequireComponent(typeof(AudioSource))] public class AudioManager : MonoBehaviour {
 public AudioClip music;public AudioSource musicSource;
 void Awake(){GetComponent<AudioSource>().playOnAwake=false;GetComponent<AudioSource>().Stop();musicSource=CozyAudio.Live.MusicSource;}
 public AudioClip shoot,bounce,attach,merge,combo,win,lose,combo2,combo3,comboBig;
 public void Play(SoundEvent type){CozyAudio.Live.Play(type);}
}
}
