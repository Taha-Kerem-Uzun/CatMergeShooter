using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// Win moment before the result card: sunburst, springy title, cats dropping in one by one, twinkling stars and pastel confetti.
public class CozyWinCelebration:MonoBehaviour {
 public const float Duration=2.6f;public VictoryScreenUI owner;Canvas canvas;RectTransform safe,design;CanvasGroup group;Image[] cats,stars;Vector2[] origins;public bool Active=>canvas&&canvas.gameObject.activeSelf;
 Image rays,card,flash;Text title;
 sealed class Confetti{public Image image;public Vector2 start;public float delay,fall,sway,phase,spin,flip;}
 Confetti[] confetti;static readonly Color[] Paper={new Color(1,.66f,.77f),new Color(.78f,.69f,.98f),new Color(1,.84f,.5f),new Color(.64f,.88f,.74f),new Color(.6f,.8f,1f),new Color(1,.97f,.9f)};
 public void Build(){canvas=CozyUI.Canvas(transform,"Cat Win Celebration",450);group=canvas.gameObject.AddComponent<CanvasGroup>();var shade=CozyUI.Image(canvas.transform,"Win Input Blocker",null,new Rect());CozyUI.Stretch(shade.rectTransform);shade.color=new Color(1,.95f,.86f,.35f);shade.raycastTarget=true;safe=CozyUI.Rect(canvas.transform,"Safe Area");CozyUI.Stretch(safe);design=CozyUI.Rect(safe,"Win Design");design.anchorMin=design.anchorMax=Vector2.one*.5f;design.sizeDelta=new Vector2(720,1280);
  rays=CozyUI.Image(design,"Win Sunburst",CozyDiscoveryBanner.Sunburst,new Rect(10,-20,700,700));rays.color=new Color(1,.78f,.42f,0);rays.raycastTarget=false;
  card=CozyUI.Image(design,"Celebration Card",CozyPlayArt.Live.Get("Modal"),new Rect(50,325,620,640));card.preserveAspect=false;title=CozyUI.Text(design,"You Won","BAŞARDIN!",new Rect(90,440,540,85),55,true);var shadow=title.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(1,.96f,.8f);shadow.effectDistance=new Vector2(0,-2);CozyUI.Text(design,"Win Message","Minik patilerden kocaman kutlama!",new Rect(100,535,520,50),24,true);
  var data=Resources.LoadAll<CatData>("Cats");System.Array.Sort(data,(a,b)=>a.level.CompareTo(b.level));cats=new Image[data.Length];origins=new Vector2[data.Length];for(int i=0;i<data.Length;i++){int columns=data.Length>6?4:3;float x=150+(i%columns)*(columns==4?140:180),y=650+(i/columns)*160;cats[i]=CozyUI.Image(design,"Celebrating Cat "+data[i].level,data[i].Idle,new Rect(x-70,y-70,140,140));origins[i]=cats[i].rectTransform.anchoredPosition;}
  stars=new Image[8];for(int i=0;i<stars.Length;i++){float a=i*Mathf.PI*2/stars.Length;stars[i]=CozyUI.Image(design,"Celebration Sparkle",CozyPlayArt.Live.Get("Sparkle"),new Rect(340+Mathf.Cos(a)*260,640+Mathf.Sin(a)*220,35,35));}
  // Confetti is deterministic per build so the moment looks the same on every device; cosmetic only.
  var rnd=new System.Random(4021);float F(float a,float b)=>Mathf.Lerp(a,b,(float)rnd.NextDouble());int count=CozyEffectBudget.CompactDevice?44:72;confetti=new Confetti[count];
  for(int i=0;i<count;i++){bool petal=i%3==0;var im=CozyUI.Image(design,"Confetti",petal?CozyGeneratedArt.Petal:CozyUI.Rounded(),new Rect(0,0,petal?26:16,petal?17:26));im.preserveAspect=false;im.raycastTarget=false;var c=Paper[i%Paper.Length];im.color=c;confetti[i]=new Confetti{image=im,start=new Vector2(F(20,700),-F(-140,-40)),delay=F(0,.9f),fall=F(330,520),sway=F(18,55),phase=F(0,6.28f),spin=F(-300,300),flip=F(4,9)};}
  flash=CozyUI.Image(canvas.transform,"Win Flash",null,new Rect());CozyUI.Stretch(flash.rectTransform);flash.color=new Color(1,.98f,.92f,0);flash.raycastTarget=false;
  canvas.gameObject.SetActive(false);
 }
 static float Spring(float t,float freq=11,float damp=6)=>t<=0?0:1-Mathf.Exp(-damp*t)*Mathf.Cos(freq*t);
 void Update(){if(!canvas)return;bool visible=owner&&owner.game&&owner.game.State==GameState.Won&&!owner.CelebrationFinished;if(Active!=visible)canvas.gameObject.SetActive(visible);if(!visible)return;float age=owner.WinAge;var area=Screen.safeArea;safe.anchorMin=new Vector2(area.xMin/Screen.width,area.yMin/Screen.height);safe.anchorMax=new Vector2(area.xMax/Screen.width,area.yMax/Screen.height);safe.offsetMin=safe.offsetMax=Vector2.zero;design.localScale=Vector3.one*Mathf.Min(safe.rect.width/720,safe.rect.height/1280);group.alpha=Mathf.Clamp01(age/.15f)*Mathf.Clamp01((Duration-age)/.25f);
  flash.color=new Color(1,.98f,.92f,.75f*Mathf.Clamp01(1-age/.22f));
  card.rectTransform.localScale=Vector3.one*Mathf.Lerp(.7f,1,Spring(age,9,7));
  title.rectTransform.localScale=Vector3.one*Mathf.Lerp(.3f,1,Spring(age-.12f,13,6))*(1+.03f*Mathf.Sin(age*5));
  rays.rectTransform.localRotation=Quaternion.Euler(0,0,-age*22);rays.rectTransform.localScale=Vector3.one*Mathf.Lerp(.4f,1,Spring(age,6,5));rays.color=new Color(1,.78f,.42f,.9f*Mathf.Clamp01(age/.3f));
  for(int i=0;i<cats.Length;i++){float local=age-.25f-i*.07f;float drop=Spring(local,12,7);float hop=local>.5f?Mathf.Abs(Mathf.Sin((local-.5f)*5+i*.7f)):0;cats[i].rectTransform.anchoredPosition=origins[i]+Vector2.up*(hop*18+(1-drop)*160);cats[i].rectTransform.localRotation=Quaternion.Euler(0,0,Mathf.Sin(age*4+i)*5);cats[i].rectTransform.localScale=Vector3.one*(.95f+.08f*hop)*Mathf.Clamp01(local*6);}
  for(int i=0;i<stars.Length;i++){stars[i].rectTransform.localScale=Vector3.one*Mathf.Max(0,.65f+.35f*Mathf.Sin(age*6+i))*Mathf.Clamp01((age-.3f)*4);stars[i].rectTransform.localRotation=Quaternion.Euler(0,0,age*90+i*45);}
  foreach(var c in confetti){float t=age-c.delay;var r=c.image.rectTransform;if(t<0){c.image.enabled=false;continue;}c.image.enabled=true;float y=c.start.y-c.fall*t-30*t*t;r.anchoredPosition=new Vector2(c.start.x+Mathf.Sin(t*2.6f+c.phase)*c.sway,y);r.localRotation=Quaternion.Euler(0,0,c.spin*t);r.localScale=new Vector3(Mathf.Cos(t*c.flip+c.phase),1,1);}
 }
 void OnDestroy(){if(canvas)Destroy(canvas.gameObject);}
}
}
