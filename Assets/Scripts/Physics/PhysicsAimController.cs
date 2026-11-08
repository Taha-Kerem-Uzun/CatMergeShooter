using UnityEngine;
namespace CatMerge {
public class PhysicsAimController:MonoBehaviour {
 public float HelperUntil;public PhysicsCatWorld world;public LineRenderer line,bounceLine;public Vector2 Direction {get;private set;}=Vector2.up;Material material;LineRenderer arrow;public float BouncePreviewLength=>bounceLine&&bounceLine.enabled?Vector3.Distance(bounceLine.GetPosition(0),bounceLine.GetPosition(1)):0;
 public void Initialize(PhysicsCatWorld board){world=board;material=new Material(Shader.Find("Sprites/Default"));line=CreateLine("Direct aim",world.config.aimMainOpacity,.05f);bounceLine=CreateLine("Short bounce hint",world.config.aimBounceOpacity,.035f);arrow=CreateLine("Pastel Aim Arrow",.92f,.095f);arrow.positionCount=3;arrow.numCapVertices=4;arrow.numCornerVertices=4;arrow.sortingOrder=-1;}
 LineRenderer CreateLine(string name,float alpha,float width){var go=new GameObject(name);go.transform.SetParent(transform);var renderer=go.AddComponent<LineRenderer>();renderer.sharedMaterial=material;renderer.startWidth=renderer.endWidth=width;renderer.startColor=renderer.endColor=new Color(.68f,.28f,.45f,alpha);renderer.sortingLayerName="Gameplay";renderer.sortingOrder=-2;renderer.positionCount=2;renderer.enabled=false;return renderer;}
 public void Refresh(Vector2 origin,Vector2 target,bool visible){if(!line)return;var direction=target-origin;direction.y=Mathf.Max(.3f,direction.y);Direction=direction.normalized;if(Direction.y<.2f)Direction=new Vector2(Mathf.Sign(Direction.x)*.98f,.2f).normalized;line.enabled=visible;bounceLine.enabled=false;arrow.enabled=visible;if(!visible)return;float glow=.55f+.12f*Mathf.Sin(Time.time*2.4f);line.startColor=new Color(.76f,.38f,.58f,glow);line.endColor=new Color(1f,.7f,.81f,.48f);int mask=(1<<world.catLayer)|(1<<world.arenaLayer);float radius=world.config.catDiameter*.5f;bool assisted=Time.time<HelperUntil;float reach=assisted?30f:world.config.catDiameter*5.75f;var hit=Physics2D.CircleCast(origin,radius,Direction,reach,mask);Vector2 end=hit.collider?hit.centroid:origin+Direction*reach;line.SetPosition(0,origin);line.SetPosition(1,end);ArrowHead(end,Direction);if(assisted&&hit.collider&&!hit.collider.GetComponent<PhysicsCat>()){var reflected=Vector2.Reflect(Direction,hit.normal);float length=world.config.catDiameter*(Time.time<HelperUntil?4f:Mathf.Clamp(world.config.postBouncePreviewDiameters,.75f,1.5f));var next=Physics2D.CircleCast(end+reflected*.025f,radius,reflected,length,mask);if(next.collider&&next.collider!=hit.collider)length=Mathf.Min(length,next.distance+.025f);bounceLine.enabled=true;bounceLine.SetPosition(0,end);bounceLine.SetPosition(1,end+reflected*length);ArrowHead(end+reflected*length,reflected);}}
 void ArrowHead(Vector2 tip,Vector2 direction){
  var wing=new Vector2(-direction.y,direction.x)*.17f;
  var basePoint=tip-direction*.31f;
  arrow.SetPosition(0,basePoint+wing);
  arrow.SetPosition(1,tip);
  arrow.SetPosition(2,basePoint-wing);
 }
 void OnDestroy(){if(material)Destroy(material);}
}
}

