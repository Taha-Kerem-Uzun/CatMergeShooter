using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// First time a species is born on the board: a sunburst, the cat springing in and a "new cat" ribbon.
// Overlay only (no raycasts), runs on unscaled time so hit-stop never stretches it.
public class CozyDiscoveryBanner:MonoBehaviour {
 public const float Duration=2.4f;
 Canvas canvas;RectTransform safe,design,root;Image rays,glow,cat,ribbon;Text title,catLabel;Image[] stars=new Image[10];float shownAt=-1;GameManager game;
 public bool Visible=>canvas&&root.gameObject.activeSelf;
 public void Show(CatData data){if(!data)return;Build();cat.sprite=data.Idle;string catName=data.level>=1&&data.level<=CozyFrontEnd.CatNames.Length?CozyFrontEnd.CatNames[data.level-1]:data.catName;catLabel.SetLocalized(catName??"");title.SetLocalized("YENİ KEDİ!");var tint=CozyJuice.Tint(data.level);rays.color=new Color(tint.r*.92f,tint.g*.85f,tint.b*.9f,0);shownAt=Time.unscaledTime;root.gameObject.SetActive(true);}
 void Build(){
  if(canvas)return;game=GetComponent<GameManager>();canvas=CozyUI.Canvas(transform,"Cat Discovery Banner",136);foreach(var gr in canvas.GetComponents<GraphicRaycaster>())gr.enabled=false;
  safe=CozyUI.Rect(canvas.transform,"Discovery Safe Area");CozyUI.Stretch(safe);design=CozyUI.Rect(safe,"Discovery Design");design.anchorMin=design.anchorMax=Vector2.one*.5f;design.sizeDelta=new Vector2(720,1280);
  root=CozyUI.Rect(design,"Discovery Root");CozyUI.Place(root,new Rect(160,250,400,420));
  rays=CozyUI.Image(root,"Sunburst",Sunburst,new Rect(-60,-70,520,520));rays.raycastTarget=false;
  glow=CozyUI.Image(root,"Warm Glow",CozyGeneratedArt.SoftCircle,new Rect(70,50,260,260));glow.color=new Color(1,.97f,.86f,.85f);glow.raycastTarget=false;
  var sparkle=CozyPlayArt.Live?CozyPlayArt.Live.Get("Sparkle"):null;for(int i=0;i<stars.Length;i++){stars[i]=CozyUI.Image(root,"Discovery Star",sparkle?sparkle:CozyGeneratedArt.Dot,new Rect(185,165,30,30));stars[i].raycastTarget=false;}
  cat=CozyUI.Image(root,"Discovered Cat",null,new Rect(80,40,240,240));cat.raycastTarget=false;
  ribbon=CozyUI.Panel(root,"Discovery Ribbon",new Rect(20,285,360,112),new Color(1,.78f,.85f,.97f));ribbon.raycastTarget=false;var edge=CozyUI.Panel(ribbon.transform,"Ribbon Edge",new Rect(6,6,348,100),new Color(1,.93f,.95f,.6f));edge.raycastTarget=false;
  title=CozyUI.Text(ribbon.transform,"Discovery Title","",new Rect(0,8,360,50),36,true);title.color=new Color(.62f,.2f,.4f);var sh=title.gameObject.AddComponent<Shadow>();sh.effectColor=new Color(1,1,1,.8f);sh.effectDistance=new Vector2(0,-2);
  catLabel=CozyUI.Text(ribbon.transform,"Discovery Name","",new Rect(0,56,360,44),27,true);catLabel.color=CozyUI.Ink;
  root.gameObject.SetActive(false);
 }
 void Update(){
  if(!canvas||shownAt<0)return;var a=Screen.safeArea;safe.anchorMin=new Vector2(a.xMin/Screen.width,a.yMin/Screen.height);safe.anchorMax=new Vector2(a.xMax/Screen.width,a.yMax/Screen.height);safe.offsetMin=safe.offsetMax=Vector2.zero;design.localScale=Vector3.one*Mathf.Min(safe.rect.width/720,safe.rect.height/1280);
  float age=Time.unscaledTime-shownAt;bool blocked=game&&(game.State==GameState.Won||game.State==GameState.Lost||game.State==GameState.Paused);if(age>=Duration||blocked){root.gameObject.SetActive(false);shownAt=-1;return;}
  float fadeIn=Mathf.Clamp01(age/.18f),fadeOut=Mathf.Clamp01((Duration-age)/.35f),alpha=fadeIn*fadeOut;
  // elastic spring for the cat, a quick ribbon slide, slowly turning rays
  float spring=age<.05f?0:1-Mathf.Exp(-6f*(age-.05f))*Mathf.Cos(11f*(age-.05f));float exit=1+.25f*(1-fadeOut);
  cat.rectTransform.localScale=Vector3.one*spring*exit;cat.rectTransform.localRotation=Quaternion.Euler(0,0,Mathf.Sin(age*3.4f)*6*Mathf.Clamp01(age/.6f));cat.color=new Color(1,1,1,fadeOut);
  rays.rectTransform.localRotation=Quaternion.Euler(0,0,-age*28);rays.rectTransform.localScale=Vector3.one*(.6f+.4f*Mathf.Min(1,age*3))*(1+.04f*Mathf.Sin(age*5));var rc=rays.color;rc.a=alpha;rays.color=rc;
  glow.color=new Color(1,.97f,.86f,.8f*alpha*(.8f+.2f*Mathf.Sin(age*6)));
  float slide=Mathf.Clamp01((age-.15f)/.3f);slide=1-(1-slide)*(1-slide)*(1-slide);ribbon.rectTransform.localScale=new Vector3(Mathf.Lerp(.3f,1,slide),Mathf.Lerp(.6f,1,slide),1)*(1+.05f*Mathf.Sin(Mathf.Clamp01((age-.4f)/.25f)*Mathf.PI));
  var col=ribbon.color;col.a=.97f*alpha*slide;ribbon.color=col;title.color=new Color(.62f,.2f,.4f,alpha*slide);catLabel.color=new Color(CozyUI.Ink.r,CozyUI.Ink.g,CozyUI.Ink.b,alpha*slide);
  for(int i=0;i<stars.Length;i++){float t=Mathf.Repeat(age*.9f+i/(float)stars.Length,1);float ang=i*2.4f+age*.8f;float rad=Mathf.Lerp(60,200,t);var r=stars[i].rectTransform;r.anchoredPosition=new Vector2(200+Mathf.Cos(ang)*rad,-160+Mathf.Sin(ang)*rad*.8f);r.localScale=Vector3.one*Mathf.Sin(t*Mathf.PI)*(i%3==0?1.3f:.9f);r.localRotation=Quaternion.Euler(0,0,age*120+i*30);stars[i].color=new Color(1,.9f,.55f,alpha*Mathf.Sin(t*Mathf.PI));}
 }
 void OnDestroy(){if(canvas)Destroy(canvas.gameObject);}
 // Shared soft twelve-ray sunburst (also used by the win celebration); generated once, never saved.
 static Sprite sunburst;public static Sprite Sunburst{get{if(sunburst)return sunburst;var tex=new Texture2D(160,160,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.DontSave};var px=new Color32[160*160];
  for(int y=0;y<160;y++)for(int x=0;x<160;x++){float u=(x+.5f)/80-1,v=(y+.5f)/80-1,d=Mathf.Sqrt(u*u+v*v);float ang=Mathf.Atan2(v,u);float ray=Mathf.SmoothStep(.35f,1,Mathf.Cos(ang*12)*.5f+.5f);float fall=Mathf.Clamp01(1-d);px[y*160+x]=new Color32(255,255,255,(byte)(Mathf.Clamp01(ray*Mathf.Pow(fall,.8f)*1.5f+Mathf.Clamp01(1-d*2.2f)*.6f)*255));}
  tex.SetPixels32(px);tex.Apply();sunburst=Sprite.Create(tex,new Rect(0,0,160,160),Vector2.one*.5f,100);sunburst.hideFlags=HideFlags.DontSave;return sunburst;}}
}
}
