using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
[RequireComponent(typeof(CanvasRenderer))]
public class CozyRoadGraphic:MaskableGraphic {
 public int levelCount;public float step=140,padding=100,offset,viewHeight;
 public void SetWindow(float y,float height){offset=y;viewHeight=height;SetVerticesDirty();}
 protected override void OnPopulateMesh(VertexHelper vh){vh.Clear();if(levelCount<2)return;float total=levelCount*step+padding*2;float low=Mathf.Max(0,(total-padding-offset-viewHeight)/step-1),high=Mathf.Min(levelCount-1,(total-padding-offset)/step+1);Strip(vh,low,high,total,33,new Color(.94f,.69f,.58f));Strip(vh,low,high,total,26,new Color(1,.95f,.85f));}
 void Strip(VertexHelper vh,float from,float to,float total,float half,Color tint){int samples=Mathf.Max(2,Mathf.CeilToInt((to-from)*12));Rect r=rectTransform.rect;for(int i=0;i<=samples;i++){float t=Mathf.Lerp(from,to,i/(float)samples),angle=t*1.7f;var center=new Vector2(r.center.x+Mathf.Sin(angle)*130,r.yMax-(total-padding-t*step));var tangent=new Vector2(Mathf.Cos(angle)*221,step).normalized;var normal=new Vector2(-tangent.y,tangent.x)*half;int n=vh.currentVertCount;vh.AddVert(center-normal,tint,Vector2.zero);vh.AddVert(center+normal,tint,Vector2.one);if(i>0){vh.AddTriangle(n-2,n,n-1);vh.AddTriangle(n-1,n,n+1);}}}
}
}
