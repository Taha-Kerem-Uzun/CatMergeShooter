using System;
using UnityEngine;
namespace CatMerge {
// The only ads entry point for game code. Picks the provider from MonetizationConfig, waits for privacy
// consent, pauses the game while an ad is open, reports analytics and enforces the interstitial policy.
// A failed or missing ad always calls the failure/continue callback, so gameplay can never get stuck.
public class CozyAds:MonoBehaviour {
 static CozyAds live;public static CozyAds Live{get{if(!live){var go=new GameObject("Cozy Ads");live=go.AddComponent<CozyAds>();}return live;}}
 IAdsService service;MonetizationConfig config;float pauseScale=1,lastInterstitial=-100000;bool started;
 public IAdsService Service=>service;
 public bool Busy{get;private set;}
 public bool RewardedThisGame{get;private set;}
 public bool RewardReady=>IsRewardedReady();
 public bool IsRewardedReady()=>!Busy&&started&&service!=null&&service.IsRewardedReady();
 public string Status=>service==null?"Reklam hazırlanıyor…":started?service.Status:"Gizlilik onayı bekleniyor…";
 public bool TestMode=>config!=null&&(config.testAds||service is MockAdsService);
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){live=null;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Boot(){_=Live;}
 void Awake(){if(live&&live!=this){Destroy(gameObject);return;}live=this;DontDestroyOnLoad(gameObject);config=MonetizationConfig.Current;service=CreateService();
  // No SDK is initialized before consent (and ATT on iOS) has been gathered.
  CozyPrivacy.Gather(this,config,_=>{service.Initialize(config);started=true;});}
 IAdsService CreateService(){
  if(Application.isEditor&&config.useMockAdsInEditor)return new MockAdsService(this);
  switch((config.adProvider??"").ToLowerInvariant()){
   case "mock":return new MockAdsService(this);
   case "max":
#if CATMERGE_MAX
    if(!config.childDirected)return new MaxAdsService(this);
    Debug.LogWarning("MAX is not used for child-directed traffic; falling back to AdMob.");
#else
    Debug.LogWarning("adProvider is \"max\" but the CATMERGE_MAX define / MAX plugin is missing; using AdMob.");
#endif
    return new AdMobAdsService(this);
   default:return new AdMobAdsService(this);
  }
 }
 void Begin(){Busy=true;pauseScale=Time.timeScale;Time.timeScale=0;AudioListener.pause=true;}
 void End(){if(!Busy)return;Busy=false;Time.timeScale=pauseScale;AudioListener.pause=false;}
 // Call when a rewarded button becomes visible, for funnel analytics.
 public void Offer(string placement){AnalyticsService.RewardedOffer(placement);}
 // Returns false (and calls onFailed) when no ad is ready.
 public bool ShowRewarded(string placement,Action onReward,Action onFailed=null){
  if(!IsRewardedReady()){onFailed?.Invoke();return false;}
  AnalyticsService.RewardedStart(placement);Begin();bool finished=false;
  try{service.ShowRewarded(placement,()=>{if(finished)return;finished=true;End();RewardedThisGame=true;AnalyticsService.RewardedComplete(placement);onReward?.Invoke();},()=>{if(finished)return;finished=true;End();onFailed?.Invoke();});}
  catch(Exception ex){Debug.LogWarning("Rewarded ad failed: "+ex.GetType().Name);if(!finished){finished=true;End();onFailed?.Invoke();}}
  return true;
 }
 // Interstitials are only requested here, when leaving a result screen, never during play.
 public void ShowInterstitial(string placement,Action onClosed=null){
  if(Busy||service==null||!started||!service.IsInterstitialReady()){onClosed?.Invoke();return;}
  AnalyticsService.InterstitialShow(placement);Begin();bool finished=false;var s=CampaignProgress.State;lastInterstitial=Time.realtimeSinceStartup;s.gamesSinceAd=0;CampaignProgress.Save();
  try{service.ShowInterstitial(placement,()=>{if(finished)return;finished=true;End();onClosed?.Invoke();});}
  catch(Exception ex){Debug.LogWarning("Interstitial failed: "+ex.GetType().Name);if(!finished){finished=true;End();onClosed?.Invoke();}}
 }
 public bool InterstitialAllowed{get{var s=CampaignProgress.State;return InterstitialPolicy.Allowed(config,s.noAds,Busy,s.gamesFinished,s.gamesSinceAd,Time.realtimeSinceStartup-lastInterstitial,RewardedThisGame);}}
 // Result screen -> menu / next level / retry. Shows an interstitial only when the policy allows.
 public void BetweenGames(string placement,Action proceed){if(!InterstitialAllowed){proceed?.Invoke();return;}ShowInterstitial(placement,proceed);}
 public void RecordGameStart(){RewardedThisGame=false;}
 public void RecordGameEnd(){var s=CampaignProgress.State;s.gamesFinished++;s.gamesSinceAd++;CampaignProgress.Save();}
 public void Privacy(){if(!Busy)CozyPrivacy.ShowPrivacyOptions(null);}
}
}
