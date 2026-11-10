using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// Daily entry points on the cat road: today's quests and the level of the day.
public partial class CozyFrontEnd {
 RectTransform dailyPanel;
 void BuildDailyRow(){
  CozyDaily.Ensure();
  var quests=PaintedButton(hub,"","Tab",new Rect(160,1084,262,60),OpenDailyQuests);quests.name="Daily Quests";var qText=quests.GetComponentInChildren<Text>();qText.fontSize=21;qText.resizeTextForBestFit=true;qText.resizeTextMinSize=13;qText.resizeTextMaxSize=21;
  qText.SetLocalized(CozyDaily.AnyClaimable?"GÖREVLER · ÖDÜL VAR!":CozyLocalization.Format("GÖREVLER {0}/{1}",CozyDaily.DoneCount,CozyDaily.QuestCount));
  if(CozyDaily.AnyClaimable){var dot=CozyUI.Image(quests.transform,"Reward Ready Paw",HubSprite("NavPaw"),new Rect(238,-16,30,30));dot.color=new Color(1,.5f,.66f);dot.gameObject.AddComponent<CozyDailyPulse>();}
  bool open=CozyDaily.ChallengeAvailable;var challenge=PaintedButton(hub,"","Tab",new Rect(434,1084,262,60),()=>{if(CozyDaily.ChallengeAvailable)CozyDaily.StartChallenge();});challenge.name="Level Of The Day";var cText=challenge.GetComponentInChildren<Text>();cText.fontSize=21;cText.resizeTextForBestFit=true;cText.resizeTextMinSize=13;cText.resizeTextMaxSize=21;
  cText.SetLocalized(open?CozyLocalization.Format("GÜNÜN BÖLÜMÜ +{0}",CozyDaily.ChallengeCoins):"GÜNÜN BÖLÜMÜ ✓");challenge.interactable=open;
 }
 void OpenDailyQuests(){
  CloseDailyQuests();CozyDaily.Ensure();dailyPanel=CozyUI.Rect(design,"Daily Quests Panel");CozyUI.Stretch(dailyPanel);
  var shade=CozyUI.Image(dailyPanel,"Blocker",null,new Rect(-400,-400,1520,2080));shade.color=new Color(.28f,.16f,.22f,.5f);shade.raycastTarget=true;
  CozyUI.Panel(dailyPanel,"Card",new Rect(40,190,640,880),new Color(1,.95f,.89f,.99f));
  Paint(dailyPanel,"Title","Title",new Rect(65,150,590,110));CozyUI.Text(dailyPanel,"Title Text","GÜNLÜK GÖREVLER",new Rect(110,171,500,65),36,true);
  var s=CampaignProgress.State;CozyUI.Text(dailyPanel,"Streak",CozyLocalization.Format("{0}. gün · En iyi kombo ×{1} · {2} birleştirme",Mathf.Max(1,s.daysPlayed),s.bestCombo,s.lifetimeMerges),new Rect(70,265,580,40),19,true);
  for(int i=0;i<CozyDaily.QuestCount;i++){int slot=i;float y=320+i*170;Paint(dailyPanel,"Quest Row "+i,"RankRow",new Rect(65,y,590,150));
   CozyUI.Text(dailyPanel,"Quest Text "+i,CozyDaily.Describe(slot),new Rect(212,y+14,252,50),22,true).resizeTextForBestFit=true;
   int progress=CozyDaily.Progress(slot),target=CozyDaily.Target(slot);
   CozyUI.Panel(dailyPanel,"Track "+i,new Rect(215,y+78,240,16),new Color(.91f,.77f,.7f,.85f));CozyUI.Panel(dailyPanel,"Fill "+i,new Rect(215,y+78,240f*progress/Mathf.Max(1,target),16),new Color(.55f,.78f,.55f));
   CozyUI.Text(dailyPanel,"Count "+i,progress.ToString("N0",CozyLocalization.Culture)+" / "+target.ToString("N0",CozyLocalization.Culture),new Rect(215,y+98,240,36),19,true);
   bool claimed=CozyDaily.Claimed(slot),done=CozyDaily.Done(slot);
   var claim=PaintedButton(dailyPanel,"",done&&!claimed?"Price":"Tab",new Rect(470,y+40,165,70),()=>{if(CozyDaily.Claim(slot)){CozyAudio.Live.Reward(false,4);OpenDailyQuests();}});var label=claim.GetComponentInChildren<Text>();label.fontSize=22;label.resizeTextForBestFit=true;label.resizeTextMinSize=13;label.resizeTextMaxSize=22;
   label.SetLocalized(claimed?"ALINDI":CozyLocalization.Format("+{0} ALTIN",CozyDaily.Reward(slot)));claim.interactable=done&&!claimed;}
  bool all=CozyDaily.AllClaimed,bonus=CozyDaily.BonusClaimed;
  var chest=PaintedButton(dailyPanel,"",all&&!bonus?"Play":"Tab",new Rect(95,838,530,86),()=>{if(CozyDaily.ClaimBonus()){CozyAudio.Live.Reward(true,2);OpenDailyQuests();}});var chestText=chest.GetComponentInChildren<Text>();chestText.fontSize=24;chestText.resizeTextForBestFit=true;chestText.resizeTextMinSize=14;chestText.resizeTextMaxSize=24;
  chestText.SetLocalized(bonus?"BÜYÜK ÖDÜL ALINDI · YENİ GÖREVLER YARIN":CozyLocalization.Format("HEPSİNİ BİTİR: +{0} ALTIN +1 ATIŞ",CozyDaily.AllDoneCoins));chest.interactable=all&&!bonus;
  var close=PaintedButton(dailyPanel,"","Tab",new Rect(230,945,260,68),()=>{CloseDailyQuests();if(hubTab==0)ShowHub(0);});close.GetComponentInChildren<Text>().SetLocalized("KAPAT");
 }
 void CloseDailyQuests(){if(dailyPanel){dailyPanel.gameObject.SetActive(false);Destroy(dailyPanel.gameObject);dailyPanel=null;}}
}
public class CozyDailyPulse:MonoBehaviour {void Update(){transform.localScale=Vector3.one*(1f+.12f*Mathf.Abs(Mathf.Sin(Time.unscaledTime*4f)));}}
}
namespace CatMerge {
// Pulses on the shop tab while today's login gift is still unclaimed, so daily players notice it from the road.
public class CozyDailyGiftBadge:MonoBehaviour {Image image;void Awake(){image=GetComponent<Image>();}void Update(){bool show=CozyAdRules.CanDaily;if(image.enabled!=show)image.enabled=show;if(show)transform.localScale=Vector3.one*(1f+.12f*Mathf.Abs(Mathf.Sin(Time.unscaledTime*4f)));}}
}
