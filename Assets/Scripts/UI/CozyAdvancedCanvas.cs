using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.TextCore.Text;
namespace CatMerge {
// UI Toolkit's ATG shapes Indic/Arabic scripts; legacy Text remains the layout source.
// One non-interactive panel per Canvas preserves canvas ordering and input hit testing.
public class CozyAdvancedCanvas:MonoBehaviour {
 Canvas canvas;UIDocument document;PanelSettings settings;
 static readonly Dictionary<Font,FontAsset> assets=new Dictionary<Font,FontAsset>();
 public static CozyAdvancedCanvas For(Canvas canvas){var c=canvas.GetComponent<CozyAdvancedCanvas>();if(!c){c=canvas.gameObject.AddComponent<CozyAdvancedCanvas>();c.Initialize(canvas);}return c;}
 void Initialize(Canvas owner){canvas=owner;settings=ScriptableObject.CreateInstance<PanelSettings>();settings.scaleMode=PanelScaleMode.ConstantPixelSize;settings.sortingOrder=owner.sortingOrder+.1f;settings.textSettings=ScriptableObject.CreateInstance<PanelTextSettings>();var go=new GameObject("Shaped text layer");go.transform.SetParent(transform,false);document=go.AddComponent<UIDocument>();document.panelSettings=settings;document.rootVisualElement.pickingMode=PickingMode.Ignore;document.rootVisualElement.style.unityTextGenerator=TextGeneratorType.Advanced;}
 public VisualElement Add(Label label){var clip=new VisualElement{pickingMode=PickingMode.Ignore};clip.style.position=Position.Absolute;clip.style.overflow=Overflow.Hidden;label.pickingMode=PickingMode.Ignore;label.style.position=Position.Absolute;label.style.marginLeft=label.style.marginRight=label.style.marginTop=label.style.marginBottom=0;label.style.paddingLeft=label.style.paddingRight=label.style.paddingTop=label.style.paddingBottom=0;label.style.unityTextAlign=TextAnchor.MiddleCenter;label.style.whiteSpace=WhiteSpace.Normal;label.style.unityTextGenerator=TextGeneratorType.Advanced;clip.Add(label);document.rootVisualElement.Add(clip);return clip;}
 public static FontAsset Asset(Font font){if(!assets.TryGetValue(font,out var a)||!a){a=FontAsset.CreateFontAsset(font);a.name=font.name+" ATG";assets[font]=a;}return a;}
 int blockerFrame=-1;Transform blocker;Rect blockerRect;float dimAlpha;
 public float Visibility(Text source,Rect textRect){if(blockerFrame!=Time.frameCount){blockerFrame=Time.frameCount;blocker=null;foreach(var r in canvas.GetComponentsInChildren<RectTransform>()){if(r.name=="Language Picker"){blocker=r;break;}if(r.name=="Settings Panel"||r.name=="Pause and Retry Modal")blocker=r;}if(blocker){UnityEngine.UI.Image card=null;dimAlpha=.5f;foreach(var image in blocker.GetComponentsInChildren<UnityEngine.UI.Image>()){if(image.name=="Settings Card"||image.name=="Language Card"||image.name=="Cat Ear Modal"){card=image;break;}}if(card){var points=new Vector3[4];card.rectTransform.GetWorldCorners(points);blockerRect=new Rect(points[0].x,Screen.height-points[2].y,points[2].x-points[0].x,points[2].y-points[0].y);}}}if(!blocker||source.transform.IsChildOf(blocker))return 1;return blockerRect.Overlaps(textRect)?0:dimAlpha;}
 public bool Visible=>canvas&&canvas.enabled&&canvas.gameObject.activeInHierarchy;
 void OnDestroy(){if(settings){if(settings.textSettings)Destroy(settings.textSettings);Destroy(settings);}}
}
}


