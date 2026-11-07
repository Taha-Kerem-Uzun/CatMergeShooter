using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace CatMerge {
public class CozySceneTransition:MonoBehaviour {
 static CozySceneTransition current;public static bool Busy=>current;
 public static void Load(string scene){if(current)return;var go=new GameObject("Cozy Scene Transition");DontDestroyOnLoad(go);current=go.AddComponent<CozySceneTransition>();current.StartCoroutine(current.Change(scene));}
 IEnumerator Change(string scene){var canvas=CozyUI.Canvas(transform,"Cozy loading cover",2000);var art=Resources.Load<CozyMenuArt>("CozyMenuArt");var image=CozyUI.Image(canvas.transform,"Cozy Background",art?art.background:null,new Rect());CozyUI.Cover(image);if(!art)image.color=new Color(1,.88f,.93f);image.raycastTarget=true;var design=CozyUI.Rect(canvas.transform,"Loading Content");design.anchorMin=design.anchorMax=new Vector2(.5f,.5f);design.sizeDelta=new Vector2(720,1280);design.localScale=Vector3.one*Mathf.Min(Screen.width/720f,Screen.height/1280f);if(art)CozyUI.Image(design,"Mascots",art.mascots,new Rect(160,400,400,260));CozyUI.Text(design,"Ready Caption","GET COZY...",new Rect(100,700,520,80),35,true);var group=canvas.gameObject.AddComponent<CanvasGroup>();yield return null;var operation=SceneManager.LoadSceneAsync(scene);while(!operation.isDone)yield return null;yield return null;if(scene=="Game"){float deadline=Time.unscaledTime+3;while(Time.unscaledTime<deadline){var game=Object.FindAnyObjectByType<GameManager>();if(game&&game.physicsGame&&game.physicsGame.Initialized)break;yield return null;}}yield return null;for(float t=0;t<.18f;t+=Time.unscaledDeltaTime){group.alpha=1-t/.18f;yield return null;}current=null;Destroy(gameObject);}
 void OnDestroy(){if(current==this)current=null;}
}
}
