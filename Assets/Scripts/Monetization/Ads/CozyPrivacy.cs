using System;
using System.Collections;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
#if UNITY_IOS && CATMERGE_ATT
using Unity.Advertisement.IosSupport;
#endif
namespace CatMerge {
// Privacy gate: no ad SDK is initialized until this finishes.
// 1) GDPR / US-state consent through Google UMP (already installed).
// 2) iOS App Tracking Transparency prompt. Needs the "com.unity.ads.ios-support" package and the
//    CATMERGE_ATT define, plus NSUserTrackingUsageDescription in the iOS Info.plist.
public static class CozyPrivacy {
 public static bool Gathered{get;private set;}
 public static bool HasAdsConsent{get{try{return Application.isEditor||ConsentInformation.CanRequestAds();}catch{return false;}}}
 public static void Gather(MonoBehaviour host,MonetizationConfig config,Action<bool> done){
  if(Application.isEditor){Gathered=true;done(true);return;}
  var parameters=new ConsentRequestParameters{TagForUnderAgeOfConsent=config.underAgeOfConsent||config.childDirected};
  ConsentInformation.Update(parameters,error=>{
   if(error!=null){Finish(host,config,done);return;}
   ConsentForm.LoadAndShowConsentFormIfRequired(formError=>Finish(host,config,done));
  });
 }
 static void Finish(MonoBehaviour host,MonetizationConfig config,Action<bool> done){host.StartCoroutine(RequestTracking(config,()=>{Gathered=true;done(HasAdsConsent);}));}
 static IEnumerator RequestTracking(MonetizationConfig config,Action next){
#if UNITY_IOS && CATMERGE_ATT
  // Children's apps must not show the ATT prompt or track.
  if(config.requestIosTracking&&!config.childDirected&&ATTrackingStatusBinding.GetAuthorizationTrackingStatus()==ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED){
   ATTrackingStatusBinding.RequestAuthorizationTracking();
   float until=Time.realtimeSinceStartup+60;
   while(ATTrackingStatusBinding.GetAuthorizationTrackingStatus()==ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED&&Time.realtimeSinceStartup<until)yield return null;
  }
#endif
  next();yield break;
 }
 public static void ShowPrivacyOptions(Action<string> status){
  if(Application.isEditor){status?.Invoke("Editörde gizlilik formu yok.");return;}
  ConsentForm.ShowPrivacyOptionsForm(error=>status?.Invoke(error==null?"Gizlilik seçimi güncellendi.":"Gizlilik seçenekleri şu anda kullanılamıyor."));
 }
}
}
