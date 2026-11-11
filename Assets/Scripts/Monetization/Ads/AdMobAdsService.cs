using System;
using GoogleMobileAds.Api;
using UnityEngine;
namespace CatMerge {
// Google Mobile Ads (AdMob) 11.x, already installed. Consent is gathered by CozyPrivacy before Initialize.
public class AdMobAdsService:IAdsService {
 readonly MonoBehaviour host;MonetizationConfig config;RewardedAd rewarded;InterstitialAd interstitial;bool initialized;
 public AdMobAdsService(MonoBehaviour host){this.host=host;}
 public string Name=>"AdMob";
 public string Status{get;private set;}="Reklam hazırlanıyor…";
 public void Initialize(MonetizationConfig cfg){
  if(initialized)return;initialized=true;config=cfg;MobileAds.RaiseAdEventsOnUnityMainThread=true;
  // Child-directed / under-age tags must be set before the first request.
  var request=new RequestConfiguration();
  if(cfg.childDirected)request.TagForChildDirectedTreatment=TagForChildDirectedTreatment.True;
  if(cfg.underAgeOfConsent)request.TagForUnderAgeOfConsent=TagForUnderAgeOfConsent.True;
  if(cfg.childDirected||cfg.underAgeOfConsent)request.MaxAdContentRating=MaxAdContentRating.G;
  MobileAds.SetRequestConfiguration(request);
  MobileAds.Initialize(_=>{LoadRewarded();LoadInterstitial();});
 }
 string RewardedId=>config.testAds?(config.IsIos?"ca-app-pub-3940256099942544/1712485313":"ca-app-pub-3940256099942544/5224354917"):config.AdmobRewarded;
 string InterstitialId=>config.testAds?(config.IsIos?"ca-app-pub-3940256099942544/4411468910":"ca-app-pub-3940256099942544/1033173712"):config.AdmobInterstitial;
 void LoadRewarded(){rewarded?.Destroy();rewarded=null;if(string.IsNullOrWhiteSpace(RewardedId))return;RewardedAd.Load(RewardedId,new AdRequest(),(ad,error)=>{if(error!=null||ad==null){Status="Reklam yok. Biraz sonra tekrar dene.";Retry(LoadRewarded,30);return;}rewarded=ad;Status=config.testAds?"Test reklamı hazır":"Reklam hazır";});}
 void LoadInterstitial(){interstitial?.Destroy();interstitial=null;if(CampaignProgress.State.noAds||string.IsNullOrWhiteSpace(InterstitialId))return;InterstitialAd.Load(InterstitialId,new AdRequest(),(ad,error)=>{if(error!=null||ad==null){Retry(LoadInterstitial,45);return;}interstitial=ad;});}
 void Retry(Action load,float seconds){if(host)host.StartCoroutine(After(seconds,load));}
 static System.Collections.IEnumerator After(float seconds,Action action){yield return new WaitForSecondsRealtime(seconds);action();}
 public bool IsRewardedReady()=>rewarded!=null&&rewarded.CanShowAd();
 public bool IsInterstitialReady()=>interstitial!=null&&interstitial.CanShowAd();
 public void ShowRewarded(string placement,Action onReward,Action onFailed){
  if(!IsRewardedReady()){onFailed?.Invoke();return;}var ad=rewarded;rewarded=null;bool earned=false,closed=false;
  void Close(){if(closed)return;closed=true;ad.Destroy();LoadRewarded();if(earned)onReward?.Invoke();else onFailed?.Invoke();}
  ad.OnAdFullScreenContentClosed+=Close;ad.OnAdFullScreenContentFailed+=_=>Close();
  try{ad.Show(_=>earned=true);}catch(Exception ex){Debug.LogWarning("Rewarded show failed: "+ex.GetType().Name);Close();}
 }
 public void ShowInterstitial(string placement,Action onClosed){
  if(!IsInterstitialReady()){onClosed?.Invoke();return;}var ad=interstitial;interstitial=null;bool closed=false;
  void Close(){if(closed)return;closed=true;ad.Destroy();LoadInterstitial();onClosed?.Invoke();}
  ad.OnAdFullScreenContentClosed+=Close;ad.OnAdFullScreenContentFailed+=_=>Close();
  try{ad.Show();}catch(Exception ex){Debug.LogWarning("Interstitial show failed: "+ex.GetType().Name);Close();}
 }
}
}
