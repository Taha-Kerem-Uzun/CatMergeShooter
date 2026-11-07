using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public sealed class CozyCosmeticStage:MonoBehaviour {
 Canvas canvas;RectTransform safe,design;GameManager game;
 void Start(){game=GetComponent<GameManager>();var sprite=CozyCosmetics.Equipped(CozyCosmeticKind.Figurine);if(!sprite)return;
  canvas=CozyUI.Canvas(transform,"Collected Cozy Friend",135);safe=CozyUI.Rect(canvas.transform,"Friend Safe Area");CozyUI.Stretch(safe);design=CozyUI.Rect(safe,"Friend Design");design.anchorMin=design.anchorMax=Vector2.one*.5f;design.sizeDelta=new Vector2(720,1280);
  CozyUI.Image(design,"Equipped Figurine",sprite,new Rect(587,1010,124,145));
 }
 void LateUpdate(){if(!canvas)return;var a=Screen.safeArea;safe.anchorMin=new Vector2(a.xMin/Screen.width,a.yMin/Screen.height);safe.anchorMax=new Vector2(a.xMax/Screen.width,a.yMax/Screen.height);design.localScale=Vector3.one*Mathf.Min(safe.rect.width/720,safe.rect.height/1280);canvas.enabled=game&&game.State!=GameState.Won&&game.State!=GameState.Lost;}
 void OnDestroy(){if(canvas)Destroy(canvas.gameObject);}
 public static void DecorateShot(Transform parent){
  var sprite=CozyCosmetics.Equipped(CozyCosmeticKind.Bubble);if(!sprite||parent.Find("Equipped Shot Bubble"))return;
  var go=new GameObject("Equipped Shot Bubble");go.transform.SetParent(parent,false);var r=go.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingLayerName="Gameplay";r.sortingOrder=2;go.transform.localScale=Vector3.one*(1.65f/sprite.bounds.size.x);
 }
 public static void Land(Transform parent){var bubble=parent.Find("Equipped Shot Bubble");if(bubble)Destroy(bubble.gameObject);}
}
}
