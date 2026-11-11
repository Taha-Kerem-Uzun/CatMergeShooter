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
// Play-mode regression for the hybrid monetization layer, using the Editor mock ads and mock store.
// Run: Unity.exe -projectPath . -executeMethod MonetizationChecks.Run (opens the Editor, exits with 0/1).
public static class MonetizationChecks {
 const string Key="MonetizationChecks";static string real;static readonly List<string> failures=new List<string>();static int passed;
 class Sink:IAnalyticsSink {public readonly List<string> events=new List<string>();public void Track(string e,IReadOnlyDictionary<string,object> p){events.Add(e+(p.TryGetValue("placement",out var pl)?":"+pl:"")+(p.TryGetValue("type",out var t)?":"+t+"/"+p["source"]:""));}}
 static readonly Sink sink=new Sink();
 public static void Run(){var assembly=typeof(Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);var instance=singleton.GetProperty("instance",BindingFlags.Public|BindingFlags.Static).GetValue(null);var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizes.GetMethod("GetGroup").Invoke(instance,new[]{Enum.Parse(groupType,"Standalone")});var sizeType=assembly.GetType("UnityEditor.GameViewSizeType");var gameSize=assembly.GetType("UnityEditor.GameViewSize");var constructor=gameSize.GetConstructor(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{sizeType,typeof(int),typeof(int),typeof(string)},null);var size=constructor.Invoke(new[]{Enum.Parse(sizeType,"FixedResolution"),(object)720,1280,"Cozy 720x1280"});group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,count-1);view.Focus();
  SessionState.SetBool(Key,true);SessionState.SetBool("PhysicsTestsPassed",false);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool(Key,false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Checks;new GameObject("Monetization Checks").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool(Key,false);if(real!=null)CampaignProgress.UseStorage(real);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)&&failures.Count==0?0:1);}};}
 static void Check(bool ok,string name){if(ok)passed++;else failures.Add(name);Debug.Log((ok?"[PASS] ":"[FAIL] ")+name);}
 static bool Saw(string e)=>sink.events.Contains(e);
 static IEnumerator Wait(float s){float until=Time.realtimeSinceStartup+s;while(Time.realtimeSinceStartup<until)yield return null;}
 static IEnumerator Until(Func<bool> condition,float s){float until=Time.realtimeSinceStartup+s;while(!condition()&&Time.realtimeSinceStartup<until)yield return null;}
 static IEnumerator Snap(string name){for(int i=0;i<10;i++)yield return null;Directory.CreateDirectory("Documentation/Monetization");ScreenCapture.CaptureScreenshot(Path.GetFullPath("Documentation/Monetization/"+name+".png"));for(int i=0;i<8;i++)yield return null;}
 static IEnumerator Checks(){
  real=CampaignProgress.StorageRoot;string storage=Path.GetFullPath("CommerceReports/MonetizationSave-"+DateTime.UtcNow.Ticks);Directory.CreateDirectory(storage);CampaignProgress.UseStorage(storage);AnalyticsService.AddSink(sink);var cfg=MonetizationConfig.Current;
  // --- Config & policy ---
  Check(!cfg.bannerEnabled&&cfg.interstitialFirstGamesWithout==3&&cfg.interstitialMinSeconds==90&&cfg.interstitialMinGamesBetween==2,"Config: banner off and interstitial numbers from config");
  Check(!InterstitialPolicy.Allowed(cfg,false,false,3,5,999,false)&&InterstitialPolicy.Allowed(cfg,false,false,4,2,90,false)&&!InterstitialPolicy.Allowed(cfg,false,false,9,1,999,false)&&!InterstitialPolicy.Allowed(cfg,false,false,9,5,89,false)&&!InterstitialPolicy.Allowed(cfg,false,false,9,5,999,true)&&!InterstitialPolicy.Allowed(cfg,true,false,9,5,999,false),"Interstitial policy: first 3 games, 2 games, 90 s, rewarded skip, remove-ads");
  Check(CozyAds.Live.Service is MockAdsService,"Editor uses MockAdsService");
  yield return Until(()=>CozyAds.Live.IsRewardedReady(),5);Check(CozyAds.Live.IsRewardedReady(),"Mock rewarded becomes ready after consent");
  // --- Game ---
  var s=CampaignProgress.State;s.aimHelpers=1;s.bombs=0;s.coins=0;
  GameManager.SelectedLevel=0;SceneManager.LoadScene("Game");yield return null;yield return null;var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;yield return Until(()=>game.State==GameState.ReadyToAim,5);
  Check(Saw("game_start"),"game_start event");
  yield return Until(()=>CozyAds.Live.IsRewardedReady(),5);yield return Snap("01-PowerupBar");
  // Shake from inventory.
  int shots=game.Shots;Check(CozyHelpers.Use(game,CozyHelper.Shake)&&s.aimHelpers==0&&game.State!=GameState.ReadyToAim,"Shake: inventory use starts a physics resolve");yield return Until(()=>game.State==GameState.ReadyToAim,10);Check(game.State==GameState.ReadyToAim&&game.Shots==shots,"Shake: back to aiming, no shot spent");Check(Saw("powerup_used:shake/inventory"),"powerup_used shake/inventory event");
  // Bomb from a rewarded video (mock card visible for 2 s).
  yield return Until(()=>CozyAds.Live.IsRewardedReady(),5);bool adDone=false,adOk=false;Check(CozyHelpers.CanUseWithAd(game,CozyHelper.Bomb),"Bomb: ad option available with empty inventory");CozyHelpers.UseWithAd(game,CozyHelper.Bomb,ok=>{adDone=true;adOk=ok;});yield return Wait(.8f);yield return Snap("02-MockRewardedAd");Check(Time.timeScale==0&&CozyAds.Live.Busy,"Game paused while ad is open");yield return Until(()=>adDone,6);
  Check(adOk&&game.physicsGame.BombArmed&&Time.timeScale>0,"Bomb: rewarded video arms the bomb and resumes time");Check(Saw("ad_rewarded_start:powerup_bomb")&&Saw("ad_rewarded_complete:powerup_bomb"),"ad_rewarded_start/complete events with placement");
  int cats=game.physicsGame.World.Cats.Count;Check(game.physicsGame.TryBomb(game.physicsGame.World.Cats[0])&&game.physicsGame.World.Cats.Count==cats-1&&!game.physicsGame.BombArmed,"Bomb removes the chosen cat");Check(Saw("powerup_used:bomb/ad"),"powerup_used bomb/ad event");
  Check(!CozyHelpers.CanUseWithAd(game,CozyHelper.Bomb),"Bomb: ad use capped per game");Check(CozyAds.Live.RewardedThisGame,"Rewarded flag set for interstitial skip");
  // Continue after danger: offer, clear lowest cats via video, resume.
  var offer=typeof(PhysicsGameController).GetMethod("OfferLastChance",BindingFlags.NonPublic|BindingFlags.Instance);var resettle=(Action)typeof(PhysicsGameController).GetMethod("ResettleAfterClear",BindingFlags.NonPublic|BindingFlags.Instance).CreateDelegate(typeof(Action),game.physicsGame);
  offer.Invoke(game.physicsGame,new object[]{resettle,"SETTLED_BOARD_CROSSED_DANGER_LINE"});Check(game.State==GameState.LastChance&&game.physicsGame.LastChanceClearsCats,"Danger loss opens the continue offer");yield return Wait(.6f);yield return Snap("03-ContinueDanger");
  // Mock ads need ~0.5 s to reload after the previous video.
  yield return Until(()=>CozyAds.Live.IsRewardedReady(),5);cats=game.physicsGame.World.Cats.Count;bool continued=false;CozyAds.Live.ShowRewarded("continue",()=>{continued=game.physicsGame.ContinueWithVideo();});yield return Until(()=>continued,6);
  Check(continued&&game.physicsGame.World.Cats.Count==cats-Mathf.Min(cfg.continueClearCats,cats),"Video continue clears the lowest cats");Check(Saw("continue_used"),"continue_used event");yield return Until(()=>game.State==GameState.ReadyToAim,10);Check(game.State==GameState.ReadyToAim,"Game resumes after continue");Check(game.physicsGame.ContinueVideoUsed,"Ad continue limited to once per game");
  // Lose properly: decline the next offer.
  typeof(GameManager).GetProperty("Shots").SetValue(game,0);offer.Invoke(game.physicsGame,new object[]{null,"OutOfShots"});game.physicsGame.DeclineContinue();Check(game.State==GameState.Lost&&game.FailureReason=="OutOfShots","'No, finish' ends the game");Check(Saw("game_over"),"game_over event");
  Check(s.gamesFinished==1&&!CozyAds.Live.InterstitialAllowed,"No interstitial in the first games / after a rewarded round");
  // --- IAP with the mock store ---
  int bombs=s.bombs,shakesBefore=s.aimHelpers;string msg=null;IAPService.Purchase(cfg.productPowerupSmall,m=>msg=m);IAPService.Purchase(cfg.productPowerupSmall,m=>msg=m);
  Check(s.bombs==bombs+2*cfg.powerupSmallEach&&s.aimHelpers==shakesBefore+2*cfg.powerupSmallEach,"Consumable powerup pack grants every purchase");Check(Saw("iap_purchase"),"iap_purchase event");
  IAPService.Purchase(cfg.productRemoveAds,m=>msg=m);Check(s.noAds&&!CozyAds.Live.InterstitialAllowed,"remove_ads disables interstitials");
  int beforeStarter=s.bombs;IAPService.Purchase(cfg.productStarterPack,m=>msg=m);int afterStarter=s.bombs;IAPService.Restore(m=>msg=m);
  Check(afterStarter==beforeStarter+cfg.starterPowerupsEach&&s.bombs==afterStarter&&CozyCosmetics.Owned(cfg.starterSkinCosmetic),"Starter pack grants once, restore does not duplicate, skin owned");
  CampaignProgress.UseStorage(storage);Check(CampaignProgress.State.noAds&&CampaignProgress.State.bombs==afterStarter,"Purchases and inventory persist across reload");
  // --- Daily ---
  Check(CozyAdRules.GrantDaily()&&CozyAdRules.CanDailyAdBonus&&CozyAdRules.GrantDailyAdBonus()&&!CozyAdRules.CanDailyAdBonus,"Free daily gift, then one ad bonus");
  // --- Shop screenshot ---
  SceneManager.LoadScene("MainMenu");yield return Wait(2f);var front=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();if(front){front.ShowHub(1);yield return Wait(.6f);yield return Snap("04-Shop");}
  Debug.Log($"MonetizationChecks: {passed} passed, {failures.Count} failed"+(failures.Count>0?" -> "+string.Join(" | ",failures):""));
  CampaignProgress.UseStorage(real);if(failures.Count>0)throw new Exception("Monetization checks failed: "+string.Join(" | ",failures));
 }
}
