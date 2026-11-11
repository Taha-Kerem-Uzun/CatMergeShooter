using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace CatMerge {
// Powerup bar: +1 Shot, Bomb, Shake, Swap. Each button uses inventory first; when empty it offers one
// rewarded video use (if an ad is ready and the per-game cap allows), otherwise a coin purchase.
public class CozyHelperHUD:MonoBehaviour {
 public GameManager game;Canvas canvas;RectTransform safe,design;readonly Button[] buttons=new Button[4];readonly Text[] labels=new Text[4];readonly Image[] icons=new Image[4];Text status,turboLabel;Button turboButton;Image[] streakPaws=new Image[3];RectTransform streakTray;bool waitingForAd;readonly bool[] offered=new bool[4];
 static readonly string[] Names={"+1 Atış","Bomba","Sallama","Değiştir"};
 Sprite Icon(int i){var hub=CozyHubArt.Live;if(i==0)return hub?hub.Get("ExtraShot"):null;if(i==1)return CozyHomeArt.Get("Brush");if(i==2)return hub?hub.Get("AimIcon"):null;return hub?hub.Get("SwapIcon"):null;}
 void Start(){canvas=CozyUI.Canvas(transform,"Helper Inventory",150);safe=CozyUI.Rect(canvas.transform,"Safe Area");CozyUI.Stretch(safe);design=CozyUI.Rect(safe,"Helper Design");design.anchorMin=design.anchorMax=Vector2.one*.5f;design.sizeDelta=new Vector2(720,1280);
  Sprite tray=CozyPlayArt.Live?CozyPlayArt.Live.Get("HelperTray"):(CozyHubArt.Live?CozyHubArt.Live.Get("Tab"):null);
  for(int i=0;i<4;i++){int index=i;var kind=CozyHelpers.All[i];var b=CozyUI.Button(design,"Powerup "+kind,tray,new Rect(16+i*174,1176,166,76),()=>Press(index));b.GetComponent<Image>().preserveAspect=false;buttons[i]=b;icons[i]=CozyUI.Image(b.transform,"Powerup icon",Icon(i),new Rect(6,15,44,44));icons[i].preserveAspect=true;labels[i]=CozyUI.Text(b.transform,"Label","",new Rect(50,2,112,72),17,true);labels[i].resizeTextForBestFit=true;labels[i].resizeTextMinSize=11;labels[i].resizeTextMaxSize=17;}
  turboButton=CozyUI.Button(design,"Turbo Shot",tray,new Rect(487,1100,206,60),()=>game.physicsGame.ToggleTurbo());turboButton.GetComponent<Image>().preserveAspect=false;turboLabel=CozyUI.Text(turboButton.transform,"Turbo Label","",new Rect(5,0,196,60),20,true);
  var trayPanel=CozyUI.Panel(design,"Paw Streak",new Rect(28,990,205,48),new Color(1,.94f,.86f,.9f));if(tray){trayPanel.sprite=tray;trayPanel.type=Image.Type.Simple;trayPanel.preserveAspect=false;trayPanel.color=Color.white;}streakTray=trayPanel.rectTransform;CozyUI.Text(trayPanel.transform,"Streak Title","TURBO",new Rect(7,0,73,48),17,true);for(int j=0;j<3;j++)streakPaws[j]=CozyUI.Image(trayPanel.transform,"Charge Paw "+j,CozyHubArt.Live?CozyHubArt.Live.Get("NavPaw"):null,new Rect(82+j*38,8,32,32));
  status=CozyUI.Text(design,"Helper Feedback","",new Rect(60,885,600,35),20,true);
  if(!Object.FindAnyObjectByType<EventSystem>())new GameObject("Helper EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));}
 string Done(CozyHelper kind)=>kind==CozyHelper.ExtraShots?"+1 atış eklendi":kind==CozyHelper.Bomb?"Bomba hazır: bir kediye dokun":kind==CozyHelper.Shake?"Kediler sallandı!":"Mevcut ve sonraki kedi değişti";
 void Press(int i){
  var kind=CozyHelpers.All[i];var pg=game.physicsGame;if(waitingForAd||!pg)return;
  if(kind==CozyHelper.Bomb&&pg.BombArmed){pg.DisarmBomb();status.SetLocalized(pg.BombArmed?"Bomba hazır: bir kediye dokun":"Bomba iptal edildi");return;}
  if(CozyHelpers.Count(kind)>0){if(CozyHelpers.Use(game,kind))status.SetLocalized(Done(kind));return;}
  if(CozyHelpers.CanUseWithAd(game,kind)){waitingForAd=true;CozyHelpers.UseWithAd(game,kind,ok=>{waitingForAd=false;status.SetLocalized(ok?Done(kind):"Reklam tamamlanmadı.");});return;}
  if(CozyHelpers.BuyAndUse(game,kind)){CozyAudio.Live.Reward(false,3);status.SetLocalized(Done(kind));}else status.SetLocalized("Biraz daha altın biriktir.");
 }
 void Update(){if(!canvas)return;var area=Screen.safeArea;safe.anchorMin=new Vector2(area.xMin/Screen.width,area.yMin/Screen.height);safe.anchorMax=new Vector2(area.xMax/Screen.width,area.yMax/Screen.height);design.localScale=Vector3.one*Mathf.Min(safe.rect.width/720,safe.rect.height/1280);
  status.enabled=game&&game.State==GameState.ReadyToAim;bool visible=game&&game.State!=GameState.Won&&game.State!=GameState.Lost&&game.State!=GameState.LastChance;canvas.enabled=visible;var physics=game.physicsGame;
  for(int j=0;j<3;j++)streakPaws[j].color=j<physics.PawStreak.Charge?new Color(1,.56f,.72f,1):new Color(.65f,.58f,.6f,.35f);streakTray.localScale=Vector3.one*(physics.TurboAvailable?1f+.035f*Mathf.Sin(Time.unscaledTime*5f):1f);
  bool showTurbo=visible&&game.State==GameState.ReadyToAim&&physics.TurboAvailable;turboButton.gameObject.SetActive(showTurbo);if(showTurbo)turboLabel.SetLocalized(physics.TurboArmed?"TURBO HAZIR":"TURBO ×1");
  bool ready=visible&&game.State==GameState.ReadyToAim&&!waitingForAd;
  for(int i=0;i<4;i++){var kind=CozyHelpers.All[i];int count=CozyHelpers.Count(kind);bool armed=kind==CozyHelper.Bomb&&physics.BombArmed;bool ad=count<1&&CozyHelpers.CanUseWithAd(game,kind);bool coins=count<1&&!ad&&CozyHelpers.CanBuyWithCoins(kind);
   labels[i].SetLocalized(armed?"BOMBA\nHAZIR":count>0?Names[i]+"\n×"+count:ad?Names[i]+"\nREKLAM":Names[i]+"\n"+CozyHelpers.CoinPrice(kind)+" altın");
   buttons[i].gameObject.SetActive(!CozyTournament.Active);buttons[i].interactable=ready&&(armed||count>0||ad||coins);buttons[i].transform.localScale=Vector3.one*(armed?1f+.06f*Mathf.Sin(Time.unscaledTime*8f):1f);
   if(ad&&ready&&!offered[i]){offered[i]=true;CozyAds.Live.Offer("powerup_"+CozyHelpers.Id(kind));}}}
 void OnDestroy(){if(canvas)Destroy(canvas.gameObject);}
}
}
