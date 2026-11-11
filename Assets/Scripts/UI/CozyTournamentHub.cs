using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
namespace CatMerge {
// Weekly tournament entry on the cat road and its leaderboard panel.
public partial class CozyFrontEnd {
 RectTransform tournamentPanel;Text tournamentStatus;
 static void FitText(Button b,int max){var t=b.GetComponentInChildren<Text>();t.fontSize=max;t.resizeTextForBestFit=true;t.resizeTextMinSize=12;t.resizeTextMaxSize=max;}
 void BuildTournamentButton(Rect rect){
  CozyTournament.Ensure();bool unlocked=CozyTournament.Unlocked;
  var b=PaintedButton(hub,"","Tab",rect,OpenTournament);b.name="Weekly Tournament";FitText(b,21);b.interactable=unlocked;
  var label=b.GetComponentInChildren<Text>();
  if(!CozyTournament.Enabled)b.gameObject.SetActive(false);
  else if(!unlocked)label.SetLocalized(CozyLocalization.Format("TURNUVA · BÖLÜM {0}",MonetizationConfig.Current.tournamentUnlockLevel));
  else if(CozyTournament.RewardPending)label.SetLocalized("TURNUVA · ÖDÜL VAR!");
  else label.SetLocalized(CozyLocalization.Format("TURNUVA · {0} HAK",CozyTournament.TicketsLeft));
  if(unlocked&&(CozyTournament.RewardPending||CozyTournament.TicketsLeft>0)){var dot=CozyUI.Image(b.transform,"Tournament Ready Paw",HubSprite("NavPaw"),new Rect(rect.width-24,-16,30,30));dot.color=new Color(1,.78f,.3f);dot.gameObject.AddComponent<CozyDailyPulse>();}
 }
 public void OpenTournament(){
  CloseTournament();if(!CozyTournament.Unlocked)return;CozyTournament.Ensure();
  tournamentPanel=CozyUI.Rect(design,"Tournament Panel");CozyUI.Stretch(tournamentPanel);var p=tournamentPanel;
  var shade=CozyUI.Image(p,"Blocker",null,new Rect(-400,-400,1520,2080));shade.color=new Color(.28f,.16f,.22f,.5f);shade.raycastTarget=true;
  CozyUI.Panel(p,"Card",new Rect(40,150,640,1000),new Color(1,.95f,.89f,.99f));
  Paint(p,"Title","Title",new Rect(65,110,590,110));CozyUI.Text(p,"Title Text","HAFTALIK TURNUVA",new Rect(110,131,500,65),34,true);
  CozyUI.Text(p,"Info",CozyLocalization.Format("Bölüm {0}",CozyTournament.Level+1)+" · "+CozyTournament.TimeLeftText,new Rect(70,228,580,40),22,true);
  var rules=CozyUI.Text(p,"Rules","Herkes aynı bölümü oynar. Güçlendirici ve devam yok. En iyi skorun sayılır.",new Rect(70,268,580,60),18,false);rules.resizeTextForBestFit=true;rules.resizeTextMinSize=12;rules.resizeTextMaxSize=18;
  float listTop=345;
  if(CozyTournament.RewardPending){
   Paint(p,"Reward Row","RankRow",new Rect(65,340,590,84));listTop=440;
   CozyUI.Text(p,"Reward Text","GEÇEN HAFTANIN ÖDÜLÜ HAZIR",new Rect(128,350,290,64),21,true).resizeTextForBestFit=true;
   var claim=PaintedButton(p,"","Price",new Rect(425,354,215,56),()=>CozyTournament.ClaimReward((tier,rank,total)=>{if(tier<0){Status("Ödül şu anda alınamadı. Sonra tekrar dene.");return;}CozyAudio.Live.Reward(true,2);OpenTournament();Status(CozyLocalization.Format("{0}! Sıran #{1} / {2} · +{3} altın",CozyLocalization.T(CozyTournament.TierNames[tier]),rank,total,CozyTournament.TierCoins[tier])+(CozyTournament.TierPowerups[tier]>0?CozyLocalization.Format(" · her güçlendiriciden +{0}",CozyTournament.TierPowerups[tier]):""));}));
   FitText(claim,22);claim.GetComponentInChildren<Text>().SetLocalized("ÖDÜLÜ AL");
  }
  var list=CozyUI.Rect(p,"Leaderboard");CozyUI.Stretch(list);
  var loading=CozyUI.Text(list,"Loading","Sıralama yükleniyor…",new Rect(70,listTop+20,580,40),20,true);
  float top=listTop;var panelRef=p;
  CozyTournament.Fetch(snap=>{
   if(!panelRef||panelRef!=tournamentPanel)return;
   if(snap==null){loading.SetLocalized("Sıralamaya şu anda ulaşılamıyor.");return;}
   loading.gameObject.SetActive(false);
   int topCount=snap.playerRank>0&&snap.playerRank<=8?8:5;float y=top;
   for(int i=0;i<snap.top.Length&&i<topCount;i++){Row(list,snap.top[i],y);y+=42;}
   if(snap.around.Length>0){CozyUI.Text(list,"Gap","• • •",new Rect(70,y,580,30),18,true);y+=32;foreach(var e in snap.around){Row(list,e,y);y+=42;}}
   string me=snap.HasPlayerRank?CozyLocalization.Format("En iyi skorun {0} · Sıran #{1} / {2}",snap.playerScore.ToString("N0",CozyLocalization.Culture),snap.playerRank,snap.total):CozyLocalization.Format("Henüz skorun yok · {0} oyuncu yarışıyor",snap.total);
   CozyUI.Text(list,"Me",me,new Rect(70,880,580,40),21,true).resizeTextForBestFit=true;
  });
  bool canPlay=CozyTournament.CanPlay;
  var play=PaintedButton(p,"",canPlay?"Play":"Tab",new Rect(95,930,530,86),()=>{if(!CozyTournament.Start())Status("Bugünkü hakların bitti. Yarın yeni haklar gelir.");});FitText(play,28);play.interactable=canPlay;
  play.GetComponentInChildren<Text>().SetLocalized(canPlay?CozyLocalization.Format("OYNA · {0} HAK KALDI",CozyTournament.TicketsLeft):"BUGÜNKÜ HAKLAR BİTTİ");
  bool adPossible=!canPlay&&CozyTournament.AdTicketsLeft>0;
  var close=PaintedButton(p,"","Tab",adPossible?new Rect(95,1040,250,68):new Rect(230,1040,260,68),()=>{CloseTournament();if(hubTab==0)ShowHub(0);});close.GetComponentInChildren<Text>().SetLocalized("KAPAT");
  if(adPossible){
   if(CozyTournament.CanWatchForTicket)CozyAds.Live.Offer("tournament_ticket");
   var ad=PaintedButton(p,"","Price",new Rect(375,1040,250,68),()=>CozyTournament.WatchForTicket(ok=>{if(ok)OpenTournament();else Status("Reklam tamamlanmadı.");}));FitText(ad,21);ad.interactable=CozyTournament.CanWatchForTicket;
   ad.GetComponentInChildren<Text>().SetLocalized(CozyTournament.CanWatchForTicket?"REKLAM İZLE · +1 HAK":"REKLAM HAZIR DEĞİL");
  }
  tournamentStatus=CozyUI.Text(p,"Status","",new Rect(60,1112,600,34),18,true);
 }
 void Row(RectTransform parent,LeaderboardEntry e,float y){
  var bg=Paint(parent,"Rank "+e.rank,"RankRow",new Rect(65,y,590,38));if(e.isPlayer)bg.color=new Color(1,.78f,.86f);
  CozyUI.Text(parent,"Rank No "+e.rank,"#"+e.rank,new Rect(104,y,70,38),19,true);
  var name=CozyUI.Text(parent,"Rank Name "+e.rank,e.isPlayer?CozyLocalization.T("SEN")+" · "+e.name:e.name,new Rect(180,y,285,38),19,false);name.alignment=TextAnchor.MiddleLeft;
  var score=CozyUI.Text(parent,"Rank Score "+e.rank,e.score.ToString("N0",CozyLocalization.Culture),new Rect(460,y,180,38),19,true);score.alignment=TextAnchor.MiddleRight;
 }
 void Status(string text){if(tournamentStatus)tournamentStatus.text=text;}
 void CloseTournament(){if(tournamentPanel){tournamentPanel.gameObject.SetActive(false);Destroy(tournamentPanel.gameObject);tournamentPanel=null;}}
}
// In-game tournament ribbon: weekly best and entries left while playing, the run's score and rank after it.
public class CozyTournamentHUD:MonoBehaviour {
 GameManager game;Canvas canvas;Text label;Image ribbon;bool fetched;string rankText="";
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Hook(){SceneManager.sceneLoaded-=OnScene;SceneManager.sceneLoaded+=OnScene;}
 static void OnScene(Scene scene,LoadSceneMode mode){if(scene.name=="Game"&&CozyTournament.Active)new GameObject("Tournament HUD").AddComponent<CozyTournamentHUD>();}
 void Start(){
  canvas=CozyUI.Canvas(transform,"Tournament HUD Canvas",650);var design=CozySafeDesign.Create(canvas);
  ribbon=CozyUI.Image(design,"Tournament Ribbon",CozyHubArt.Live?CozyHubArt.Live.Get("Tab"):null,new Rect(40,1182,640,66));ribbon.preserveAspect=false;if(ribbon.sprite){ribbon.type=Image.Type.Sliced;ribbon.pixelsPerUnitMultiplier=ribbon.sprite.rect.height/66f;}else ribbon.color=new Color(1,.92f,.84f,.95f);
  label=CozyUI.Text(ribbon.transform,"Tournament Label","",new Rect(10,0,620,66),22,true);label.resizeTextForBestFit=true;label.resizeTextMinSize=12;label.resizeTextMaxSize=22;
 }
 void Update(){
  if(!label)return;if(!game)game=FindAnyObjectByType<GameManager>();if(!game)return;
  bool ended=game.State==GameState.Won||game.State==GameState.Lost;
  if(!ended){label.SetLocalized(CozyLocalization.Format("HAFTALIK TURNUVA · EN İYİ {0} · {1} HAK",CozyTournament.Best.ToString("N0",CozyLocalization.Culture),CozyTournament.TicketsLeft));return;}
  if(!fetched){fetched=true;CozyTournament.Fetch(snap=>{if(snap!=null&&snap.HasPlayerRank)rankText=CozyLocalization.Format(" · Sıran #{0} / {1}",snap.playerRank,snap.total);});}
  string head=CozyLocalization.Format("TURNUVA SKORU {0}",CozyTournament.LastSubmitted.ToString("N0",CozyLocalization.Culture));
  label.SetLocalized(head+(CozyTournament.LastWasBest?CozyLocalization.T(" · YENİ REKOR!"):"")+rankText);
  ribbon.transform.localScale=Vector3.one*(CozyTournament.LastWasBest?1f+.03f*Mathf.Sin(Time.unscaledTime*5f):1f);
 }
}
}
