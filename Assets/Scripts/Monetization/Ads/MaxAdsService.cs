// AppLovin MAX skeleton. The MAX Unity plugin is NOT installed in this project, so this file only
// compiles when the scripting define CATMERGE_MAX is set (Player Settings > Scripting Define Symbols).
// Setup: import the AppLovin MAX Unity plugin, add the SDK key in AppLovin > Integration Manager,
// fill the max* ad units in MonetizationConfig.json, set "adProvider": "max" and add CATMERGE_MAX.
// Verify callback signatures against the installed plugin version before release.
#if CATMERGE_MAX
using System;
using UnityEngine;
namespace CatMerge {
public class MaxAdsService:IAdsService {
 readonly MonoBehaviour host;MonetizationConfig config;bool initialized;
 Action rewardOk,rewardFail;bool earned;Action interstitialClosed;
 public MaxAdsService(MonoBehaviour host){this.host=host;}
 public string Name=>"AppLovin MAX";
 public string Status{get;private set;}="Reklam hazırlanıyor…";
 public void Initialize(MonetizationConfig cfg){
  if(initialized)return;initialized=true;config=cfg;
  // Consent was gathered by CozyPrivacy. AppLovin does not support child-directed traffic:
  // if cfg.childDirected is true, do not use MAX (CozyAds falls back to AdMob).
  MaxSdk.SetHasUserConsent(CozyPrivacy.HasAdsConsent);
  MaxSdk.SetDoNotSell(!CozyPrivacy.HasAdsConsent);
  MaxSdkCallbacks.OnSdkInitializedEvent+=_=>{HookRewarded();HookInterstitial();MaxSdk.LoadRewardedAd(config.MaxRewarded);MaxSdk.LoadInterstitial(config.MaxInterstitial);};
  if(cfg.testAds)MaxSdk.SetVerboseLogging(true);
  MaxSdk.InitializeSdk();
 }
 void HookRewarded(){
  MaxSdkCallbacks.Rewarded.OnAdLoadedEvent+=(id,info)=>Status=config.testAds?"Test reklamı hazır":"Reklam hazır";
  MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent+=(id,error)=>{Status="Reklam yok. Biraz sonra tekrar dene.";Retry(()=>MaxSdk.LoadRewardedAd(config.MaxRewarded),30);};
  MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent+=(id,reward,info)=>earned=true;
  MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent+=(id,error,info)=>FinishRewarded();
  MaxSdkCallbacks.Rewarded.OnAdHiddenEvent+=(id,info)=>FinishRewarded();
 }
 void HookInterstitial(){
  MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent+=(id,error)=>Retry(()=>MaxSdk.LoadInterstitial(config.MaxInterstitial),45);
  MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent+=(id,error,info)=>FinishInterstitial();
  MaxSdkCallbacks.Interstitial.OnAdHiddenEvent+=(id,info)=>FinishInterstitial();
 }
 void FinishRewarded(){var ok=rewardOk;var fail=rewardFail;rewardOk=rewardFail=null;bool got=earned;earned=false;MaxSdk.LoadRewardedAd(config.MaxRewarded);if(got)ok?.Invoke();else fail?.Invoke();}
 void FinishInterstitial(){var done=interstitialClosed;interstitialClosed=null;MaxSdk.LoadInterstitial(config.MaxInterstitial);done?.Invoke();}
 void Retry(Action load,float seconds){if(host)host.StartCoroutine(After(seconds,load));}
 static System.Collections.IEnumerator After(float s,Action a){yield return new WaitForSecondsRealtime(s);a();}
 public bool IsRewardedReady()=>initialized&&!MonetizationConfig.IsPlaceholder(config.MaxRewarded)&&MaxSdk.IsRewardedAdReady(config.MaxRewarded);
 public bool IsInterstitialReady()=>initialized&&!MonetizationConfig.IsPlaceholder(config.MaxInterstitial)&&MaxSdk.IsInterstitialReady(config.MaxInterstitial);
 public void ShowRewarded(string placement,Action onReward,Action onFailed){if(!IsRewardedReady()){onFailed?.Invoke();return;}rewardOk=onReward;rewardFail=onFailed;earned=false;MaxSdk.ShowRewardedAd(config.MaxRewarded,placement);}
 public void ShowInterstitial(string placement,Action onClosed){if(!IsInterstitialReady()){onClosed?.Invoke();return;}interstitialClosed=onClosed;MaxSdk.ShowInterstitial(config.MaxInterstitial,placement);}
}
}
#endif
