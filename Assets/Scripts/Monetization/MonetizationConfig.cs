using System;
using UnityEngine;
namespace CatMerge {
// Every monetization number and ID lives here, loaded from Resources/Commerce/MonetizationConfig.json.
// Keep field names stable: a remote-config adapter can later overwrite the same JSON shape.
[Serializable]public class MonetizationConfig {
 // ---- Ads provider ----
 // "admob" (Google Mobile Ads, installed), "max" (AppLovin MAX, needs SDK + CATMERGE_MAX define) or "mock".
 public string adProvider="admob";
 public bool useMockAdsInEditor=true;   // Editor never talks to a real network.
 public bool testAds=true;              // true = official Google test units / MAX test mode.
 public bool bannerEnabled=false;       // Bottom banner would cover the launcher; keep off.
 // AdMob ad units. Defaults are Google's public test units; replace before release.
 public string admobRewardedAndroid="ca-app-pub-3940256099942544/5224354917";
 public string admobInterstitialAndroid="ca-app-pub-3940256099942544/1033173712";
 public string admobRewardedIos="ca-app-pub-3940256099942544/1712485313";
 public string admobInterstitialIos="ca-app-pub-3940256099942544/4411468910";
 // AppLovin MAX. Placeholders only; fill from the MAX dashboard.
 public string maxSdkKey="YOUR_MAX_SDK_KEY";
 public string maxRewardedAndroid="YOUR_MAX_REWARDED_ANDROID_AD_UNIT";
 public string maxInterstitialAndroid="YOUR_MAX_INTERSTITIAL_ANDROID_AD_UNIT";
 public string maxRewardedIos="YOUR_MAX_REWARDED_IOS_AD_UNIT";
 public string maxInterstitialIos="YOUR_MAX_INTERSTITIAL_IOS_AD_UNIT";
 // ---- Privacy ----
 public bool childDirected=false;       // COPPA / Families: true if the game targets children.
 public bool underAgeOfConsent=false;   // GDPR: true if users may be under the age of consent.
 public bool requestIosTracking=true;   // Show the ATT prompt before ads initialize on iOS.
 // ---- Interstitial rules ----
 public int interstitialFirstGamesWithout=3;
 public float interstitialMinSeconds=90;
 public int interstitialMinGamesBetween=2;
 public bool interstitialSkipAfterRewarded=true;
 // ---- Rewarded placements ----
 public int continueAdUsesPerGame=1;
 public int continueClearCats=6;        // Danger/board-full continue removes this many lowest cats.
 public int continueAdShots=3;          // Out-of-shots continue grants this many shots.
 public int dailyAdBonusMultiplier=1;   // Extra daily reward from a video = base reward x this.
 public int powerupAdUsesPerGame=1;     // Each powerup type can be unlocked by video this many times per game.
 public float shakeImpulse=3f;          // Shake powerup push strength (velocity, world units/s).
 // ---- In-app purchases ----
 public bool useMockIapInEditor=true;
 public string productRemoveAds="remove_ads";
 public string productStarterPack="starter_pack";
 public string productPowerupSmall="powerup_pack_small";
 public string productPowerupLarge="powerup_pack_large";
 public int starterPowerupsEach=5;
 public string starterSkinCosmetic="bubble_strawberry"; // Placeholder until a real cat skin exists.
 public int powerupSmallEach=3;
 public int powerupLargeEach=10;
 public string receiptValidationUrl="";  // HTTPS server that verifies store receipts.
 // ---- Weekly tournament ----
 public bool tournamentEnabled=true;
 public int tournamentUnlockLevel=8;          // Highest unlocked level needed to enter.
 public int tournamentFreeAttemptsPerDay=3;
 public int tournamentAdAttemptsPerDay=2;     // Extra entries from rewarded videos per day.
 public string tournamentServerUrl="";        // Empty = offline mock leaderboard.

 static MonetizationConfig current;
 public static MonetizationConfig Current{get{if(current==null)current=Load();return current;}}
 public static MonetizationConfig Load(){var json=Resources.Load<TextAsset>("Commerce/MonetizationConfig");var config=new MonetizationConfig();if(json)JsonUtility.FromJsonOverwrite(json.text,config);return config;}
 // Remote-config hook: overwrite any subset of fields from a JSON string.
 public static void ApplyOverrides(string json){if(!string.IsNullOrWhiteSpace(json))JsonUtility.FromJsonOverwrite(json,Current);}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){current=null;}
 public bool IsIos=>Application.platform==RuntimePlatform.IPhonePlayer;
 public string AdmobRewarded=>IsIos?admobRewardedIos:admobRewardedAndroid;
 public string AdmobInterstitial=>IsIos?admobInterstitialIos:admobInterstitialAndroid;
 public string MaxRewarded=>IsIos?maxRewardedIos:maxRewardedAndroid;
 public string MaxInterstitial=>IsIos?maxInterstitialIos:maxInterstitialAndroid;
 public static bool IsPlaceholder(string id)=>string.IsNullOrWhiteSpace(id)||id.StartsWith("YOUR_",StringComparison.Ordinal);
}
}
