using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
[RequireComponent(typeof(Button))]
public sealed class CozyButtonSound:MonoBehaviour {
 Button button;
 void Awake(){button=GetComponent<Button>();button.onClick.AddListener(Click);}
 void Click(){if(button&&button.interactable)CozyAudio.Live.Play(SoundEvent.Button);}
 void OnDestroy(){if(button)button.onClick.RemoveListener(Click);}
}
}
