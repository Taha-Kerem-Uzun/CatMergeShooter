using UnityEngine;
namespace CatMerge {
public class CozyBackground:MonoBehaviour {
 public CozyVisualTheme theme;Camera view;SpriteRenderer background;Material daylight;
 void Start(){view=GetComponent<Camera>();if(!theme)theme=Resources.Load<CozyVisualTheme>("CozyVisualTheme");if(theme)view.backgroundColor=theme.backgroundColor;var equipped=CozyCosmetics.Equipped(CozyCosmeticKind.Background);var sprite=equipped?equipped:(theme?theme.gameBackground:null);if(sprite){var go=new GameObject("Cozy Background Art");go.transform.SetParent(transform,false);go.transform.localPosition=new Vector3(0,0,9.9f);background=go.AddComponent<SpriteRenderer>();background.sprite=sprite;var shader=Resources.Load<Shader>("CozyDaylight");if(shader&&shader.isSupported){daylight=new Material(shader);background.sharedMaterial=daylight;}background.color=new Color(1,1,1,equipped?1:theme.backgroundOpacity);background.sortingLayerName="Background";background.sortingOrder=-100;}}
 void OnDestroy(){if(daylight)Destroy(daylight);}
 void LateUpdate(){if(!background)return;float height=view.orthographicSize*2,width=height*view.aspect;float scale=Mathf.Max(width/background.sprite.bounds.size.x,height/background.sprite.bounds.size.y);background.transform.localScale=Vector3.one*scale;}
}
}


