using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// Procedurally generated soft shapes, so ambience needs no extra imported art.
public static class CozyGeneratedArt {
 static Sprite softCircle,dot,petal,vignette,backdrop;
 // Soft rounded panel, opaque at the top and fading toward the launcher; 1x1 world unit.
 public static Sprite Backdrop=>backdrop?backdrop:(backdrop=Wrap(Make(64,128,(u,v)=>{float edge=Mathf.Clamp01((1-Mathf.Abs(u))*9f);float fade=Mathf.SmoothStep(0,1,(v+1)*.5f*1.25f);return edge*Mathf.Lerp(.35f,1f,fade);}),64));
 static Texture2D Make(int w,int h,System.Func<float,float,float> alpha){var t=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,hideFlags=HideFlags.DontSave};var px=new Color32[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++){float u=(x+.5f)/w*2-1,v=(y+.5f)/h*2-1;px[y*w+x]=new Color32(255,255,255,(byte)(Mathf.Clamp01(alpha(u,v))*255));}t.SetPixels32(px);t.Apply();return t;}
 static Sprite Wrap(Texture2D t,float ppu){var s=Sprite.Create(t,new Rect(0,0,t.width,t.height),new Vector2(.5f,.5f),ppu);s.hideFlags=HideFlags.DontSave;return s;}
 // Radial falloff, 1 world unit wide.
 public static Sprite SoftCircle=>softCircle?softCircle:(softCircle=Wrap(Make(64,64,(u,v)=>{float d=Mathf.Sqrt(u*u+v*v);return Mathf.SmoothStep(1,0,d);}),64));
 // Crisp round dot with an anti-aliased rim, 1 world unit wide.
 public static Sprite Dot=>dot?dot:(dot=Wrap(Make(48,48,(u,v)=>{float d=Mathf.Sqrt(u*u+v*v);return Mathf.Clamp01((1-d)*12);}),48));
 // Almond petal shape, 1 x .62 world units.
 public static Sprite Petal=>petal?petal:(petal=Wrap(Make(64,40,(u,v)=>{float a=1-(u*u+v*v*(1.1f+.6f*u));return Mathf.Clamp01(a*5)*Mathf.Lerp(.75f,1,(v+1)*.5f);}),64));
 // Transparent centre, soft edges; used as a full-screen overlay.
 public static Sprite Vignette=>vignette?vignette:(vignette=Wrap(Make(128,128,(u,v)=>{float d=Mathf.Sqrt(u*u*.9f+v*v*.75f);return Mathf.SmoothStep(0,1,(d-.62f)/.75f);}),128));
}
// Soft contact shadows under every cat on the board: the single biggest cue that cats have weight and depth.
public class CozyCatShadows:MonoBehaviour {
 public PhysicsGameController game;readonly List<SpriteRenderer> pool=new List<SpriteRenderer>();
 void LateUpdate(){if(!game||!game.World)return;int used=0;float d=game.World.config.catDiameter;foreach(var c in game.World.Cats){if(!c||!c.gameObject.activeInHierarchy)continue;var r=Get(used++);Vector2 p=c.transform.position;r.transform.position=new Vector3(p.x+d*.06f,p.y-d*.3f,0);r.transform.localScale=new Vector3(d*1.25f,d*.95f,1);r.color=new Color(.5f,.22f,.3f,c.airborne?.18f:.42f);r.enabled=true;}for(int i=used;i<pool.Count;i++)pool[i].enabled=false;}
 SpriteRenderer Get(int i){if(i<pool.Count)return pool[i];var go=new GameObject("Cat soft shadow");go.transform.SetParent(transform);var r=go.AddComponent<SpriteRenderer>();r.sprite=CozyGeneratedArt.SoftCircle;r.sortingLayerName="Gameplay";r.sortingOrder=0;pool.Add(r);return r;}
}
// Slow drifting petals behind the cats in the play area.
public class CozyWorldPetals:MonoBehaviour {
 public float left=-4.6f,right=4.6f,top=7.4f,bottom=-7.6f;public int count=18;
 struct Petal {public Transform t;public SpriteRenderer r;public float speed,sway,phase,spin,size;}
 readonly List<Petal> petals=new List<Petal>();
 static readonly Color[] Tints={new Color(1,.58f,.72f),new Color(1,.74f,.84f),new Color(.98f,.7f,.55f),new Color(.8f,.68f,.98f)};
 void Start(){for(int i=0;i<count;i++){var go=new GameObject("Drifting petal");go.transform.SetParent(transform);var r=go.AddComponent<SpriteRenderer>();r.sprite=CozyGeneratedArt.Petal;r.sortingLayerName="Gameplay";r.sortingOrder=-11;var p=new Petal{t=go.transform,r=r,speed=Random.Range(.25f,.55f),sway=Random.Range(.25f,.7f),phase=Random.value*10,spin=Random.Range(-60f,60f),size=Random.Range(.32f,.55f)};var c=Tints[i%Tints.Length];c.a=Random.Range(.7f,.92f);r.color=c;go.transform.position=new Vector3(Random.Range(left,right),Random.Range(bottom,top),0);go.transform.localScale=Vector3.one*p.size;petals.Add(p);}}
 void Update(){float dt=Time.deltaTime,t=Time.time;foreach(var p in petals){var pos=p.t.position;pos.y-=p.speed*dt;pos.x+=Mathf.Sin(t*.8f+p.phase)*p.sway*dt;if(pos.y<bottom){pos.y=top;pos.x=Random.Range(left,right);}p.t.position=pos;p.t.rotation=Quaternion.Euler(0,0,p.spin*t+p.phase*30);float flip=Mathf.Abs(Mathf.Sin(t*1.3f+p.phase));p.t.localScale=new Vector3(p.size*(.45f+.55f*flip),p.size,1);}}
}
// Same petals for Canvas screens (menus), drawn over the UI without blocking touches.
public class CozyUIPetals:MonoBehaviour {
 public int count=14;struct Petal {public RectTransform r;public float speed,sway,phase,spin,size;}readonly List<Petal> petals=new List<Petal>();
 void Start(){var root=(RectTransform)transform;for(int i=0;i<count;i++){var go=new GameObject("Menu petal",typeof(RectTransform),typeof(Image));go.transform.SetParent(root,false);var img=go.GetComponent<Image>();img.sprite=CozyGeneratedArt.Petal;img.raycastTarget=false;var c=i%3==0?new Color(1,.6f,.74f):i%3==1?new Color(1,.76f,.85f):new Color(.82f,.7f,.98f);c.a=Random.Range(.55f,.8f);img.color=c;var r=(RectTransform)go.transform;r.anchorMin=r.anchorMax=new Vector2(0,1);r.sizeDelta=new Vector2(46,29);var p=new Petal{r=r,speed=Random.Range(28f,60f),sway=Random.Range(18f,45f),phase=Random.value*10,spin=Random.Range(-70f,70f),size=Random.Range(.7f,1.3f)};r.anchoredPosition=new Vector2(Random.Range(0,720f),-Random.Range(0,1280f));petals.Add(p);}}
 void Update(){float dt=Time.unscaledDeltaTime,t=Time.unscaledTime;foreach(var p in petals){var pos=p.r.anchoredPosition;pos.y-=p.speed*dt;pos.x+=Mathf.Sin(t*.8f+p.phase)*p.sway*dt;if(pos.y<-1300){pos.y=20;pos.x=Random.Range(0,720f);}p.r.anchoredPosition=pos;p.r.localRotation=Quaternion.Euler(0,0,p.spin*t+p.phase*30);float flip=Mathf.Abs(Mathf.Sin(t*1.3f+p.phase));p.r.localScale=new Vector3(p.size*(.45f+.55f*flip),p.size,1);}}
}
// Gentle breathing scale for call-to-action buttons and a soft bob for mascots.
public class CozyIdlePulse:MonoBehaviour {
 public float scale=.035f,speed=2.6f,bob;Vector3 baseScale;Vector2 basePos;RectTransform rect;float phase;
 void Start(){baseScale=transform.localScale;rect=transform as RectTransform;if(rect)basePos=rect.anchoredPosition;phase=Random.value*3;}
 void Update(){float s=Mathf.Sin(Time.unscaledTime*speed+phase);transform.localScale=baseScale*(1+scale*s);if(rect&&bob!=0)rect.anchoredPosition=basePos+Vector2.up*bob*s;}
}
// Warm, soft edge darkening that frames the board like a cosy photo.
public static class CozyVignette {
 public static Canvas Create(Transform parent,int order){var canvas=CozyUI.Canvas(parent,"Warm Vignette",order);var img=CozyUI.Image(canvas.transform,"Vignette",CozyGeneratedArt.Vignette,new Rect(0,0,720,1280));var r=img.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;img.color=new Color(.42f,.2f,.2f,.5f);img.raycastTarget=false;img.preserveAspect=false;return canvas;}
}
}
namespace CatMerge {
// A warm rose panel behind the cat cluster: cream cats used to blend into the cream room art.
public static class CozyBoardBackdrop {
 public static SpriteRenderer Create(Transform parent,PhysicsBalanceConfig config){var go=new GameObject("Board contrast backdrop");go.transform.SetParent(parent);var r=go.AddComponent<SpriteRenderer>();r.sprite=CozyGeneratedArt.Backdrop;r.sortingLayerName="Gameplay";r.sortingOrder=-15;float bottom=config.dangerLine-.2f,top=config.top+.35f;go.transform.position=new Vector3((config.left+config.right)*.5f,(top+bottom)*.5f,0);go.transform.localScale=new Vector3(config.right-config.left+.25f,(top-bottom)*.5f,1);r.color=new Color(.93f,.62f,.66f,.26f);return r;}
}
}
