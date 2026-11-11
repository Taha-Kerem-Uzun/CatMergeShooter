using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using CatMerge;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
// Play-mode regression for the weekly tournament (mock leaderboard, mock ads).
// Run: Unity.exe -projectPath . -executeMethod TournamentChecks.Run (opens the Editor, exits with 0/1).
public static class TournamentChecks {
 const string Key="TournamentChecks";static string real;static readonly List<string> failures=new List<string>();static int passed;
 class Sink:IAnalyticsSink {public readonly List<string> events=new List<string>();public void Track(string e,IReadOnlyDictionary<string,object> p){events.Add(e);}}
 static readonly Sink sink=new Sink();
 public static void Run(){var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
  SessionState.SetBool(Key,true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool(Key,false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Checks;new GameObject("Tournament Checks").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Key,false);if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)&&failures.Count==0?0:1);}};}
 static void Check(bool ok,string name){if(ok)passed++;else failures.Add(name);Debug.Log((ok?"[PASS] ":"[FAIL] ")+name);}
 static IEnumerator Wait(float s){float until=Time.realtimeSinceStartup+s;while(Time.realtimeSinceStartup<until)yield return null;}
 static IEnumerator Until(Func<bool> condition,float s){float until=Time.realtimeSinceStartup+s;while(!condition()&&Time.realtimeSinceStartup<until)yield return null;}
 static IEnumerator Snap(string name){for(int i=0;i<10;i++)yield return null;Directory.CreateDirectory("Documentation/Tournament");ScreenCapture.CaptureScreenshot(Path.GetFullPath("Documentation/Tournament/"+name+".png"));for(int i=0;i<8;i++)yield return null;}
 static IEnumerator Checks(){
  real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("CommerceReports/TournamentSave-"+DateTime.UtcNow.Ticks);Directory.CreateDirectory(storage);CampaignProgress.UseStorage(storage);AnalyticsService.AddSink(sink);var cfg=MonetizationConfig.Current;
  // --- Pure rules ---
  var e=CozyTournament.Epoch;
  Check(CozyTournament.WeekIndex(e)==0&&CozyTournament.WeekIndex(e.AddDays(6.99))==0&&CozyTournament.WeekIndex(e.AddDays(7))==1,"Weeks start on Monday 00:00 UTC");
  bool poolOk=true;for(int w=0;w<200;w++){int l=CozyTournament.LevelFor(CozyTournament.WeekId(w));if(l<CozyTournament.PoolFirst||l>CozyTournament.PoolLast)poolOk=false;}
  Check(poolOk&&CozyTournament.LevelFor("W100")==CozyTournament.LevelFor("W100"),"Weekly level is deterministic and inside the level pool");
  Check(CozyTournament.Tier(1,1000)==0&&CozyTournament.Tier(100,1000)==1&&CozyTournament.Tier(250,1000)==2&&CozyTournament.Tier(500,1000)==3&&CozyTournament.Tier(900,1000)==4&&CozyTournament.Tier(0,0)==4,"Reward tiers by percentile");
  var mock=new MockLeaderboardService(l=>4000);var a=mock.Rivals("W5",10);var b=mock.Rivals("W5",10);bool same=a.Count==b.Count;for(int i=0;same&&i<a.Count;i++)same=a[i].score==b[i].score&&a[i].name==b[i].name;
  Check(same&&a.Count>=350&&a[0].score>=a[a.Count-1].score,"Mock rivals are deterministic per week and sorted");
  LeaderboardSnapshot snap=null;mock.Fetch("W5",10,"p",a[0].score+10,x=>snap=x);Check(snap!=null&&snap.playerRank==1&&snap.top[0].isPlayer,"Top score ranks first");
  mock.Fetch("W5",10,"p",a[a.Count/2].score+1,x=>snap=x);Check(snap.playerRank>10&&snap.around.Length>0&&Array.Exists(snap.around,r=>r.isPlayer),"Mid score shows the rows around the player");
  mock.Fetch("W5",10,"p",0,x=>snap=x);Check(snap.playerRank==0&&!snap.HasPlayerRank,"No score means no rank");
  // --- Lock & entries ---
  var s=CampaignProgress.State;s.highestUnlocked=1;Check(!CozyTournament.Unlocked&&!CozyTournament.Start(),"Tournament locked before level "+cfg.tournamentUnlockLevel);
  s.highestUnlocked=cfg.tournamentUnlockLevel;s.coins=0;s.bombs=2;s.aimHelpers=2;CozyTournament.Ensure();
  Check(CozyTournament.Unlocked&&CozyTournament.TicketsLeft==cfg.tournamentFreeAttemptsPerDay,"Free entries per day from config");
  Check(!string.IsNullOrEmpty(s.playerId)&&!string.IsNullOrEmpty(s.playerName),"Player id and name created");
  // --- Tournament run ---
  int level=CozyTournament.Level;int unlockedBefore=s.highestUnlocked;
  Check(CozyTournament.Start()&&CozyTournament.Active&&CozyTournament.TicketsLeft==cfg.tournamentFreeAttemptsPerDay-1,"Start spends one entry");Check(sink.events.Contains("tournament_start"),"tournament_start event");
  yield return Until(()=>SceneManager.GetActiveScene().name=="Game",8);yield return null;yield return null;
  var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;yield return Until(()=>game.State==GameState.ReadyToAim,8);
  Check(game.levels.Current.levelNumber==level+1,"Weekly level loads even when it is beyond the player's progress");
  Check(!CozyHelpers.Use(game,CozyHelper.Shake)&&s.aimHelpers==2,"Powerups disabled in tournament");
  Check(!game.physicsGame.CanContinue,"Continues disabled in tournament");
  Check(UnityEngine.Object.FindAnyObjectByType<CozyTournamentHUD>(),"Tournament ribbon shown in game");
  yield return Wait(.5f);yield return Snap("01-TournamentPlay");
  int scoreValue=Mathf.Max(100,CozyTournament.ScoreScale(level));typeof(ScoreManager).GetProperty("Score").SetValue(game.score,scoreValue);
  int bestBefore=s.bestScores[level];game.FinishPhysics(true,"win",2,10);
  Check(s.tournamentBest==scoreValue&&CozyTournament.LastWasBest,"Run score becomes the weekly best");
  Check(s.bestScores[level]==bestBefore&&s.highestUnlocked==unlockedBefore&&s.coins==0&&game.CoinsEarned==0,"Tournament run does not touch campaign progress or coins");
  Check(sink.events.Contains("tournament_submit"),"tournament_submit event");
  yield return Wait(4f);yield return Snap("02-TournamentResult");
  // --- Routing ---
  Check(CozyTournament.Route("Game",true)=="MainMenu"&&!CozyTournament.Active&&CozyTournament.ShowPanelOnMenu,"'Next' leaves the tournament and opens the leaderboard on the menu");CozyTournament.ShowPanelOnMenu=false;
  // Re-activate through a retry: Route needs Active, so start through BeginAttempt via reflection.
  typeof(CozyTournament).GetMethod("BeginAttempt",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);int left=CozyTournament.TicketsLeft;
  Check(CozyTournament.Route("Game",false)=="Game"&&CozyTournament.Active&&CozyTournament.TicketsLeft==left-1,"Retry spends another entry");
  Check(CozyTournament.Route("Game",false)=="MainMenu"&&!CozyTournament.Active&&CozyTournament.TicketsLeft==0,"Retry without entries returns to menu");
  CozyTournament.Submit(1);Check(s.tournamentBest==scoreValue,"Submit outside a run is ignored");
  // --- Ad entry ---
  yield return Until(()=>CozyAds.Live.IsRewardedReady(),5);Check(CozyTournament.CanWatchForTicket,"Ad entry offered when free entries are used up");
  bool adDone=false,adOk=false;CozyTournament.WatchForTicket(ok=>{adDone=true;adOk=ok;});yield return Until(()=>adDone,6);
  Check(adOk&&CozyTournament.TicketsLeft==1&&s.adTicketsUsed==1,"Rewarded video grants one entry");
  // --- Day and week rollover ---
  var now=DateTime.UtcNow;string week=s.tournamentWeek;
  CozyTournament.Clock=()=>now.AddDays(1);CozyTournament.Ensure();Check(s.ticketsUsed==0&&s.adTicketsUsed==0,"Entries reset on a new day");
  CozyTournament.Clock=()=>now.AddDays(7);CozyTournament.Ensure();
  Check(s.lastTournamentWeek==week&&s.lastTournamentBest==scoreValue&&s.tournamentBest==0&&CozyTournament.RewardPending,"New week archives last week's best and resets");
  int coins=s.coins,bombs=s.bombs;int gotTier=-2,gotRank=0;CozyTournament.ClaimReward((t,r,n)=>{gotTier=t;gotRank=r;});
  Check(gotTier>=0&&gotRank>0&&s.coins==coins+CozyTournament.TierCoins[gotTier]&&s.bombs==bombs+CozyTournament.TierPowerups[gotTier]&&!CozyTournament.RewardPending,"Last week's reward granted by final rank");
  int again=-2;CozyTournament.ClaimReward((t,r,n)=>again=t);Check(again==-1&&s.coins==coins+CozyTournament.TierCoins[gotTier],"Reward is granted only once");Check(sink.events.Contains("tournament_reward"),"tournament_reward event");
  CampaignProgress.UseStorage(storage);Check(CampaignProgress.State.tournamentRewardWeek==week&&CampaignProgress.State.lastTournamentBest==scoreValue,"Tournament state persists across reload");
  // --- Menu panel screenshot ---
  CozyTournament.Clock=()=>DateTime.UtcNow;s=CampaignProgress.State;s.tournamentWeek="";CozyTournament.Ensure();s.tournamentBest=Mathf.RoundToInt(scoreValue*.9f);s.ticketsUsed=1;s.highestUnlocked=Mathf.Max(s.highestUnlocked,cfg.tournamentUnlockLevel);s.lastTournamentWeek=CozyTournament.WeekId(CozyTournament.WeekIndex(DateTime.UtcNow)-1);s.lastTournamentBest=scoreValue;s.tournamentRewardWeek="";CampaignProgress.Save();
  SceneManager.LoadScene("MainMenu");yield return Wait(2f);var front=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();
  Check(front&&GameObject.Find("Weekly Tournament"),"Tournament button on the cat road");yield return Snap("03-HubButton");
  if(front){front.OpenTournament();yield return Wait(.6f);}
  Check(GameObject.Find("Tournament Panel")&&GameObject.Find("Rank 1"),"Tournament panel lists the leaderboard");yield return Snap("04-TournamentPanel");
  Debug.Log($"TournamentChecks: {passed} passed, {failures.Count} failed"+(failures.Count>0?" -> "+string.Join(" | ",failures):""));
  CampaignProgress.UseStorage(real);if(failures.Count>0)throw new Exception("Tournament checks failed: "+string.Join(" | ",failures));
 }
}
