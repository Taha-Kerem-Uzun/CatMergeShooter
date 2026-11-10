using UnityEngine;
namespace CatMerge {
// Shared 720x1280 placement for overlays that previously ignored notches.
public sealed class CozySafeDesign:MonoBehaviour {
 RectTransform safe,design;Rect lastArea;Vector2 lastSize;
 public static RectTransform Create(Canvas canvas){var fit=canvas.gameObject.AddComponent<CozySafeDesign>();fit.safe=CozyUI.Rect(canvas.transform,"Safe Area");CozyUI.Stretch(fit.safe);fit.design=CozyUI.Rect(fit.safe,"Design 720x1280");fit.design.anchorMin=fit.design.anchorMax=Vector2.one*.5f;fit.design.sizeDelta=new Vector2(720,1280);fit.Apply(Screen.safeArea);return fit.design;}
 public static float Scale(Vector2 available)=>Mathf.Max(.01f,Mathf.Min(available.x/720f,available.y/1280f));
 void Apply(Rect area){if(Screen.width<1||Screen.height<1)return;safe.anchorMin=new Vector2(area.xMin/Screen.width,area.yMin/Screen.height);safe.anchorMax=new Vector2(area.xMax/Screen.width,area.yMax/Screen.height);safe.offsetMin=safe.offsetMax=Vector2.zero;design.localScale=Vector3.one*Scale(safe.rect.size);lastArea=area;lastSize=safe.rect.size;}
 void LateUpdate(){if(safe&&(Screen.safeArea!=lastArea||safe.rect.size!=lastSize))Apply(Screen.safeArea);}
}
}
