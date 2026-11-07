using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public class CozyComboSides:MonoBehaviour {
 const int Capacity=96;sealed class Piece{public Image image;public Vector2 start,velocity;public float age,life,size,spin,phase;public Color color;}
 readonly Piece[] pieces=new Piece[Capacity];readonly System.Random random=new System.Random(72491);Canvas canvas;RectTransform safe,design;GameManager game;Sprite sparkle,paw;int cursor;
 public int LastCount{get;private set;}public int LastCombo{get;private set;}public float LastSize{get;private set;}public float LastLifetime{get;private set;}public int CapacityCount=>Capacity;public int ActiveCount{get{int n=0;foreach(var p in pieces)if(p!=null&&p.image.enabled)n++;return n;}}
 static readonly Color[] Colors={new Color(1,.65f,.77f,.9f),new Color(.75f,.66f,.98f,.9f),new Color(1,.83f,.48f,.9f),new Color(.64f,.87f,.73f,.9f),new Color(1,.86f,.74f,.9f)};
 public void Initialize(GameManager owner){game=owner;sparkle=CozyPlayArt.Live.Get("Sparkle");paw=CozyHubArt.Live.Get("NavPaw");canvas=CozyUI.Canvas(transform,"Cozy Side Combo Effects",130);safe=CozyUI.Rect(canvas.transform,"Effects Safe Area");CozyUI.Stretch(safe);design=CozyUI.Rect(safe,"Effects Design");design.anchorMin=design.anchorMax=Vector2.one*.5f;design.sizeDelta=new Vector2(720,1280);for(int i=0;i<Capacity;i++){var im=CozyUI.Image(design,"Pastel Side Spark "+i,i%4==0?paw:sparkle,new Rect(0,0,20,20));im.enabled=false;pieces[i]=new Piece{image=im};}Fit();}
 float Range(float min,float max)=>Mathf.Lerp(min,max,(float)random.NextDouble());
 public void Play(int combo){if(combo<2||!canvas)return;int tier=Mathf.Clamp(combo-1,1,6),perSide=tier==1?13:tier==2?20:tier==3?28:tier==4?36:40;LastCombo=combo;int accents=2+Mathf.Min(tier,4);LastCount=(perSide+accents)*2;LastSize=36+tier*7;LastLifetime=1.45f+tier*.16f;
 for(int side=0;side<2;side++)for(int i=0;i<perSide+accents;i++){var p=pieces[cursor++%Capacity];float direction=side==0?1:-1;bool captionSpark=i>=perSide;
 float band=i%3;
 float y=captionSpark?246:435+band*160;
 bool accent=i==0||i==perSide;
 float x=captionSpark?(side==0?167:553):(side==0?35:685);
 p.start=new Vector2(x+Range(-14,14),-y+Range(-24,24));
 p.velocity=captionSpark
  ?new Vector2(-direction*Range(28,93),Range(48,115))
  :new Vector2(direction*Range(88,145+tier*13),Range(75,158+tier*11));p.age=0;p.life=LastLifetime*Range(.8f,1.12f);p.size=accent?LastSize*(captionSpark?1.55f:1.9f):LastSize*Range(.7f,1.25f);p.spin=Range(-120,120);p.phase=Range(0,6.28f);p.color=Colors[i%Colors.Length];p.image.sprite=!captionSpark&&(accent||i%4==0)?paw:sparkle;p.image.enabled=true;CozyUI.Place(p.image.rectTransform,new Rect(p.start.x-p.size*.5f,-p.start.y-p.size*.5f,p.size,p.size));p.image.color=p.color;}}
 void Fit(){var a=Screen.safeArea;safe.anchorMin=new Vector2(a.xMin/Screen.width,a.yMin/Screen.height);safe.anchorMax=new Vector2(a.xMax/Screen.width,a.yMax/Screen.height);safe.offsetMin=safe.offsetMax=Vector2.zero;design.localScale=Vector3.one*Mathf.Min(safe.rect.width/720,safe.rect.height/1280);}
 void Update(){if(!canvas)return;Fit();canvas.enabled=game&&game.State!=GameState.Won&&game.State!=GameState.Lost&&game.State!=GameState.Paused;foreach(var p in pieces){if(!p.image.enabled)continue;p.age+=Time.deltaTime;float t=p.age/p.life;if(t>=1){p.image.enabled=false;continue;}var r=p.image.rectTransform;r.anchoredPosition=p.start+p.velocity*p.age+new Vector2(Mathf.Sin(p.age*5+p.phase)*8,-85*p.age*p.age);r.localRotation=Quaternion.Euler(0,0,p.spin*p.age);r.localScale=Vector3.one*(.85f+.25f*Mathf.Sin(t*Mathf.PI));var color=p.color;color.a*=Mathf.Min(1,t*10)*Mathf.Pow(1-t,.8f);p.image.color=color;}}
 void OnDestroy(){if(canvas)Destroy(canvas.gameObject);}
}
}
