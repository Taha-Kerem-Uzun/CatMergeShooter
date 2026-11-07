using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public struct ShotHit {public Vector2 point;public Vector2Int? cell;public bool wall;public float distance;}
public static class ShotGeometry {
 public static ShotHit Cast(BoardManager board,Vector2 origin,Vector2 direction,float maxDistance){
 return Cast(board.grid,board.Nodes.Keys,origin,direction,maxDistance);
 }
 public static ShotHit Cast(GridManager g,IEnumerable<Vector2Int> cells,Vector2 origin,Vector2 direction,float maxDistance){
 float radius=g.spacing*.46f;float left=g.Left+radius,right=g.Right-radius;
 var hit=new ShotHit{distance=maxDistance,point=origin+direction*maxDistance};
 float wall=direction.x>0?(right-origin.x)/direction.x:direction.x<0?(left-origin.x)/direction.x:float.PositiveInfinity;
 if(wall>=0 && wall<hit.distance){hit.distance=wall;hit.wall=true;}
 float ceiling=direction.y>0?(g.top-origin.y)/direction.y:float.PositiveInfinity;
 if(ceiling>=0&&ceiling<hit.distance){hit.distance=ceiling;hit.wall=false;}
 foreach(var cell in cells){Vector2 delta=g.Position(cell)-origin;float along=Vector2.Dot(delta,direction);float perpendicular=delta.sqrMagnitude-along*along;float diameter=g.spacing*.92f;
 if(perpendicular>diameter*diameter)continue;float entry=along-Mathf.Sqrt(Mathf.Max(0,diameter*diameter-perpendicular));if(entry<0 && delta.sqrMagnitude<=diameter*diameter)entry=0;
 if(entry>=0&&entry<hit.distance){hit.distance=entry;hit.cell=cell;hit.wall=false;}}
 hit.point=origin+direction*hit.distance;return hit;
 }
}
public class AimController : MonoBehaviour {
 public bool showAimRay=true;public Vector2 Direction {get;private set;}=Vector2.up;LineRenderer line;
 public void Initialize(){line=gameObject.AddComponent<LineRenderer>();line.material=new Material(Shader.Find("Sprites/Default"));line.startColor=new Color(.65f,.9f,1,.7f);line.endColor=new Color(.65f,.9f,1,.2f);line.startWidth=.045f;line.endWidth=.025f;line.sortingOrder=-1;}
 public void Refresh(BoardManager board,Vector2 origin,Vector2 target,bool visible){
 var delta=target-origin;delta.y=Mathf.Max(.3f,delta.y);Direction=delta.normalized;if(Direction.y<.2f)Direction=new Vector2(Mathf.Sign(Direction.x)*.98f,.2f).normalized;
 if(!line)Initialize();line.enabled=visible&&showAimRay;if(!line.enabled)return;
 var hit=ShotGeometry.Cast(board,origin,Direction,30);var points=new List<Vector3>{origin,hit.point};if(hit.wall){var reflected=new Vector2(-Direction.x,Direction.y);points.Add(ShotGeometry.Cast(board,hit.point+reflected*.001f,reflected,30).point);}line.positionCount=points.Count;line.SetPositions(points.ToArray());
 }
}
}

