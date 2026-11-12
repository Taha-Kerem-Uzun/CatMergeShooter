using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public class CozyComboSides:MonoBehaviour {
 const int Capacity=160;sealed class Piece{public Image image;public Vector2 start,velocity,target;public int motion;public float age,life,size,spin,phase;public Color color;}
 readonly Piece[] pieces=new Piece[Capacity];readonly System.Random random=new System.Random(72491);Canvas canvas;RectTransform safe,design;GameManager game;Sprite sparkle,paw,heart;int cursor,lastFamily=-1;public int LastFamily{get;private set;}
 public int LastCount{get;private set;}public int LastCombo{get;private set;}public float LastSize{get;private set;}public float LastLifetime{get;private set;}public int CapacityCount=>Capacity;public int ActiveCount{get{int n=0;foreach(var p in pieces)if(p!=null&&p.image.enabled)n++;return n;}}
 static readonly Color[] Colors={new Color(1,.65f,.77f,.9f),new Color(.75f,.66f,.98f,.9f),new Color(1,.83f,.48f,.9f),new Color(.64f,.87f,.73f,.9f),new Color(1,.86f,.74f,.9f)};
 public void Initialize(GameManager owner){game=owner;heart=CreatePlainHeart();sparkle=CozyPlayArt.Live.Get("Sparkle");paw=CreatePlainPaw();canvas=CozyUI.Canvas(transform,"Cozy Side Combo Effects",130);safe=CozyUI.Rect(canvas.transform,"Effects Safe Area");CozyUI.Stretch(safe);design=CozyUI.Rect(safe,"Effects Design");design.anchorMin=design.anchorMax=Vector2.one*.5f;design.sizeDelta=new Vector2(720,1280);for(int i=0;i<Capacity;i++){var im=CozyUI.Image(design,"Pastel Side Spark "+i,i%4==0?paw:sparkle,new Rect(0,0,20,20));im.enabled=false;pieces[i]=new Piece{image=im};}Fit();}
 // A plain antialiased silhouette, with transparent pixels outside the heart.
 // White paw silhouette (pad + four toes) so pastel tints stay clean instead of muddying a brown icon.
 static Sprite CreatePlainPaw(){
  const int size=64,samples=4;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);texture.name="Plain transparent paw";texture.wrapMode=TextureWrapMode.Clamp;texture.filterMode=FilterMode.Bilinear;
  Vector3[] blobs={new Vector3(0,-.22f,.36f),new Vector3(-.42f,.2f,.15f),new Vector3(-.15f,.42f,.15f),new Vector3(.15f,.42f,.15f),new Vector3(.42f,.2f,.15f)};
  for(int y=0;y<size;y++)for(int x=0;x<size;x++){int inside=0;for(int sy=0;sy<samples;sy++)for(int sx=0;sx<samples;sx++){float px=((x+(sx+.5f)/samples)/size-.5f)*2,py=((y+(sy+.5f)/samples)/size-.5f)*2;bool hit=false;for(int b=0;b<blobs.Length&&!hit;b++){float dx=px-blobs[b].x,dy=(py-blobs[b].y)*(b==0?1.25f:.95f);hit=dx*dx+dy*dy<=blobs[b].z;}if(hit)inside++;}texture.SetPixel(x,y,new Color(1,1,1,inside/(float)(samples*samples)));}
  texture.Apply();var sprite=Sprite.Create(texture,new Rect(0,0,size,size),Vector2.one*.5f,64);sprite.name=texture.name;return sprite;
 }
 static Sprite CreatePlainHeart(){
  const int size=64,samples=4;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);texture.name="Plain transparent floating heart";texture.wrapMode=TextureWrapMode.Clamp;texture.filterMode=FilterMode.Bilinear;
  for(int y=0;y<size;y++)for(int x=0;x<size;x++){int inside=0;for(int sy=0;sy<samples;sy++)for(int sx=0;sx<samples;sx++){float px=((x+(sx+.5f)/samples)/size-.5f)*2.7f,py=((y+(sy+.5f)/samples)/size-.47f)*2.7f;float a=px*px+py*py-1; if(a*a*a-px*px*py*py*py<=0)inside++;}texture.SetPixel(x,y,new Color(1,1,1,inside/(float)(samples*samples)));}
  texture.Apply();var sprite=Sprite.Create(texture,new Rect(0,0,size,size),Vector2.one*.5f,64);sprite.name=texture.name;return sprite;
 }
 float Range(float min,float max)=>Mathf.Lerp(min,max,(float)random.NextDouble());
 public void Play(int combo){PlayAt(combo,Vector2.zero);}
 // Every merge sends a few golden motes in an arc to the score counter, so points visibly travel to where they are counted.
 public void Collect(Vector2 world,int count){if(!canvas||!Camera.main)return;Fit();Vector2 local;RectTransformUtility.ScreenPointToLocalPointInRectangle(design,Camera.main.WorldToScreenPoint(world),null,out local);Vector2 center=local+new Vector2(360,-640);center.x=Mathf.Clamp(center.x,40,680);center.y=Mathf.Clamp(center.y,-1180,-120);
  for(int i=0;i<count;i++){var p=pieces[cursor++%Mathf.Min(Capacity,CozyEffectBudget.OverlayLimit)];p.motion=0;p.image.sprite=sparkle;p.age=-.08f-i*.045f;p.life=Range(.7f,.9f);p.phase=Range(0,Mathf.PI*2);p.size=Range(22,34);p.spin=Range(-200,200);p.color=i%2==0?new Color(1,.86f,.42f,.95f):new Color(1,.95f,.75f,.95f);p.start=center+new Vector2(Range(-30,30),Range(-30,30));p.target=new Vector2(357,-58);p.velocity=Vector2.zero;p.image.enabled=true;CozyUI.Place(p.image.rectTransform,new Rect(p.start.x-p.size*.5f,-p.start.y-p.size*.5f,p.size,p.size));p.image.color=Color.clear;}
 }
 public void PlayAt(int combo,Vector2 world){
  if(!canvas||combo<1)return;
  Fit();int family=random.Next(5);if(family==lastFamily)family=(family+1+random.Next(4))%5;lastFamily=LastFamily=family;
  Vector2 local;RectTransformUtility.ScreenPointToLocalPointInRectangle(design,Camera.main.WorldToScreenPoint(world),null,out local);
  Vector2 center=local+new Vector2(360,-640);center.x=Mathf.Clamp(center.x,85,635);center.y=Mathf.Clamp(center.y,-1000,-260);
  int tier=Mathf.Clamp(combo,1,5);LastCombo=combo;LastCount=22+tier*10;LastSize=32+tier*6;LastLifetime=1.4f+tier*.15f;
  for(int i=0;i<LastCount;i++){
   var p=pieces[cursor++%Mathf.Min(Capacity,CozyEffectBudget.OverlayLimit)];float a=i*Mathf.PI*2/LastCount;
   p.motion=family;p.age=-i*.012f;p.life=LastLifetime*Range(.85f,1.1f);p.phase=a;p.size=LastSize*Range(.55f,1.15f);p.spin=Range(-110,110);p.color=Colors[(i+family)%Colors.Length];
   p.start=center;p.target=new Vector2(360,-55);p.velocity=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*Range(95,230);
   if(family==0){p.image.sprite=sparkle;p.velocity=new Vector2(Range(-80,80),Range(60,150));}
   else if(family==1){p.image.sprite=sparkle;p.start=center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*22;p.velocity=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(105+45*Mathf.Cos(a*5));p.size*=1.3f;}
   else if(family==2){p.image.sprite=heart;if(!p.image.sprite)p.image.sprite=paw;p.start=center+new Vector2(Range(-90,90),Range(-25,25));p.velocity=new Vector2(Range(-30,30),Range(90,210));}
   else if(family==3){p.image.sprite=sparkle;p.start=new Vector2(Range(65,655),-Range(240,360));p.velocity=new Vector2(Range(-40,40),-Range(80,170));p.life*=1.3f;p.size*=.75f;}
   else{p.image.sprite=paw;p.start=new Vector2(i%2==0?35:685,-Range(350,800));p.velocity=new Vector2(i%2==0?Range(120,240):-Range(120,240),Range(100,220));}
   p.image.enabled=true;CozyUI.Place(p.image.rectTransform,new Rect(p.start.x-p.size*.5f,-p.start.y-p.size*.5f,p.size,p.size));p.image.color=Color.clear;
  }
 }
 void Fit(){var a=Screen.safeArea;safe.anchorMin=new Vector2(a.xMin/Screen.width,a.yMin/Screen.height);safe.anchorMax=new Vector2(a.xMax/Screen.width,a.yMax/Screen.height);safe.offsetMin=safe.offsetMax=Vector2.zero;design.localScale=Vector3.one*Mathf.Min(safe.rect.width/720,safe.rect.height/1280);}
 void Update(){if(!canvas)return;Fit();canvas.enabled=game&&game.State!=GameState.Won&&game.State!=GameState.Lost&&game.State!=GameState.Paused;foreach(var p in pieces){if(!p.image.enabled)continue;p.age+=Time.deltaTime;if(p.age<0)continue;float t=p.age/p.life;if(t>=1){p.image.enabled=false;continue;}var r=p.image.rectTransform;Vector2 pos=p.start+p.velocity*p.age;
 if(p.motion==0){float flight=Mathf.Clamp01((t-.18f)/.82f);pos=Vector2.Lerp(p.start,p.target,flight*flight)+new Vector2(Mathf.Sin(t*Mathf.PI)*Mathf.Cos(p.phase)*95,Mathf.Sin(t*Mathf.PI)*80);}
 else if(p.motion==1){float petal=1-Mathf.Pow(1-t,3);pos=p.start+p.velocity*petal+new Vector2(0,-70*t*t);}
 else if(p.motion==2)pos+=new Vector2(Mathf.Sin(p.age*3+p.phase)*28,0);
 else if(p.motion==3)pos+=new Vector2(Mathf.Sin(p.age*4+p.phase)*30,0);
 else pos+=new Vector2(0,-85*p.age*p.age);
 r.anchoredPosition=pos;r.localRotation=Quaternion.Euler(0,0,p.spin*p.age);r.localScale=Vector3.one*(.85f+.25f*Mathf.Sin(t*Mathf.PI));var color=p.color;color.a*=Mathf.Min(1,t*10)*Mathf.Pow(1-t,.8f);p.image.color=color;}}
 void OnDestroy(){if(heart){Destroy(heart.texture);Destroy(heart);}if(paw){Destroy(paw.texture);Destroy(paw);}if(canvas)Destroy(canvas.gameObject);}
}
}

