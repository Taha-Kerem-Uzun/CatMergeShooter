using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace CatMerge {
public class CozyButtonFeedback:MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler {
 bool held;float released=-1;Button button;
 void Awake(){button=GetComponent<Button>();if(button&&!GetComponent<CozyButtonSound>())gameObject.AddComponent<CozyButtonSound>();}
 public void OnPointerDown(PointerEventData e){if(button&&button.interactable){held=true;released=-1;transform.localScale=Vector3.one*.94f;}}
 public void OnPointerUp(PointerEventData e){if(held){held=false;released=Time.unscaledTime;}}
 public void OnPointerExit(PointerEventData e){if(held){held=false;released=Time.unscaledTime;}}
 void Update(){if(held)return;if(released<0)return;float age=Time.unscaledTime-released;float scale=age<.07f?Mathf.Lerp(.94f,1.02f,age/.07f):Mathf.Lerp(1.02f,1,Mathf.Clamp01((age-.07f)/.13f));transform.localScale=Vector3.one*scale;if(age>=.2f)released=-1;}
 void OnDisable(){held=false;released=-1;transform.localScale=Vector3.one;}
}
}
