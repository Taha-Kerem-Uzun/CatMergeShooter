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
   s.coins+=bundle.coins;s.extraShots+=bundle.shots;s.aimHelpers+=bundle.aim;s.rerolls+=bundle.rerolls;if(CampaignProgress.Save())return true;
   s.coins-=bundle.coins;s.extraShots-=bundle.shots;s.aimHelpers-=bundle.aim;s.rerolls-=bundle.rerolls;Array.Resize(ref s.fulfilledOrders,n);return false;
  }
 }
 // Supply an Android/iOS store adapter with verified receipts and localized prices.
 // No Editor fake purchase or client-side unverified grants.
 public abstract class CozyStoreProvider:MonoBehaviour {
  public abstract bool Ready{get;}public abstract string LocalizedPrice(string product);
  // A product can be unavailable even after the store has initialized.
  public virtual bool CanPurchaseProduct(string product)=>Ready&&!string.IsNullOrWhiteSpace(LocalizedPrice(product));
  public abstract void Purchase(string product,Action<string> completed);
 }
 [Serializable]public class CozyRank {public int rank,score;public string name;public bool isSelf;}
 public abstract class CozyLeaderboardProvider:MonoBehaviour {
  public abstract bool Ready{get;}
  public abstract void Fetch(bool friends,Action<CozyRank[],string> complete);
 }
 public enum CozyHelper {ExtraShots,Aim,Swap}
 public static class CozyHelpers {
  public static int Count(CozyHelper kind){var s=CampaignProgress.State;return kind==CozyHelper.ExtraShots?s.extraShots:kind==CozyHelper.Aim?s.aimHelpers:s.rerolls;}
  public static bool Use(GameManager game,CozyHelper kind){
   if(!game||!game.physicsGame||!game.physicsGame.Initialized||game.State!=GameState.ReadyToAim||CozySceneTransition.Busy||Count(kind)<1)return false;
   var s=CampaignProgress.State;
   if(kind==CozyHelper.Aim&&game.physicsGame.aim.HelperUntil>Time.time)return false;
   if(kind==CozyHelper.ExtraShots)s.extraShots--;else if(kind==CozyHelper.Aim)s.aimHelpers--;else s.rerolls--;
   if(!CampaignProgress.Save()){if(kind==CozyHelper.ExtraShots)s.extraShots++;else if(kind==CozyHelper.Aim)s.aimHelpers++;else s.rerolls++;return false;}
   if(kind==CozyHelper.ExtraShots)game.AddHelperShots(1);
   else if(kind==CozyHelper.Aim)game.physicsGame.aim.HelperUntil=Time.time+30;
   else{game.launcher.SwapQueue();game.physicsGame.RefreshHelperPreviews();}
   return true;
  }
  // Soft-currency sink: earned coins can buy one helper of any kind when the bag is empty.
  // Keeps coins meaningful after every cosmetic is owned and gives paid coin bundles a purpose.
  public static int CoinPrice(CozyHelper kind)=>kind==CozyHelper.ExtraShots?150:kind==CozyHelper.Aim?90:60;
  public static bool CanBuyWithCoins(CozyHelper kind)=>Count(kind)<1&&CampaignProgress.State.coins>=CoinPrice(kind);
  public static bool BuyAndUse(GameManager game,CozyHelper kind){
   if(Count(kind)>0)return Use(game,kind);
   if(!game||!game.physicsGame||!game.physicsGame.Initialized||game.State!=GameState.ReadyToAim||CozySceneTransition.Busy)return false;
   if(kind==CozyHelper.Aim&&game.physicsGame.aim.HelperUntil>Time.time)return false;
   var s=CampaignProgress.State;int price=CoinPrice(kind);if(s.coins<price)return false;
   s.coins-=price;Grant(kind,1);
   if(Use(game,kind))return true;
   s.coins+=price;Grant(kind,-1);CampaignProgress.Save();return false;
  }
  static void Grant(CozyHelper kind,int amount){var s=CampaignProgress.State;if(kind==CozyHelper.ExtraShots)s.extraShots+=amount;else if(kind==CozyHelper.Aim)s.aimHelpers+=amount;else s.rerolls+=amount;}
 }
}

