using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
namespace CatMerge {
public class CozyAds:MonoBehaviour {
 static CozyAds live;public static CozyAds Live{get{if(!live){var go=new GameObject("Cozy Ads");live=go.AddComponent<CozyAds>();}return live;}}
 public bool Busy{get;private set;}public bool RewardReady=>!Busy&&rewarded!=null&&rewarded.CanShowAd();public string Status{get;private set;}="Reklam hazırlanıyor…";public bool TestMode=>settings.testAds;
 CozyCommerceSettings settings;RewardedAd rewarded;InterstitialAd interstitial;int completed;float lastAd=-10000,lastReward=-10000,pauseScale=1;bool initialized;Action afterAd;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){live=null;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Boot(){_ = Live;}
 void Awake(){if(live&&live!=this){Destroy(gameObject);return;}live=this;DontDestroyOnLoad(gameObject);settings=CozyCommerceSettings.Load();MobileAds.RaiseAdEventsOnUnityMainThread=true;if(Application.isEditor){InitializeAds();return;}ConsentInformation.Update(new ConsentRequestParameters(),error=>{if(error!=null){Status="Gizlilik seçimi hazırlanamadı.";if(ConsentInformation.CanRequestAds())InitializeAds();return;}ConsentForm.LoadAndShowConsentFormIfRequired(formError=>{if(ConsentInformation.CanRequestAds())InitializeAds();else Status="Reklam şu anda kullanılamıyor.";});});}
 void InitializeAds(){if(initialized)return;initialized=true;MobileAds.Initialize(_=>{LoadReward();LoadInterstitial();});}
 AdRequest Request()=>new AdRequest();
 void LoadReward(){if(rewarded!=null){rewarded.Destroy();rewarded=null;}string id=settings.testAds?"ca-app-pub-3940256099942544/5224354917":settings.rewardedAndroid;if(string.IsNullOrWhiteSpace(id))return;RewardedAd.Load(id,Request(),(ad,error)=>{if(error!=null||ad==null){Status="Reklam yok. Biraz sonra tekrar dene.";Invoke(nameof(LoadReward),30);return;}rewarded=ad;Status=settings.testAds?"Test reklamı hazır":"Reklam hazır";});}
 void LoadInterstitial(){if(interstitial!=null){interstitial.Destroy();interstitial=null;}if(CampaignProgress.State.noAds)return;string id=settings.testAds?"ca-app-pub-3940256099942544/1033173712":settings.interstitialAndroid;if(string.IsNullOrWhiteSpace(id))return;InterstitialAd.Load(id,Request(),(ad,error)=>{if(error!=null||ad==null){Invoke(nameof(LoadInterstitial),45);return;}interstitial=ad;});}
 void Begin(Action closed){Busy=true;pauseScale=Time.timeScale;Time.timeScale=0;afterAd=closed;}
 void Finish(){if(!Busy)return;Busy=false;Time.timeScale=pauseScale;var callback=afterAd;afterAd=null;callback?.Invoke();}
 public bool ShowReward(Action grant,Action closed=null){if(!RewardReady)return false;var ad=rewarded;rewarded=null;bool rewardedOnce=false;Begin(()=>{ad.Destroy();LoadReward();closed?.Invoke();});ad.OnAdFullScreenContentClosed+=Finish;ad.OnAdFullScreenContentFailed+=error=>Finish();try{ad.Show(reward=>{if(rewardedOnce)return;rewardedOnce=true;lastReward=Time.realtimeSinceStartup;grant?.Invoke();});return true;}catch(Exception){Finish();return false;}}
 public void RecordCompletion(){completed++;}
 // Early-funnel protection: no interstitials until the player has unlocked this level.
 // D1 retention in casual puzzle games is far more valuable than the first few ad impressions.
 public const int FirstInterstitialLevel=12;
 public void BetweenLevels(Action proceed){float now=Time.realtimeSinceStartup;if(CampaignProgress.State.highestUnlocked<FirstInterstitialLevel||!CozyAdRules.Interstitial(CampaignProgress.State.noAds,Busy,completed,now,now-lastAd,now-lastReward)||interstitial==null||!interstitial.CanShowAd()){proceed();return;}var ad=interstitial;interstitial=null;Begin(()=>{ad.Destroy();LoadInterstitial();proceed();});ad.OnAdFullScreenContentOpened+=()=>{lastAd=Time.realtimeSinceStartup;completed=0;};ad.OnAdFullScreenContentClosed+=Finish;ad.OnAdFullScreenContentFailed+=error=>Finish();try{ad.Show();}catch(Exception){Finish();}}
 public void Privacy(){if(Busy)return;ConsentForm.ShowPrivacyOptionsForm(error=>{Status=error==null?"Gizlilik seçimi güncellendi.":"Gizlilik seçenekleri şu anda kullanılamıyor.";});}
 void OnDestroy(){rewarded?.Destroy();interstitial?.Destroy();if(live==this)live=null;}
}
}
