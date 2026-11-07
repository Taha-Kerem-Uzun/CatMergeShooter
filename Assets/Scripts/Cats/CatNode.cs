using UnityEngine;
namespace CatMerge {
public class CatNode:MonoBehaviour {
 public CatData Data {get;private set;}public Vector2Int Cell {get;set;}SpriteRenderer body,visual;TextMesh number;
 public SpriteRenderer VisualRenderer=>visual&&visual.enabled?visual:body;
 public void Configure(CatData data,Sprite fallback,float diameter){Data=data;body=GetComponent<SpriteRenderer>();if(!body)body=gameObject.AddComponent<SpriteRenderer>();transform.localScale=Vector3.one*diameter;
 var child=transform.Find("Cat Visual");if(child)visual=child.GetComponent<SpriteRenderer>();if(!visual){var go=new GameObject("Cat Visual");go.transform.SetParent(transform,false);visual=go.AddComponent<SpriteRenderer>();}visual.sortingLayerName="Gameplay";visual.sortingOrder=1;body.sortingLayerName="Gameplay";body.sortingOrder=1;
 if(data.Idle){body.enabled=false;visual.enabled=true;visual.sprite=data.Idle;visual.color=Color.white;var bounds=data.Idle.bounds;float scale=.5f/(Mathf.Max(.01f,data.colliderToVisualBodyRatio)*Mathf.Max(.01f,data.bodyRadiusNormalized)*bounds.size.x);visual.transform.localScale=Vector3.one*scale;var center=new Vector3((data.bodyCenterNormalized.x-.5f)*bounds.size.x,(data.bodyCenterNormalized.y-.5f)*bounds.size.y,0);visual.transform.localPosition=-center*scale;}else{visual.enabled=false;body.enabled=true;body.sprite=fallback;body.color=data.placeholderColor;}
 if(!number)number=GetComponentInChildren<TextMesh>(true);if(!number){var go=new GameObject("Level Label");go.transform.SetParent(transform,false);number=go.AddComponent<TextMesh>();number.anchor=TextAnchor.MiddleCenter;number.alignment=TextAlignment.Center;number.fontSize=60;}number.characterSize=.1f;number.text=data.level.ToString();number.color=new Color(.28f,.16f,.22f);var renderer=number.GetComponent<MeshRenderer>();renderer.sortingLayerName="Gameplay";renderer.sortingOrder=3;number.gameObject.SetActive(!data.Idle);if(data.Idle){var controller=GetComponent<CatVisualController>();if(!controller)controller=gameObject.AddComponent<CatVisualController>();controller.Configure(data,visual);}
 }
}
}
