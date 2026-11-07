using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// Native curved path geometry; illustrated level tokens remain separate clickable sprites.
public class CozyRibbon:MaskableGraphic {
 protected override void OnPopulateMesh(VertexHelper vh){vh.Clear();Strip(vh,34,new Color(.98f,.76f,.65f));Strip(vh,27,new Color(1,.95f,.86f));}
 void Strip(VertexHelper vh,float width,Color tint){const int count=120;for(int i=0;i<count;i++){float t=i/(float)(count-1)*5;var p=new Vector2(360+Mathf.Sin(t*1.7f)*130,-838+t*111);var tangent=new Vector2(Mathf.Cos(t*1.7f)*221,111).normalized;var normal=new Vector2(-tangent.y,tangent.x)*width;int n=vh.currentVertCount;vh.AddVert(p-normal,tint,Vector2.zero);vh.AddVert(p+normal,tint,Vector2.one);if(i>0){vh.AddTriangle(n-2,n-1,n);vh.AddTriangle(n-1,n+1,n);}}}
}
}
