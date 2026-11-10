using System;
using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public enum CozyQuestKind {Merges,BigCombos,LevelsWon,Cups,Turbo,HighCats,Score}
// Daily loop for long-term players: three rotating quests per UTC day, a bonus for finishing all three,
// and one "level of the day" replay with a once-per-day coin bonus. Everything is local and deterministic
// per day, so it works offline and never needs a server.
public static class CozyDaily {
 public static readonly int[] Targets={30,3,3,6,2,3,3000};
 public static readonly int[] Rewards={70,90,80,90,70,90,70};
 public const int QuestCount=3,AllDoneCoins=150,ChallengeCoins=200;
 const int BonusBit=1<<QuestCount;
 public static string Today=>DateTime.UtcNow.ToString("yyyy-MM-dd");
 static int Seed(string day){int h=17;foreach(char c in day)h=unchecked(h*31+c);return h;}
 public static void Ensure(){
  var s=CampaignProgress.State;
  if(s.questIds==null||s.questIds.Length<QuestCount)s.questIds=new int[QuestCount];
  if(s.questProgress==null||s.questProgress.Length<QuestCount)s.questProgress=new int[QuestCount];
  string today=Today;
  if(s.lastPlayDay!=today){s.lastPlayDay=today;s.daysPlayed++;}
  if(s.questDay==today)return;
  var pool=new List<int>();for(int i=0;i<Targets.Length;i++)pool.Add(i);var random=new System.Random(Seed(today));
  // Winning levels is the backbone of the campaign, so it appears every day; the other two rotate.
  s.questIds[0]=(int)CozyQuestKind.LevelsWon;pool.Remove(s.questIds[0]);
  for(int q=1;q<QuestCount;q++){int pick=random.Next(pool.Count);s.questIds[q]=pool[pick];pool.RemoveAt(pick);}
  for(int q=0;q<QuestCount;q++)s.questProgress[q]=0;s.questClaimed=0;s.questDay=today;
 }
 public static CozyQuestKind Kind(int slot){Ensure();return (CozyQuestKind)CampaignProgress.State.questIds[slot];}
 public static int Target(int slot)=>Targets[(int)Kind(slot)];
 public static int Reward(int slot)=>Rewards[(int)Kind(slot)];
 public static int Progress(int slot){Ensure();return Mathf.Min(CampaignProgress.State.questProgress[slot],Target(slot));}
 public static bool Done(int slot)=>Progress(slot)>=Target(slot);
 public static bool Claimed(int slot){Ensure();return (CampaignProgress.State.questClaimed&(1<<slot))!=0;}
 public static bool BonusClaimed{get{Ensure();return (CampaignProgress.State.questClaimed&BonusBit)!=0;}}
 public static int DoneCount{get{int n=0;for(int i=0;i<QuestCount;i++)if(Done(i))n++;return n;}}
 public static bool AllClaimed{get{for(int i=0;i<QuestCount;i++)if(!Claimed(i))return false;return true;}}
 public static bool AnyClaimable{get{for(int i=0;i<QuestCount;i++)if(Done(i)&&!Claimed(i))return true;return AllClaimed&&!BonusClaimed;}}
 public static string Describe(int slot){int target=Target(slot);switch(Kind(slot)){
  case CozyQuestKind.Merges:return CozyLocalization.Format("{0} birleştirme yap",target);
  case CozyQuestKind.BigCombos:return CozyLocalization.Format("{0} kez ×3 kombo yap",target);
  case CozyQuestKind.LevelsWon:return CozyLocalization.Format("{0} bölüm kazan",target);
  case CozyQuestKind.Cups:return CozyLocalization.Format("{0} kupa topla",target);
  case CozyQuestKind.Turbo:return CozyLocalization.Format("{0} turbo atış yap",target);
  case CozyQuestKind.HighCats:return CozyLocalization.Format("{0} kez 4. seviye kedi oluştur",target);
  default:return CozyLocalization.Format("Toplam {0} puan kazan",target);}}
 // Progress is kept in memory during play and persisted with the level result (or on background).
 public static void Add(CozyQuestKind kind,int amount){if(amount<=0)return;Ensure();var s=CampaignProgress.State;for(int q=0;q<QuestCount;q++)if(s.questIds[q]==(int)kind)s.questProgress[q]=Mathf.Min(s.questProgress[q]+amount,Targets[(int)kind]);}
 public static void RecordMerge(int combo,int resultLevel){Add(CozyQuestKind.Merges,1);if(combo==3)Add(CozyQuestKind.BigCombos,1);if(resultLevel>=4)Add(CozyQuestKind.HighCats,1);var s=CampaignProgress.State;s.lifetimeMerges++;s.bestCombo=Mathf.Max(s.bestCombo,combo);}
 public static void RecordFinish(bool win,int cups,int score){Add(CozyQuestKind.Score,score);if(!win)return;Add(CozyQuestKind.LevelsWon,1);Add(CozyQuestKind.Cups,cups);}
 public static bool Claim(int slot){if(slot<0||slot>=QuestCount||!Done(slot)||Claimed(slot))return false;var s=CampaignProgress.State;int reward=Reward(slot);s.questClaimed|=1<<slot;s.coins+=reward;if(CampaignProgress.Save())return true;s.questClaimed&=~(1<<slot);s.coins-=reward;return false;}
 public static bool ClaimBonus(){if(!AllClaimed||BonusClaimed)return false;var s=CampaignProgress.State;s.questClaimed|=BonusBit;s.coins+=AllDoneCoins;s.extraShots++;if(CampaignProgress.Save())return true;s.questClaimed&=~BonusBit;s.coins-=AllDoneCoins;s.extraShots--;return false;}
 // Level of the day: a completed level that still misses cups when possible, fixed for the whole day.
 public static int ChallengeLevel{get{var s=CampaignProgress.State;string today=Today;if(s.challengeDay==today)return Mathf.Clamp(s.challengeLevel,0,399);var open=new List<int>();var done=new List<int>();int unlocked=Mathf.Clamp(s.highestUnlocked,1,400);for(int i=0;i<unlocked;i++){if(s.stars[i]<=0)continue;done.Add(i);if(s.stars[i]<3)open.Add(i);}var pool=open.Count>0?open:done;s.challengeLevel=pool.Count>0?pool[new System.Random(Seed(today)^0x5bd1).Next(pool.Count)]:0;s.challengeDay=today;CampaignProgress.Save();return s.challengeLevel;}}
 public static bool ChallengeAvailable=>CampaignProgress.State.challengeClaimedDay!=Today;
 public static bool ChallengeActive;
 public static void StartChallenge(){GameManager.SelectedLevel=ChallengeLevel;ChallengeActive=true;CozySceneTransition.Load("Game");}
 // Returns the bonus actually granted so the result screen can include it in the coin count.
 public static int ClaimChallenge(int level,bool win){if(!win||!ChallengeActive||level!=ChallengeLevel||!ChallengeAvailable)return 0;var s=CampaignProgress.State;s.challengeClaimedDay=Today;s.coins+=ChallengeCoins;ChallengeActive=false;return ChallengeCoins;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){ChallengeActive=false;}
}
}
