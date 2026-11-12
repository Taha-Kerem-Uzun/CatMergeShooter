using UnityEngine;
namespace CatMerge {
// World-space "juice": short flashes, rings, ghosts, smoke puffs, yarn fibres and orbiting sparkles.
// Purely visual: pooled SpriteRenderers on the Effects layer, own RNG, never touches bodies or gameplay state.
public sealed class CozyJuice:MonoBehaviour {
 enum Kind{Glow,Flash,Ring,Ghost,Puff,Spark,Orbit,Fiber,Band,Dust}
 sealed class Fx{public SpriteRenderer r;public Kind kind;public Vector2 origin,velocity;public float age,life,size,endSize,spin,phase,radius;public Color color;public Transform follow;}
 const int Capacity=120;readonly Fx[] pool=new Fx[Capacity];int cursor;Sprite ring,sparkle;Texture2D ringTexture;readonly System.Random random=new System.Random(55117);
 // Soft pastel per cat level, used to tint the level-up ring so every species has its own colour.
 static readonly Color[] LevelTint={new Color(1,.93f,.86f),new Color(1,.74f,.6f),new Color(.8f,.7f,1),new Color(.62f,.9f,.75f),new Color(1,.7f,.82f),new Color(1,.85f,.45f),new Color(1,.68f,.8f),new Color(.7f,.78f,1)};
 public static Color Tint(int level)=>LevelTint[Mathf.Clamp(level-1,0,LevelTint.Length-1)];
 public int ActiveCount{get{int n=0;foreach(var f in pool)if(f!=null&&f.r.enabled)n++;return n;}}
 float R(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
 void Awake(){
  ringTexture=new Texture2D(96,96,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.DontSave};var px=new Color32[96*96];
  for(int y=0;y<96;y++)for(int x=0;x<96;x++){float u=(x+.5f)/48-1,v=(y+.5f)/48-1,d=Mathf.Sqrt(u*u+v*v);float band=Mathf.Clamp01(1-Mathf.Abs(d-.86f)/.12f);px[y*96+x]=new Color32(255,255,255,(byte)(Mathf.SmoothStep(0,1,band)*255));}
  ringTexture.SetPixels32(px);ringTexture.Apply();ring=Sprite.Create(ringTexture,new Rect(0,0,96,96),Vector2.one*.5f,96);ring.hideFlags=HideFlags.DontSave;
  sparkle=CozyPlayArt.Live?CozyPlayArt.Live.Get("Sparkle"):null;if(!sparkle)sparkle=CozyGeneratedArt.Dot;
  for(int i=0;i<Capacity;i++){var go=new GameObject("Juice "+i);go.transform.SetParent(transform,false);var r=go.AddComponent<SpriteRenderer>();r.sortingLayerName="Effects";r.sortingOrder=6;r.enabled=false;pool[i]=new Fx{r=r};}
 }
 Fx Take(Kind kind,Sprite sprite,Vector2 at,float life,float size,Color color,int order=6){
  Fx f=null;for(int i=0;i<Capacity;i++){var c=pool[(cursor+i)%Capacity];if(!c.r.enabled){f=c;cursor=(cursor+i+1)%Capacity;break;}}
  if(f==null){f=pool[cursor];cursor=(cursor+1)%Capacity;}
  f.kind=kind;f.r.sprite=sprite;f.r.sortingOrder=order;f.r.flipX=false;f.origin=at;f.velocity=Vector2.zero;f.age=0;f.life=life;f.size=f.endSize=size;f.spin=0;f.phase=0;f.radius=0;f.color=color;f.follow=null;
  f.r.transform.position=at;f.r.transform.localRotation=Quaternion.identity;f.r.transform.localScale=Vector3.one*size;f.r.color=Color.clear;f.r.enabled=true;return f;
 }
 // Anticipation: a warm glow swells where three cats are being pulled together.
 public void Gather(Vector2 center,float duration,int combo){var f=Take(Kind.Glow,CozyGeneratedArt.SoftCircle,center,Mathf.Max(.12f,duration)+.06f,.4f,new Color(1,.95f,.8f,.75f),5);f.endSize=1.7f+.15f*Mathf.Min(combo,5);}
 // The pop itself: a bright flash, a level-tinted ring, a second soft echo ring and sparkles orbiting the newborn cat.
 public void Pop(Vector2 center,int level,int combo,Transform newborn){
  var flash=Take(Kind.Flash,CozyGeneratedArt.SoftCircle,center,.24f,.6f,new Color(1,.98f,.92f,.95f),9);flash.endSize=2.4f+.3f*Mathf.Min(combo,5);
  var tint=Tint(level);var a=Take(Kind.Ring,ring,center,.46f,.5f,new Color(tint.r,tint.g,tint.b,.95f),8);a.endSize=2.6f+.45f*Mathf.Min(combo,5);
  var b=Take(Kind.Ring,ring,center,.62f,.3f,new Color(1,.97f,.88f,.6f),7);b.endSize=1.9f+.35f*Mathf.Min(combo,5);b.age=-.08f;
  int orbit=4+Mathf.Min(level,6);for(int i=0;i<orbit;i++){var o=Take(Kind.Orbit,sparkle,center,.95f,R(.08f,.13f),i%2==0?new Color(1,.92f,.62f,.95f):new Color(tint.r,tint.g,tint.b,.95f),11);o.follow=newborn;o.phase=i*Mathf.PI*2/orbit;o.radius=R(.62f,.78f);o.spin=R(-240,240);o.age=-i*.02f;}
 }
 // A cat leaving without merging (bomb, continue clear): a spinning ghost of its sprite, a smoke puff and a few stars.
 public void Poof(PhysicsCat cat){
  if(!cat)return;Vector2 at=cat.Body?cat.Body.position:(Vector2)cat.transform.position;var source=cat.Node?cat.Node.VisualRenderer:null;
  if(source&&source.sprite){var g=Take(Kind.Ghost,source.sprite,at,.42f,1,Color.white,9);g.r.transform.localScale=source.transform.lossyScale;g.size=source.transform.lossyScale.x;g.r.flipX=source.flipX;g.spin=R(0,1)<.5f?-320:320;}
  for(int i=0;i<9;i++){float ang=i*Mathf.PI*2/9+R(-.2f,.2f);var p=Take(Kind.Puff,CozyGeneratedArt.SoftCircle,at+new Vector2(Mathf.Cos(ang),Mathf.Sin(ang))*.15f,R(.45f,.65f),R(.35f,.55f),i%3==0?new Color(.98f,.7f,.8f,.85f):new Color(1,.93f,.9f,.9f),8);p.velocity=new Vector2(Mathf.Cos(ang),Mathf.Sin(ang))*R(1.4f,2.4f);p.endSize=p.size*2.4f;}
  for(int i=0;i<6;i++){float ang=R(0,Mathf.PI*2);var s=Take(Kind.Spark,sparkle,at,R(.5f,.75f),R(.09f,.15f),new Color(1,.9f,.6f,.95f),10);s.velocity=new Vector2(Mathf.Cos(ang),Mathf.Sin(ang))*R(2.2f,3.6f);s.spin=R(-400,400);}
 }
 // Yarn crate unravelled: wool fibres tumble out with gravity.
 public void Fibers(Vector2 at){
  Color[] wool={new Color(.96f,.58f,.66f),new Color(.79f,.66f,.96f),new Color(1,.83f,.55f),new Color(.98f,.94f,.88f)};
  for(int i=0;i<14;i++){float ang=R(0,Mathf.PI*2);var f=Take(Kind.Fiber,CozyGeneratedArt.Petal,at,R(.7f,1f),R(.22f,.36f),wool[i%wool.Length],9);f.velocity=new Vector2(Mathf.Cos(ang)*R(1.5f,3.2f),Mathf.Sin(ang)*R(1.5f,3.2f)+1.6f);f.spin=R(-500,500);f.r.transform.localRotation=Quaternion.Euler(0,0,R(0,360));}
  var r=Take(Kind.Ring,ring,at,.4f,.4f,new Color(.96f,.62f,.7f,.8f),8);r.endSize=2.2f;
 }
 // Pressure row warning: a rose band breathes along the top of the arena while the new row drops in.
 public void Band(float left,float right,float top,float duration){var f=Take(Kind.Band,CozyGeneratedArt.SoftCircle,new Vector2((left+right)*.5f,top-.55f),duration,1,new Color(.98f,.36f,.48f,.85f),4);f.r.transform.localScale=new Vector3(right-left+1.5f,2.2f,1);f.size=right-left+1.5f;}
 // Soft dust kicked up under a landing or along the launcher.
 public void Dust(Vector2 at,int count=5,float spread=1){for(int i=0;i<count;i++){float side=i%2==0?-1:1;var d=Take(Kind.Dust,CozyGeneratedArt.SoftCircle,at+new Vector2(side*R(.05f,.25f)*spread,R(-.05f,.05f)),R(.35f,.5f),R(.22f,.34f),new Color(1,.95f,.9f,.6f),4);d.velocity=new Vector2(side*R(.6f,1.4f)*spread,R(.2f,.7f));d.endSize=d.size*2f;}}
 void Update(){
  float dt=Time.deltaTime;
  foreach(var f in pool){
   if(!f.r.enabled)continue;f.age+=dt;if(f.age<0){f.r.color=Color.clear;continue;}float t=f.age/f.life;if(t>=1||(f.kind==Kind.Orbit&&!f.follow)){f.r.enabled=false;continue;}
   var tr=f.r.transform;var c=f.color;float ease=1-(1-t)*(1-t)*(1-t);
   switch(f.kind){
    case Kind.Glow:tr.localScale=Vector3.one*Mathf.Lerp(f.size,f.endSize,ease);c.a*=Mathf.Sin(t*Mathf.PI*.5f+.2f);break;
    case Kind.Flash:tr.localScale=Vector3.one*Mathf.Lerp(f.size,f.endSize,ease);c.a*=(1-t)*(1-t);break;
    case Kind.Ring:tr.localScale=Vector3.one*Mathf.Lerp(f.size,f.endSize,ease);c.a*=(1-t)*(1-t*.4f);break;
    case Kind.Ghost:{float pop=t<.25f?Mathf.Lerp(1,1.22f,t/.25f):Mathf.Lerp(1.22f,0,(t-.25f)/.75f);tr.localScale=new Vector3(f.size,f.size,1)*pop;tr.localRotation=Quaternion.Euler(0,0,f.spin*t*t);c.a*=1-Mathf.Clamp01((t-.4f)/.6f);break;}
    case Kind.Puff:f.velocity*=Mathf.Exp(-5f*dt);tr.position=(Vector2)tr.position+f.velocity*dt+Vector2.up*.25f*dt;tr.localScale=Vector3.one*Mathf.Lerp(f.size,f.endSize,ease);c.a*=(1-t)*(1-t);break;
    case Kind.Spark:f.velocity*=Mathf.Exp(-3.2f*dt);f.velocity+=Vector2.down*2.2f*dt;tr.position=(Vector2)tr.position+f.velocity*dt;tr.localRotation=Quaternion.Euler(0,0,f.spin*f.age);tr.localScale=Vector3.one*f.size*(t<.15f?t/.15f:1-(t-.15f)/.85f);c.a*=1-t*t;break;
    case Kind.Orbit:{Vector2 center=f.follow.position;float ang=f.phase+f.age*5.2f;float rad=f.radius*(1-.55f*ease);tr.position=center+new Vector2(Mathf.Cos(ang),Mathf.Sin(ang)*.85f)*rad;tr.localRotation=Quaternion.Euler(0,0,f.spin*f.age);tr.localScale=Vector3.one*f.size*(t<.2f?t/.2f:1-(t-.2f)*.8f);c.a*=1-t*t;break;}
    case Kind.Fiber:f.velocity+=Vector2.down*7f*dt;f.velocity*=Mathf.Exp(-1.2f*dt);tr.position=(Vector2)tr.position+f.velocity*dt;tr.localRotation=Quaternion.Euler(0,0,tr.localEulerAngles.z+f.spin*dt);c.a*=1-Mathf.Clamp01((t-.55f)/.45f);break;
    case Kind.Band:{float pulse=.55f+.45f*Mathf.Sin(f.age*14f);tr.localScale=new Vector3(f.size,1.9f+.4f*pulse,1);c.a*=pulse*Mathf.Min(1,t*6)*Mathf.Min(1,(1-t)*4);break;}
    case Kind.Dust:f.velocity*=Mathf.Exp(-4f*dt);tr.position=(Vector2)tr.position+f.velocity*dt;tr.localScale=Vector3.one*Mathf.Lerp(f.size,f.endSize,ease);c.a*=(1-t)*(1-t);break;
   }
   f.r.color=c;
  }
 }
 void OnDestroy(){if(ring)Destroy(ring);if(ringTexture)Destroy(ringTexture);}
}
}
