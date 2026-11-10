using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
namespace CatMerge {
// Own the gesture from its beginning; a UI press cannot become a delayed shot.
public sealed class ShotGesture {
 public bool Active {get;private set;}
 public int PointerId {get;private set;}
 public void Begin(int id,bool blocked){Cancel();if(!blocked){PointerId=id;Active=true;}}
 public bool End(int id,bool blocked){bool shoot=Active&&id==PointerId&&!blocked;if(id==PointerId)Cancel();return shoot;}
 public void Cancel(){Active=false;PointerId=int.MinValue;}
}
public class InputController : MonoBehaviour {
 public bool releaseToShoot;public Vector2 Pointer {get;private set;} public bool ShootPressed {get;private set;}
 public bool IsAiming=>gesture.Active;
 readonly ShotGesture gesture=new ShotGesture();readonly List<RaycastResult> hits=new List<RaycastResult>(16);
 PointerEventData eventData;EventSystem eventSystem;
 bool OverUI(Vector2 point){var events=EventSystem.current;if(!events)return false;if(eventSystem!=events){eventSystem=events;eventData=new PointerEventData(events);}eventData.Reset();eventData.position=point;hits.Clear();events.RaycastAll(eventData,hits);return hits.Count>0;}
 public void CancelGesture(){gesture.Cancel();ShootPressed=false;}
 public void Sample(){ShootPressed=false;if(!enabled||!Application.isFocused){CancelGesture();return;}
#if UNITY_EDITOR
 var focused=UnityEditor.EditorWindow.focusedWindow;if(!focused||focused.GetType().Name!="GameView"){CancelGesture();return;}
#endif
 if(Input.touchCount>0){for(int i=0;i<Input.touchCount;i++){var touch=Input.GetTouch(i);if(touch.phase==TouchPhase.Began&&!gesture.Active){Pointer=touch.position;gesture.Begin(touch.fingerId,OverUI(Pointer));}if(!gesture.Active||touch.fingerId!=gesture.PointerId)continue;Pointer=touch.position;if(touch.phase==TouchPhase.Canceled){CancelGesture();return;}if(touch.phase==TouchPhase.Ended){ShootPressed=gesture.End(touch.fingerId,OverUI(Pointer));return;}}return;}
 if(Application.isMobilePlatform){CancelGesture();return;}
 Pointer=Input.mousePosition;if(Input.GetMouseButtonDown(0)){bool blocked=OverUI(Pointer);gesture.Begin(-1,blocked);if(!releaseToShoot)ShootPressed=!blocked;}if(Input.GetMouseButtonUp(0))ShootPressed=releaseToShoot&&gesture.End(-1,OverUI(Pointer));}
 void OnDisable(){CancelGesture();}
 void OnApplicationFocus(bool focused){if(!focused)CancelGesture();}
}
}


