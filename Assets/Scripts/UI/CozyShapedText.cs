using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
namespace CatMerge {
[RequireComponent(typeof(Text))]public class CozyShapedText:MonoBehaviour {
 Text source;Label label;VisualElement clip;CozyAdvancedCanvas owner;string locale;readonly Vector3[] corners=new Vector3[4];Font font;
 public bool UsingAdvanced=>enabled&&clip!=null;public string ShapedSource=>label?.text;
 public void Configure(string code){locale=code;if(!source)source=GetComponent<Text>();if(label==null){owner=CozyAdvancedCanvas.For(source.canvas);label=new Label();clip=owner.Add(label);}enabled=true;UpdateLabel();}
 void UpdateLabel(){if(label==null||!source)return;if(font!=source.font){font=source.font;label.style.unityFontDefinition=FontDefinition.FromSDFFont(CozyAdvancedCanvas.Asset(font));}bool rtlText=false;foreach(char c in source.text)if(c>=0x590&&c<=0x8ff)rtlText=true;label.languageDirection=CozyLocalization.RTL(locale)&&rtlText?LanguageDirection.RTL:LanguageDirection.LTR;label.text=source.text;}
 Rect ScreenRect(RectTransform r){r.GetWorldCorners(corners);var a=RectTransformUtility.WorldToScreenPoint(null,corners[0]);var b=RectTransformUtility.WorldToScreenPoint(null,corners[2]);return new Rect(a.x,Screen.height-b.y,b.x-a.x,b.y-a.y);}
 void LateUpdate(){if(label==null||!source)return;bool visible=source.isActiveAndEnabled&&owner&&owner.Visible;if(!visible){clip.style.display=DisplayStyle.None;return;}UpdateLabel();var rect=ScreenRect(source.rectTransform);var cut=rect;for(Transform t=source.transform.parent;t;t=t.parent){var mask=t.GetComponent<RectMask2D>();if(mask&&mask.isActiveAndEnabled){var m=ScreenRect(mask.rectTransform);float x=Mathf.Max(cut.xMin,m.xMin),y=Mathf.Max(cut.yMin,m.yMin);cut=Rect.MinMaxRect(x,y,Mathf.Max(x,Mathf.Min(cut.xMax,m.xMax)),Mathf.Max(y,Mathf.Min(cut.yMax,m.yMax)));}}
 clip.style.display=cut.width>0&&cut.height>0?DisplayStyle.Flex:DisplayStyle.None;clip.style.left=cut.x;clip.style.top=cut.y;clip.style.width=cut.width;clip.style.height=cut.height;label.style.left=rect.x-cut.x;label.style.top=rect.y-cut.y;label.style.width=rect.width;label.style.height=rect.height;
 float scale=Mathf.Abs(source.rectTransform.lossyScale.y);float size=source.fontSize*scale;label.style.fontSize=size;for(int step=0;step<8;step++){var measure=label.MeasureTextSize(source.text,rect.width,VisualElement.MeasureMode.AtMost,0,VisualElement.MeasureMode.Undefined);if(measure.y<=rect.height+1)break;size=Mathf.Max(source.resizeTextMinSize*scale,size*.9f);label.style.fontSize=size;}
 float alpha=source.color.a*owner.Visibility(source,rect);for(Transform t=source.transform;t;t=t.parent){var group=t.GetComponent<CanvasGroup>();if(group){alpha*=group.alpha;if(group.ignoreParentGroups)break;}}var color=source.color;color.a=alpha;label.style.color=color;source.canvasRenderer.SetAlpha(0);
 }
 void OnDisable(){if(clip!=null)clip.style.display=DisplayStyle.None;if(source)source.canvasRenderer.SetAlpha(1);}
 void OnDestroy(){clip?.RemoveFromHierarchy();}
}
}
