using UnityEngine;
namespace CatMerge {
public class CozyPlayStage:MonoBehaviour {
 public GameManager game;public SpriteRenderer LaunchNest{get;private set;}public SpriteRenderer NextNest{get;private set;}Material railMaterial;
 readonly SpriteRenderer[] glints=new SpriteRenderer[8];readonly System.Collections.Generic.List<LineRenderer> stitches=new System.Collections.Generic.List<LineRenderer>();float dangerHeat;SpriteRenderer dangerGlow;Texture2D glowTexture;
 void Start(){var art=CozyPlayArt.Live;if(!art||!game||!game.physicsGame)return;var world=game.physicsGame.World;foreach(var line in world.GetComponentsInChildren<LineRenderer>())if(line.name=="Left Wall"||line.name=="Right Wall"||line.name=="Top Boundary")line.enabled=false;
  LaunchNest=Nest("Pink Launcher Nest",art.Get("LaunchNest"),game.launcher.origin+Vector2.down*.35f,1.97f);NextNest=Nest("Lavender Next Nest",art.Get("NextNest"),game.launcher.origin+Vector2.left*2+Vector2.down*.35f,1.36f);
  railMaterial=new Material(Shader.Find("Sprites/Default"));Rail(world.config.left,world.config);Rail(world.config.right,world.config);
  for(int i=0;i<26;i++){float x=Mathf.Lerp(world.config.left+.12f,world.config.right-.12f,i/25f);var go=new GameObject("Soft safety stitch");go.transform.SetParent(transform);var r=go.AddComponent<LineRenderer>();r.sharedMaterial=railMaterial;r.sortingLayerName="Gameplay";r.sortingOrder=-12;r.startWidth=r.endWidth=.025f;r.startColor=r.endColor=new Color(.8f,.46f,.47f,.45f);r.positionCount=2;r.SetPosition(0,new Vector3(x-.07f,world.config.dangerLine));r.SetPosition(1,new Vector3(x+.07f,world.config.dangerLine));stitches.Add(r);}
  DangerGlow(world.config);
  Nest("Quiet corner sparkle",art.Get("Sparkle"),new Vector2(world.config.left+.18f,world.config.top-.1f),.25f);Nest("Quiet corner sparkle",art.Get("Sparkle"),new Vector2(world.config.right-.18f,world.config.top-.1f),.25f);
  var sparkle=art.Get("Sparkle");
  if(sparkle)for(int i=0;i<glints.Length;i++){
   float x=i%2==0?world.config.left-.16f:world.config.right+.16f;
   glints[i]=Nest("Pastel light",sparkle,new Vector2(x,5.5f-i/2*2.5f),i%3==0?.34f:.23f);
  }
 }
 // The launcher nest dips and springs back on every shot.
 float recoilAt=-1;Vector3 nestScale;public void Recoil(){if(!LaunchNest)return;if(recoilAt<0)nestScale=LaunchNest.transform.localScale;recoilAt=Time.time;}
 void Update(){
  UpdateDangerLine();if(recoilAt>=0&&LaunchNest){float p=(Time.time-recoilAt)/.42f;if(p>=1){LaunchNest.transform.localScale=nestScale;recoilAt=-1;}else{float k=Mathf.Exp(-5f*p)*Mathf.Sin(p*Mathf.PI*3.2f);LaunchNest.transform.localScale=Vector3.Scale(nestScale,new Vector3(1+.14f*k,1-.18f*k,1));}}
  for(int i=0;i<glints.Length;i++)if(glints[i]){
   float pulse=.5f+.5f*Mathf.Sin(Time.time*1.8f+i*2.2f);
   glints[i].color=new Color(1,.95f,.81f,.18f+pulse*.70f);
  }
 }
 // The safety stitches warm up and pulse as settled cats approach the line, so danger is readable before it fails.
 void UpdateDangerLine(){if(stitches.Count==0||!game||!game.physicsGame||!game.physicsGame.World)return;var world=game.physicsGame.World;float radius=world.config.catDiameter*.5f,lowest=float.MaxValue;foreach(var c in world.Cats)if(c&&!c.airborne&&c.Body)lowest=Mathf.Min(lowest,c.Body.position.y-radius);float target=lowest==float.MaxValue?0:1-Mathf.Clamp01((lowest-world.config.dangerLine)/1.8f);dangerHeat=Mathf.MoveTowards(dangerHeat,target,Time.deltaTime*1.5f);float pulse=dangerHeat>.55f?.5f+.5f*Mathf.Sin(Time.time*7f):0;var color=Color.Lerp(new Color(.8f,.46f,.47f,.55f),new Color(.93f,.24f,.3f,.75f+.25f*pulse),dangerHeat);float width=Mathf.Lerp(.035f,.07f,dangerHeat)+.015f*pulse;foreach(var s in stitches){s.startColor=s.endColor=color;s.startWidth=s.endWidth=width;}if(dangerGlow)dangerGlow.color=new Color(.95f,.3f,.36f,Mathf.Clamp01((dangerHeat-.3f)/.6f)*(.5f+.18f*pulse));}
 // Soft rose gradient rising from the safety line; the HUD row covers the line itself, so the warning must also read above it.
 void DangerGlow(PhysicsBalanceConfig config){glowTexture=new Texture2D(1,32,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};for(int y=0;y<32;y++){float a=1-y/31f;glowTexture.SetPixel(0,y,new Color(1,1,1,Mathf.SmoothStep(0,1,a)));}glowTexture.Apply();var go=new GameObject("Danger glow");go.transform.SetParent(transform);var r=go.AddComponent<SpriteRenderer>();r.sprite=Sprite.Create(glowTexture,new Rect(0,0,1,32),new Vector2(.5f,0),32);r.sortingLayerName="Gameplay";r.sortingOrder=-13;r.color=Color.clear;go.transform.position=new Vector3((config.left+config.right)*.5f,config.dangerLine-.1f,0);go.transform.localScale=new Vector3((config.right-config.left)*32,2.3f,1);dangerGlow=r;}
 SpriteRenderer Nest(string name,Sprite sprite,Vector2 position,float width){var go=new GameObject(name);go.transform.SetParent(transform);go.transform.position=position;var r=go.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingLayerName="Gameplay";r.sortingOrder=-6;if(sprite)go.transform.localScale=Vector3.one*(width/sprite.bounds.size.x);return r;}
 void Rail(float x,PhysicsBalanceConfig config){var go=new GameObject("Warm arena edge");go.transform.SetParent(transform);var r=go.AddComponent<LineRenderer>();r.sharedMaterial=railMaterial;r.sortingLayerName="Gameplay";r.sortingOrder=-12;r.startWidth=r.endWidth=.055f;r.startColor=r.endColor=new Color(.75f,.43f,.32f,.42f);r.positionCount=2;r.SetPosition(0,new Vector3(x,-7.8f));r.SetPosition(1,new Vector3(x,config.top));}
 void OnDestroy(){if(railMaterial)Destroy(railMaterial);if(glowTexture)Destroy(glowTexture);}
}
}
