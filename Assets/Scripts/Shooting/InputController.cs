using UnityEngine;
namespace CatMerge {
public class InputController : MonoBehaviour {
 public bool releaseToShoot;public Vector2 Pointer {get;private set;} public bool ShootPressed {get;private set;}
 public void Sample(){ShootPressed=false;if(!Application.isFocused)return;
#if UNITY_EDITOR
 var focused=UnityEditor.EditorWindow.focusedWindow;if(!focused||focused.GetType().Name!="GameView")return;
#endif
 if(Input.touchCount>0){var t=Input.GetTouch(0);Pointer=t.position;ShootPressed=t.phase==TouchPhase.Ended;}else{Pointer=Input.mousePosition;ShootPressed=releaseToShoot?Input.GetMouseButtonUp(0):Input.GetMouseButtonDown(0);}}
}
}


