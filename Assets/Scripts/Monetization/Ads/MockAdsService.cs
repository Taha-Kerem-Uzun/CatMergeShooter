using System;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// SDK-free ads for the Editor and tests: a full-screen "ad playing" card that rewards after 2 seconds.
// "Skip" closes without a reward so the failure path can be tested too.
public class MockAdsService:IAdsService {
 readonly MonoBehaviour host;float readyAt;bool initialized;
 public MockAdsService(MonoBehaviour host){this.host=host;}
 public string Name=>"Mock";
 public string Status=>initialized?"Test reklamı hazır":"Test reklamı hazırlanıyor…";
 public static float RewardSeconds=2f;
 public void Initialize(MonetizationConfig config){initialized=true;readyAt=Time.realtimeSinceStartup+.5f;}
 public bool IsRewardedReady()=>initialized&&Time.realtimeSinceStartup>=readyAt;
 public bool IsInterstitialReady()=>IsRewardedReady();
 public void ShowRewarded(string placement,Action onReward,Action onFailed){Show("ÖDÜLLÜ TEST REKLAMI",placement,true,onReward,onFailed);}
 public void ShowInterstitial(string placement,Action onClosed){Show("GEÇİŞ TEST REKLAMI",placement,false,onClosed,onClosed);}
 void Show(string title,string placement,bool rewarded,Action done,Action skipped){
  var go=new GameObject("Mock Ad");UnityEngine.Object.DontDestroyOnLoad(go);var card=go.AddComponent<MockAdCard>();card.Build(title,placement,rewarded?RewardSeconds:1.5f,rewarded,()=>{readyAt=Time.realtimeSinceStartup+.5f;done?.Invoke();},()=>{readyAt=Time.realtimeSinceStartup+.5f;skipped?.Invoke();});
 }
}
public class MockAdCard:MonoBehaviour {
 float endAt;Action finished,skipped;Text countdown;bool done;
 public void Build(string title,string placement,float seconds,bool skippable,Action onFinished,Action onSkipped){
  finished=onFinished;skipped=onSkipped;endAt=Time.realtimeSinceStartup+seconds;
  var canvas=CozyUI.Canvas(transform,"Mock Ad Canvas",30000);var design=CozySafeDesign.Create(canvas);
  var shade=CozyUI.Image(canvas.transform,"Shade",null,new Rect(0,0,720,1280));var r=shade.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;shade.color=new Color(.12f,.08f,.14f,.94f);shade.raycastTarget=true;shade.transform.SetAsFirstSibling();
  CozyUI.Text(design,"Title",title,new Rect(60,470,600,70),38,true).color=Color.white;
  CozyUI.Text(design,"Placement","yerleşim: "+placement,new Rect(60,545,600,40),22).color=new Color(1,1,1,.7f);
  countdown=CozyUI.Text(design,"Countdown","",new Rect(60,600,600,60),30,true);countdown.color=new Color(1,.8f,.88f);
  if(skippable){var skip=CozyUI.Button(design,"Skip",null,new Rect(250,720,220,64),()=>Close(false));skip.GetComponent<Image>().color=new Color(1,1,1,.18f);CozyUI.Text(skip.transform,"Label","GEÇ (ödül yok)",new Rect(0,0,220,64),22,true).color=Color.white;}
 }
 void Update(){if(done)return;float left=endAt-Time.realtimeSinceStartup;if(countdown)countdown.text=left>0?Mathf.CeilToInt(left)+" sn":"";if(left<=0)Close(true);}
 void Close(bool complete){if(done)return;done=true;Destroy(gameObject);(complete?finished:skipped)?.Invoke();}
}
}
