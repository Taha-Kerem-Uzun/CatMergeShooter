using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace CatMerge {
// Weekly tournament (asynchronous competition). Every player gets the same level for the week; the cat
// queue comes from the level seed, so everyone sees the same cats. Only the best score counts.
// Powerups and continues are disabled during a tournament run so purchases never buy rank.
// Each day the player gets a few free entries, plus a limited number from rewarded videos.
public static class CozyTournament {
 // Weeks start on Monday 00:00 UTC.
 public static readonly DateTime Epoch=new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc);
 public static Func<DateTime> Clock=()=>DateTime.UtcNow;
 public const int PoolFirst=5,PoolLast=25; // Level indices the weekly level is picked from (levels 6–26).
 public static readonly int[] TierPercent={1,10,25,50,100};
 public static readonly string[] TierNames={"Elmas Pati","Altın Pati","Gümüş Pati","Bronz Pati","Katılım"};
 public static readonly int[] TierCoins={1500,800,400,200,80};
 public static readonly int[] TierPowerups={3,2,1,0,0};
 static MonetizationConfig Config=>MonetizationConfig.Current;
 public static int WeekIndex(DateTime utc)=>(int)Math.Floor((utc-Epoch).TotalDays/7.0);
 public static string WeekId(int index)=>"W"+index;
 public static string CurrentWeek=>WeekId(WeekIndex(Clock()));
 public static TimeSpan TimeLeft{get{var now=Clock();return Epoch.AddDays((WeekIndex(now)+1)*7.0)-now;}}
 public static string Today=>Clock().ToString("yyyy-MM-dd");
 public static int LevelFor(string weekId){var r=new System.Random(MockLeaderboardService.Seed(weekId)^0x2f6b);return PoolFirst+r.Next(PoolLast-PoolFirst+1);}
 public static int Level=>LevelFor(CurrentWeek);
 public static bool Enabled=>Config.tournamentEnabled;
 public static bool Unlocked=>Enabled&&CampaignProgress.State.highestUnlocked>=Config.tournamentUnlockLevel;
 public static bool Active{get;private set;}
 public static bool ShowPanelOnMenu; // Set when a result screen sends the player to the leaderboard.
 public static int LastSubmitted{get;private set;}
 public static bool LastWasBest{get;private set;}
 // Score scale used by the mock leaderboard; replace with real data once a backend exists.
 public static Func<int,int> ScoreScale=level=>{var lm=UnityEngine.Object.FindAnyObjectByType<LevelManager>();if(lm&&level>=0&&level<lm.Count){var p=lm.Get(level).physicsPuzzle;if(p!=null&&p.parScore>0)return p.parScore*2;}return 3000;};
 static ILeaderboardService service;
 public static ILeaderboardService Service{get{if(service==null)service=MonetizationConfig.IsPlaceholder(Config.tournamentServerUrl)||string.IsNullOrWhiteSpace(Config.tournamentServerUrl)?(ILeaderboardService)new MockLeaderboardService(l=>ScoreScale(l)):new HttpLeaderboardService(Config.tournamentServerUrl);return service;}set=>service=value;}

 public static void Ensure(){
  var s=CampaignProgress.State;string week=CurrentWeek;
  if(s.tournamentWeek!=week){if(!string.IsNullOrEmpty(s.tournamentWeek)&&s.tournamentBest>0){s.lastTournamentWeek=s.tournamentWeek;s.lastTournamentBest=s.tournamentBest;}s.tournamentWeek=week;s.tournamentBest=0;s.tournamentPlays=0;}
  string today=Today;if(s.ticketDay!=today){s.ticketDay=today;s.ticketsUsed=0;s.adTicketsUsed=0;}
  if(string.IsNullOrEmpty(s.playerId))s.playerId=Guid.NewGuid().ToString("N");
  if(string.IsNullOrEmpty(s.playerName))s.playerName="Kedisever"+new System.Random(MockLeaderboardService.Seed(s.playerId)).Next(1000,10000);
 }
 public static int Best{get{Ensure();return CampaignProgress.State.tournamentBest;}}
 public static int TicketsLeft{get{Ensure();var s=CampaignProgress.State;return Mathf.Max(0,Config.tournamentFreeAttemptsPerDay+s.adTicketsUsed-s.ticketsUsed);}}
 public static int AdTicketsLeft{get{Ensure();return Mathf.Max(0,Config.tournamentAdAttemptsPerDay-CampaignProgress.State.adTicketsUsed);}}
 public static bool CanPlay=>Unlocked&&TicketsLeft>0;
 public static bool CanWatchForTicket=>Unlocked&&TicketsLeft<1&&AdTicketsLeft>0&&CozyAds.Live.IsRewardedReady();

 public static bool WatchForTicket(Action<bool> done){
  if(!CanWatchForTicket){done?.Invoke(false);return false;}
  return CozyAds.Live.ShowRewarded("tournament_ticket",()=>{var s=CampaignProgress.State;s.adTicketsUsed++;CampaignProgress.Save();done?.Invoke(true);},()=>done?.Invoke(false));
 }
 // Spends an entry and marks the run as a tournament run. Returns false when no entry is left.
 static bool BeginAttempt(){
  if(!CanPlay)return false;var s=CampaignProgress.State;s.ticketsUsed++;s.tournamentPlays++;
  if(!CampaignProgress.Save()){s.ticketsUsed--;s.tournamentPlays--;return false;}
  Active=true;LastSubmitted=0;LastWasBest=false;GameManager.SelectedLevel=Level;
  AnalyticsService.Track("tournament_start",("week",s.tournamentWeek),("level",Level+1),("attempt",s.tournamentPlays));return true;
 }
 public static bool Start(){if(CozySceneTransition.Busy||!BeginAttempt())return false;CozySceneTransition.Load("Game");return true;}
 // Called by GameManager when a tournament run ends. Keeps the weekly best and sends it to the backend.
 public static void Submit(int score){
  if(!Active)return;Ensure();var s=CampaignProgress.State;LastSubmitted=score;LastWasBest=score>s.tournamentBest;
  if(LastWasBest){s.tournamentBest=score;CampaignProgress.Save();Service.Submit(s.tournamentWeek,Level,s.playerId,s.playerName,score,null);}
  AnalyticsService.Track("tournament_submit",("week",s.tournamentWeek),("score",score),("best",s.tournamentBest));
 }
 // Where a result-screen button goes during a tournament: "retry" spends another entry, anything else
 // leaves the tournament and returns to the menu.
 public static string Route(string scene,bool nextLevel){
  if(!Active)return scene;
  if(scene=="Game"&&!nextLevel){Active=false;if(BeginAttempt())return "Game";}
  if(nextLevel)ShowPanelOnMenu=true;
  Active=false;return "MainMenu";
 }
 public static void Fetch(Action<LeaderboardSnapshot> done){Ensure();var s=CampaignProgress.State;Service.Fetch(s.tournamentWeek,Level,s.playerId,s.tournamentBest,done);}
 public static int Tier(int rank,int total){if(rank<1||total<1)return TierPercent.Length-1;float pct=100f*rank/total;for(int i=0;i<TierPercent.Length;i++)if(pct<=TierPercent[i])return i;return TierPercent.Length-1;}
 public static bool RewardPending{get{Ensure();var s=CampaignProgress.State;return !string.IsNullOrEmpty(s.lastTournamentWeek)&&s.lastTournamentBest>0&&s.tournamentRewardWeek!=s.lastTournamentWeek;}}
 // Looks up last week's final rank and grants that tier's reward once. done(tier, rank, total) or tier -1 on failure.
 public static void ClaimReward(Action<int,int,int> done){
  if(!RewardPending){done?.Invoke(-1,0,0);return;}var s=CampaignProgress.State;string week=s.lastTournamentWeek;
  Service.Fetch(week,LevelFor(week),s.playerId,s.lastTournamentBest,snap=>{
   if(snap==null||s.tournamentRewardWeek==week){done?.Invoke(-1,0,0);return;}
   int tier=Tier(snap.playerRank,snap.total);s.tournamentRewardWeek=week;s.coins+=TierCoins[tier];CozyHelpers.GrantAll(TierPowerups[tier]);
   if(!CampaignProgress.Save()){s.tournamentRewardWeek="";s.coins-=TierCoins[tier];CozyHelpers.GrantAll(-TierPowerups[tier]);done?.Invoke(-1,0,0);return;}
   AnalyticsService.Track("tournament_reward",("week",week),("rank",snap.playerRank),("total",snap.total),("tier",tier));done?.Invoke(tier,snap.playerRank,snap.total);});
 }
 public static string TimeLeftText{get{var t=TimeLeft;return t.TotalHours>=24?CozyLocalization.Format("{0}g {1}s kaldı",(int)t.TotalDays,t.Hours):CozyLocalization.Format("{0}s {1}dk kaldı",(int)t.TotalHours,t.Minutes);}}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){Active=false;service=null;Clock=()=>DateTime.UtcNow;SceneManager.sceneLoaded-=OnScene;SceneManager.sceneLoaded+=OnScene;}
 // Leaving the game scene by any path ends the tournament run.
 static void OnScene(Scene scene,LoadSceneMode mode){if(scene.name!="Game")Active=false;}
}
}
