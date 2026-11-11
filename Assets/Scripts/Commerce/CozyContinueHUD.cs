using System;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// Shown when the shot budget is exhausted but the level is still recoverable.
// Offers +5 shots for earned coins (escalating), +3 shots for one optional video, or a normal loss.
public class CozyContinueHUD:MonoBehaviour {
 public GameManager game;Canvas canvas;RectTransform root;Text title,body,wallet,status;Button coinButton,videoButton,declineButton;Text coinLabel,videoLabel;Image progressFill;string token;float nextRefresh,shownAt,messageUntil;bool wasShown;
 void Start(){if(!game||!game.physicsGame)return;token=Guid.NewGuid().ToString("N");canvas=CozyUI.Canvas(transform,"Last Chance Continue",530);var design=CozySafeDesign.Create(canvas);root=CozyUI.Rect(design,"Last Chance Root");CozyUI.Stretch(root);
  var shade=CozyUI.Image(root,"Blocker",null,new Rect(-400,-400,1520,2080));shade.color=new Color(.28f,.16f,.22f,.5f);shade.raycastTarget=true;
  var art=CozyPlayArt.Live;Sprite modalSprite=art?art.Get("Modal"):null,tray=art?art.Get("HelperTray"):null;
  if(modalSprite){var m=CozyUI.Image(root,"Cat Ear Modal",modalSprite,new Rect(55,290,610,700));m.preserveAspect=false;}else CozyUI.Panel(root,"Modal",new Rect(55,290,610,700),new Color(1,.95f,.92f,.98f));
  title=CozyUI.Text(root,"Title","SON BİR ŞANS!",new Rect(100,420,520,70),36,true);
  body=CozyUI.Text(root,"Body","",new Rect(110,490,500,50),23,true);body.resizeTextForBestFit=true;body.resizeTextMinSize=15;body.resizeTextMaxSize=23;
  CozyUI.Panel(root,"Progress Track",new Rect(150,548,420,16),new Color(.91f,.77f,.7f,.85f));progressFill=CozyUI.Panel(root,"Progress Fill",new Rect(150,548,0,16),new Color(.55f,.78f,.55f));
  coinButton=MakeButton("Continue Coins",tray,new Rect(130,590,460,88),OnCoins,out coinLabel);
  videoButton=MakeButton("Continue Video",tray,new Rect(130,690,460,80),OnVideo,out videoLabel);
  declineButton=MakeButton("Give Up",null,new Rect(200,790,320,62),()=>game.physicsGame.DeclineContinue(),out var declineLabel);declineButton.GetComponent<Image>().color=new Color(1,1,1,0);declineLabel.SetLocalized("HAYIR, BİTİR");declineLabel.fontSize=22;
  wallet=CozyUI.Text(root,"Wallet","",new Rect(130,860,460,40),20,true);
  status=CozyUI.Text(root,"Status","",new Rect(80,1000,560,50),20,true);
  root.gameObject.SetActive(false);}
 Button MakeButton(string name,Sprite sprite,Rect pos,UnityEngine.Events.UnityAction action,out Text label){var b=CozyUI.Button(root,name,sprite,pos,action);var img=b.GetComponent<Image>();img.preserveAspect=false;if(!sprite)img.color=new Color(1,.86f,.74f);label=CozyUI.Text(b.transform,"Label","",new Rect(10,0,pos.width-20,pos.height),25,true);label.resizeTextForBestFit=true;label.resizeTextMinSize=15;label.resizeTextMaxSize=26;return b;}
 void OnCoins(){if(Time.unscaledTime<shownAt+.35f)return;if(game.physicsGame.ContinueWithCoins())CozyAudio.Live.Reward(false,6);else Message("Biraz daha altın biriktir.");}
 void OnVideo(){if(Time.unscaledTime<shownAt+.35f)return;var pg=game.physicsGame;if(pg.ContinueVideoUsed)return;if(!CozyAds.Live.ShowRewarded("continue",()=>{if(!game||game.State!=GameState.LastChance)return;if(!CozyAdRules.Grant(token+"-continue",0))return;if(pg.ContinueWithVideo())CozyAudio.Live.Reward(false,6);}))Message("Reklam şu anda hazır değil.");}
 void Message(string text){status.SetLocalized(text);messageUntil=Time.unscaledTime+3;}
 void Update(){if(!canvas||!game)return;bool show=game.State==GameState.LastChance;if(show&&!wasShown){shownAt=Time.unscaledTime;messageUntil=0;CozyAds.Live.Offer("continue");}wasShown=show;if(root.gameObject.activeSelf!=show)root.gameObject.SetActive(show);if(!show)return;
  // Gentle pop-in so the offer reads as a moment, not an error.
  float t=Mathf.Clamp01((Time.unscaledTime-shownAt)/.22f);root.localScale=Vector3.one*Mathf.Lerp(.9f,1f,1-(1-t)*(1-t));
  if(Time.unscaledTime<nextRefresh)return;nextRefresh=Time.unscaledTime+.2f;var pg=game.physicsGame;int coins=CampaignProgress.State.coins,price=pg.ContinueCoinPrice;
  float progress=Mathf.Clamp01(game.levels.Progress.Fraction(game.levels.Objective));int stagesLeft=game.levels.StageCount-game.levels.StageIndex-1;
  bool clears=pg.LastChanceClearsCats;int clearCount=MonetizationConfig.Current.continueClearCats;
  body.SetLocalized(clears?(pg.LastChanceReason=="BoardFull"?"Saha doldu! En alttaki kediler temizlensin mi?":"Kediler çizgiye ulaştı! En alttakiler temizlensin mi?"):game.levels.Complete(game.score.Score)&&stagesLeft>0?"Bu hedef tamam! Sonraki aşama için atış lazım.":progress<.05f?"Birkaç atış daha her şeyi değiştirebilir!":CozyLocalization.Format("Hedefin %{0} tamam. Bırakma!",Mathf.RoundToInt(progress*100)));
  CozyUI.Place(progressFill.rectTransform,new Rect(150,548,420*progress,16));
  coinLabel.SetLocalized(clears?CozyLocalization.Format("{0} KEDİ TEMİZLE · {1} ALTIN",clearCount,price):CozyLocalization.Format("+{0} ATIŞ · {1} ALTIN",PhysicsGameController.CoinContinueShots,price));coinButton.interactable=coins>=price;
  bool videoAvailable=!pg.ContinueVideoUsed;videoButton.gameObject.SetActive(videoAvailable);if(videoAvailable){videoLabel.SetLocalized(clears?CozyLocalization.Format("REKLAM İZLE · {0} KEDİ TEMİZLE",clearCount):CozyLocalization.Format("REKLAM İZLE VE DEVAM ET · +{0} ATIŞ",PhysicsGameController.VideoContinueShots));videoButton.interactable=CozyAds.Live.RewardReady;}
  wallet.SetLocalized(CozyLocalization.Format("Altının: {0}",coins));status.enabled=Time.unscaledTime<messageUntil;}
 void OnDestroy(){if(canvas)Destroy(canvas.gameObject);}
}
}
