using System;
namespace CatMerge {
// Provider-neutral ad contract. Game code never calls an ad SDK directly; it goes through CozyAds,
// which owns time-scale pausing, analytics and the interstitial policy, and forwards to one of these.
public interface IAdsService {
 string Name {get;}
 string Status {get;}
 // Called once, only after privacy consent has been gathered.
 void Initialize(MonetizationConfig config);
 bool IsRewardedReady();
 bool IsInterstitialReady();
 // Exactly one callback fires, after the ad is closed: onReward if the reward was earned, otherwise onFailed.
 void ShowRewarded(string placement,Action onReward,Action onFailed);
 // onClosed always fires (also when the ad fails to show), so the game can continue.
 void ShowInterstitial(string placement,Action onClosed);
}
// Interstitial frequency rules from MonetizationConfig, kept pure so they are easy to test.
public static class InterstitialPolicy {
 public static bool Allowed(MonetizationConfig c,bool noAds,bool busy,int gamesFinished,int gamesSinceAd,float secondsSinceAd,bool rewardedThisGame)=>
  !noAds&&!busy&&gamesFinished>c.interstitialFirstGamesWithout&&gamesSinceAd>=c.interstitialMinGamesBetween&&secondsSinceAd>=c.interstitialMinSeconds&&!(c.interstitialSkipAfterRewarded&&rewardedThisGame);
}
}
