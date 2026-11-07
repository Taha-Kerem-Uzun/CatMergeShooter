using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Sprites;
namespace CatMerge {
[RequireComponent(typeof(Image))]
public class SpriteExteriorClip:BaseMeshEffect {
 static CozyMenuArt art;
 static SpriteExteriorMesh Find(Sprite sprite){if(!sprite)return null;if(!art)art=Resources.Load<CozyMenuArt>("CozyMenuArt");if(!art||art.exteriorMeshes==null)return null;foreach(var mesh in art.exteriorMeshes)if(mesh&&mesh.sprite==sprite)return mesh;return null;}
 public int VertexCount=>Find(GetComponent<Image>().sprite)?.normalizedVertices.Length??0;
 public static void Attach(Image image){if(Find(image.sprite)&&!image.GetComponent<SpriteExteriorClip>())image.gameObject.AddComponent<SpriteExteriorClip>();}
 public override void ModifyMesh(VertexHelper helper){if(!IsActive())return;var image=graphic as Image;if(!image||image.type!=Image.Type.Simple)return;var mesh=Find(image.sprite);if(!mesh||mesh.normalizedVertices.Length==0)return;var rect=image.GetPixelAdjustedRect();if(image.preserveAspect){float aspect=image.sprite.rect.width/image.sprite.rect.height;var pivot=image.rectTransform.pivot;if(rect.width/rect.height>aspect){float old=rect.width;rect.width=rect.height*aspect;rect.x+=(old-rect.width)*pivot.x;}else{float old=rect.height;rect.height=rect.width/aspect;rect.y+=(old-rect.height)*pivot.y;}}Vector4 uv=DataUtility.GetOuterUV(image.sprite);helper.Clear();foreach(var p in mesh.normalizedVertices)helper.AddVert(new Vector3(rect.x+p.x*rect.width,rect.y+p.y*rect.height),image.color,new Vector2(Mathf.Lerp(uv.x,uv.z,p.x),Mathf.Lerp(uv.y,uv.w,p.y)));for(int i=0;i<mesh.triangles.Length;i+=3)helper.AddTriangle(mesh.triangles[i],mesh.triangles[i+1],mesh.triangles[i+2]);}
}
}
