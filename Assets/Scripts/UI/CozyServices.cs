using System;
using UnityEngine;
namespace CatMerge {
 [Serializable] public class CozyBundle {
  public string id,title,previewPrice;public int coins,shots,aim,rerolls;
  public CozyBundle(string id,string title,string price,int coins,int shots,int aim,int rerolls){this.id=id;this.title=title;previewPrice=price;this.coins=coins;this.shots=shots;this.aim=aim;this.rerolls=rerolls;}
 }
 public static class CozyCatalog {
  public static readonly CozyBundle[] Bundles={new CozyBundle("catmerge.mini_paw","MİNİ PATİ","₺49,99",500,3,2,0),new CozyBundle("catmerge.cozy_pack","COZY PAKET","₺129,99",1500,10,5,3),new CozyBundle("catmerge.big_paw","BÜYÜK PATİ","₺249,99",4000,25,10,8)};
  // Only a production adapter may call this after server-side receipt verification.
  // Persist before confirming the platform transaction. Repeated callbacks are idempotent.
  public static bool FulfillVerifiedOrder(string product,string transaction){
   var bundle=Array.Find(Bundles,b=>b.id==product);if(bundle==null)return CozyCosmetics.FulfillVerifiedOrder(product,transaction);if(string.IsNullOrWhiteSpace(transaction))return false;
   var s=CampaignProgress.State;if(Array.IndexOf(s.fulfilledOrders,transaction)>=0)return false;
   int n=s.fulfilledOrders.Length;Array.Resize(ref s.fulfilledOrders,n+1);s.fulfilledOrders[n]=transaction;
   s.coins+=bundle.coins;s.extraShots+=bundle.shots;s.aimHelpers+=bundle.aim;s.rerolls+=bundle.rerolls;if(CampaignProgress.Save()){AnalyticsService.IapPurchase(product);return true;}
   s.coins-=bundle.coins;s.extraShots-=bundle.shots;s.aimHelpers-=bundle.aim;s.rerolls-=bundle.rerolls;Array.Resize(ref s.fulfilledOrders,n);return false;
  }
 }
 // Supply an Android/iOS store adapter with verified receipts and localized prices.
 // No Editor fake purchase or client-side unverified grants.
 // IAP abstraction. Implementations: CozyGooglePlayStore (Unity IAP, receipt-verified) and MockStoreProvider (Editor).
 public interface IIAPService {bool Ready{get;}string LocalizedPrice(string product);bool CanPurchaseProduct(string product);void Purchase(string product,Action<string> completed);void Restore(Action<string> completed);}
 public abstract class CozyStoreProvider:MonoBehaviour,IIAPService {
  // Real providers win over the Editor mock (tests and production adapters can register their own).
  public static CozyStoreProvider Current{get{CozyStoreProvider fallback=null;foreach(var p in FindObjectsByType<CozyStoreProvider>(FindObjectsSortMode.None)){if(!(p is MockStoreProvider))return p;fallback=p;}return fallback;}}
  public abstract bool Ready{get;}public abstract string LocalizedPrice(string product);
  // A product can be unavailable even after the store has initialized.
  public virtual bool CanPurchaseProduct(string product)=>Ready&&!string.IsNullOrWhiteSpace(LocalizedPrice(product));
  public abstract void Purchase(string product,Action<string> completed);
  public abstract void Restore(Action<string> completed);
 }
 [Serializable]public class CozyRank {public int rank,score;public string name;public bool isSelf;}
 public abstract class CozyLeaderboardProvider:MonoBehaviour {
  public abstract bool Ready{get;}
  public abstract void Fetch(bool friends,Action<CozyRank[],string> complete);
 }
 // Powerups. Shake reuses the old aim-helper save field so existing "aim" purchases become shakes.
 public enum CozyHelper {ExtraShots,Bomb,Shake,Swap}
 public static class CozyHelpers {
  public static readonly CozyHelper[] All={CozyHelper.ExtraShots,CozyHelper.Bomb,CozyHelper.Shake,CozyHelper.Swap};
  public static string Id(CozyHelper kind)=>kind==CozyHelper.ExtraShots?"extra_shot":kind==CozyHelper.Bomb?"bomb":kind==CozyHelper.Shake?"shake":"swap";
  public static int Count(CozyHelper kind){var s=CampaignProgress.State;return kind==CozyHelper.ExtraShots?s.extraShots:kind==CozyHelper.Bomb?s.bombs:kind==CozyHelper.Shake?s.aimHelpers:s.rerolls;}
  public static void Grant(CozyHelper kind,int amount){var s=CampaignProgress.State;if(kind==CozyHelper.ExtraShots)s.extraShots+=amount;else if(kind==CozyHelper.Bomb)s.bombs+=amount;else if(kind==CozyHelper.Shake)s.aimHelpers+=amount;else s.rerolls+=amount;}
  public static void GrantAll(int amount){foreach(var k in All)Grant(k,amount);}
  static bool CanAct(GameManager game)=>!CozyTournament.Active&&game&&game.physicsGame&&game.physicsGame.Initialized&&game.State==GameState.ReadyToAim&&!CozySceneTransition.Busy&&!CozyAds.Live.Busy;
  // Inventory use. Bomb only arms here; the charge is spent when a cat is actually destroyed.
  public static bool Use(GameManager game,CozyHelper kind){
   if(!CanAct(game)||Count(kind)<1)return false;
   if(kind==CozyHelper.Bomb){if(game.physicsGame.BombArmed)return false;game.physicsGame.ArmBomb("inventory");return true;}
   Grant(kind,-1);if(!CampaignProgress.Save()){Grant(kind,1);return false;}
   Apply(game,kind,"inventory");return true;
  }
  public static void Apply(GameManager game,CozyHelper kind,string source){
   var pg=game.physicsGame;
   if(kind==CozyHelper.ExtraShots){game.AddHelperShots(1);AnalyticsService.PowerupUsed(Id(kind),source);}
   else if(kind==CozyHelper.Swap){game.launcher.SwapQueue();pg.RefreshHelperPreviews();AnalyticsService.PowerupUsed(Id(kind),source);}
   else if(kind==CozyHelper.Shake)pg.Shake(source);
   else pg.ArmBomb(source);
  }
  // Rewarded path: one ad = one use, capped per game by MonetizationConfig.powerupAdUsesPerGame.
  public static bool CanUseWithAd(GameManager game,CozyHelper kind)=>CanAct(game)&&game.physicsGame.PowerupAdUses(kind)<MonetizationConfig.Current.powerupAdUsesPerGame&&!(kind==CozyHelper.Bomb&&game.physicsGame.BombArmed)&&CozyAds.Live.IsRewardedReady();
  public static bool UseWithAd(GameManager game,CozyHelper kind,Action<bool> done){
   if(!CanUseWithAd(game,kind)){done?.Invoke(false);return false;}
   return CozyAds.Live.ShowRewarded("powerup_"+Id(kind),()=>{if(!game||game.State!=GameState.ReadyToAim){done?.Invoke(false);return;}game.physicsGame.CountPowerupAd(kind);Apply(game,kind,"ad");done?.Invoke(true);},()=>done?.Invoke(false));
  }
  // Soft-currency sink: earned coins buy one powerup when the bag is empty.
  public static int CoinPrice(CozyHelper kind)=>kind==CozyHelper.ExtraShots?150:kind==CozyHelper.Bomb?120:kind==CozyHelper.Shake?90:60;
  public static bool CanBuyWithCoins(CozyHelper kind)=>Count(kind)<1&&CampaignProgress.State.coins>=CoinPrice(kind);
  public static bool BuyAndUse(GameManager game,CozyHelper kind){
   if(Count(kind)>0)return Use(game,kind);
   if(!CanAct(game)||(kind==CozyHelper.Bomb&&game.physicsGame.BombArmed))return false;
   var s=CampaignProgress.State;int price=CoinPrice(kind);if(s.coins<price)return false;
   s.coins-=price;Grant(kind,1);
   if(Use(game,kind))return true;
   s.coins+=price;Grant(kind,-1);CampaignProgress.Save();return false;
  }
 }
}
