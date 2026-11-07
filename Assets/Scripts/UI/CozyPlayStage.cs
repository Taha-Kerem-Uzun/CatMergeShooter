using UnityEngine;
namespace CatMerge {
public class CozyPlayStage:MonoBehaviour {
 public GameManager game;public SpriteRenderer LaunchNest{get;private set;}public SpriteRenderer NextNest{get;private set;}Material railMaterial;
 readonly SpriteRenderer[] glints=new SpriteRenderer[8];
 void Start(){var art=CozyPlayArt.Live;if(!art||!game||!game.physicsGame)return;var world=game.physicsGame.World;foreach(var line in world.GetComponentsInChildren<LineRenderer>())if(line.name=="Left Wall"||line.name=="Right Wall"||line.name=="Top Boundary")line.enabled=false;
  LaunchNest=Nest("Pink Launcher Nest",art.Get("LaunchNest"),game.launcher.origin+Vector2.down*.35f,1.97f);NextNest=Nest("Lavender Next Nest",art.Get("NextNest"),game.launcher.origin+Vector2.left*2+Vector2.down*.35f,1.36f);
  railMaterial=new Material(Shader.Find("Sprites/Default"));Rail(world.config.left,world.config);Rail(world.config.right,world.config);
  for(int i=0;i<26;i++){float x=Mathf.Lerp(world.config.left+.12f,world.config.right-.12f,i/25f);var go=new GameObject("Soft safety stitch");go.transform.SetParent(transform);var r=go.AddComponent<LineRenderer>();r.sharedMaterial=railMaterial;r.sortingLayerName="Gameplay";r.sortingOrder=-12;r.startWidth=r.endWidth=.025f;r.startColor=r.endColor=new Color(.8f,.46f,.47f,.45f);r.positionCount=2;r.SetPosition(0,new Vector3(x-.07f,world.config.dangerLine));r.SetPosition(1,new Vector3(x+.07f,world.config.dangerLine));}
  Nest("Quiet corner sparkle",art.Get("Sparkle"),new Vector2(world.config.left+.18f,world.config.top-.1f),.25f);Nest("Quiet corner sparkle",art.Get("Sparkle"),new Vector2(world.config.right-.18f,world.config.top-.1f),.25f);
  var sparkle=art.Get("Sparkle");
  if(sparkle)for(int i=0;i<glints.Length;i++){
   float x=i%2==0?world.config.left-.16f:world.config.right+.16f;
   glints[i]=Nest("Pastel light",sparkle,new Vector2(x,5.5f-i/2*2.5f),i%3==0?.34f:.23f);
  }
 }
 void Update(){
  for(int i=0;i<glints.Length;i++)if(glints[i]){
   float pulse=.5f+.5f*Mathf.Sin(Time.time*1.8f+i*2.2f);
   glints[i].color=new Color(1,.95f,.81f,.18f+pulse*.70f);
  }
 }
 SpriteRenderer Nest(string name,Sprite sprite,Vector2 position,float width){var go=new GameObject(name);go.transform.SetParent(transform);go.transform.position=position;var r=go.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingLayerName="Gameplay";r.sortingOrder=-6;if(sprite)go.transform.localScale=Vector3.one*(width/sprite.bounds.size.x);return r;}
 void Rail(float x,PhysicsBalanceConfig config){var go=new GameObject("Warm arena edge");go.transform.SetParent(transform);var r=go.AddComponent<LineRenderer>();r.sharedMaterial=railMaterial;r.sortingLayerName="Gameplay";r.sortingOrder=-12;r.startWidth=r.endWidth=.055f;r.startColor=r.endColor=new Color(.75f,.43f,.32f,.42f);r.positionCount=2;r.SetPosition(0,new Vector3(x,-7.8f));r.SetPosition(1,new Vector3(x,config.top));}
 void OnDestroy(){if(railMaterial)Destroy(railMaterial);}
}
}
