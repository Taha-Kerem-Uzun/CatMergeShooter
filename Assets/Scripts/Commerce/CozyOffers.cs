using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace CatMerge {
[Serializable]public class CozyCommerceSettings {public bool testAds=true,enableLiveStore=false;public string rewardedAndroid="ca-app-pub-3940256099942544/5224354917",interstitialAndroid="ca-app-pub-3940256099942544/1033173712",receiptValidationUrl="";public static CozyCommerceSettings Load(){var json=Resources.Load<TextAsset>("Commerce/MonetizationSettings");var s=json?JsonUtility.FromJson<CozyCommerceSettings>(json.text):new CozyCommerceSettings();var url=MonetizationConfig.Current.receiptValidationUrl;if(!string.IsNullOrWhiteSpace(url))s.receiptValidationUrl=url;return s;}}
// Store switch and receipt server for CozyGooglePlayStore. Ad unit IDs here are no longer used: see MonetizationConfig.json.
public sealed class CozyOffer {
 public string id,title,description;public bool permanent,noAds;public int coins,shots,aim,swap;public string[] cosmetics;
 // bombs: Bomb powerups granted. legacy: still fulfillable and restorable, but hidden from the shop.
 public int bombs;public bool legacy;
 public CozyOffer(string id,string title,string description,bool permanent,int coins,int shots,int aim,int swap,bool noAds,params string[] cosmetics){this.id=id;this.title=title;this.description=description;this.permanent=permanent;this.coins=coins;this.shots=shots;this.aim=aim;this.swap=swap;this.noAds=noAds;this.cosmetics=cosmetics;}
}
public static class CozyOffers {
 public static readonly CozyOffer[] All={
 new CozyOffer("catmerge.starter","HOŞ GELDİN PATİ","1.000 altın · 8 atış · 3 sallama · 3 değişim\nÇilek Balonu + Fincan Patisi",true,1000,8,3,3,false,"bubble_strawberry","figure_teacup"){legacy=true},
 new CozyOffer("catmerge.no_ads","HUZURLU OYUN","Bölüm arası reklamlarını kalıcı kaldırır.\nÖdüllü videolar isteğe bağlı kalır.",true,0,0,0,0,true){legacy=true},
 new CozyOffer("catmerge.blossom_set","SAKURA BAHÇESİ","Çiçekli arka plan + Çilek Balonu + Fincan Patisi\n1.200 altın + 5 atış",true,1200,5,0,0,false,"background_blossom","bubble_strawberry","figure_teacup"),
 new CozyOffer("catmerge.moon_set","LUNA'NIN RÜYASI","Ay arka planı + Ay Köpüğü + Bulut Uykusu\n2.000 altın + 8 atış",true,2000,8,0,0,false,"background_moon","bubble_moon","figure_cloud"),
 new CozyOffer("catmerge.home_collection","TAM PATİ KOLEKSİYONU","6 kozmetik + bölüm arası reklamsız oyun\n3.000 altın · 15 atış · 5 sallama · 5 değişim",true,3000,15,5,5,true,CozyCosmetics.Items.Select(i=>i.id).ToArray()),
 // Hybrid-monetization products; IDs come from MonetizationConfig so they can be changed without code.
 new CozyOffer(Cfg.productRemoveAds,"REKLAMLARI KALDIR","Bölüm arası reklamları kalıcı kaldırır.\nÖdüllü videolar isteğe bağlı kalır.",true,0,0,0,0,true),
 new CozyOffer(Cfg.productStarterPack,"BAŞLANGIÇ PAKETİ","Reklamsız oyun + her güçlendiriciden "+Cfg.starterPowerupsEach+" adet\n+ özel görünüm",true,0,Cfg.starterPowerupsEach,Cfg.starterPowerupsEach,Cfg.starterPowerupsEach,true,Cfg.starterSkinCosmetic){bombs=Cfg.starterPowerupsEach},
 new CozyOffer(Cfg.productPowerupSmall,"KÜÇÜK GÜÇ PAKETİ","Her güçlendiriciden "+Cfg.powerupSmallEach+" adet\nAtış · Bomba · Sallama · Değiştir",false,0,Cfg.powerupSmallEach,Cfg.powerupSmallEach,Cfg.powerupSmallEach,false){bombs=Cfg.powerupSmallEach},
 new CozyOffer(Cfg.productPowerupLarge,"BÜYÜK GÜÇ PAKETİ","Her güçlendiriciden "+Cfg.powerupLargeEach+" adet\nAtış · Bomba · Sallama · Değiştir",false,0,Cfg.powerupLargeEach,Cfg.powerupLargeEach,Cfg.powerupLargeEach,false){bombs=Cfg.powerupLargeEach}};
 static MonetizationConfig Cfg=>MonetizationConfig.Current;
 // Shop order: starter pack, remove ads and powerup packs first (highest conversion), then cosmetic sets.
 public static IEnumerable<CozyOffer> ShopOffers=>All.Where(o=>!o.legacy).OrderBy(o=>o.id==Cfg.productStarterPack?0:o.id==Cfg.productRemoveAds?1:o.id==Cfg.productPowerupSmall?2:o.id==Cfg.productPowerupLarge?3:4);
 public static CozyOffer Find(string product)=>Array.Find(All,o=>o.id==product);
 public static bool Owned(CozyOffer o)=>o!=null&&o.permanent&&(o.id=="catmerge.no_ads"||o.id==Cfg.productRemoveAds?CampaignProgress.State.noAds:Array.IndexOf(CampaignProgress.State.ownedOffers??Array.Empty<string>(),o.id)>=0);
 public static IEnumerable<string> ProductIds=>CozyCatalog.Bundles.Select(b=>b.id).Concat(All.Select(o=>o.id)).Concat(CozyCosmetics.Items.Select(i=>i.ProductId));
 public static bool Fulfill(string product,string transaction,bool restore=false){
  if(string.IsNullOrWhiteSpace(transaction))return false;var state=CampaignProgress.State;
  if(Array.IndexOf(state.fulfilledOrders??Array.Empty<string>(),transaction)>=0)return true;
  var offer=Find(product);if(offer==null){if(restore&&Array.Exists(CozyCatalog.Bundles,b=>b.id==product))return true;return CozyCatalog.FulfillVerifiedOrder(product,transaction);}
  string before=JsonUtility.ToJson(state);var orders=new List<string>(state.fulfilledOrders??Array.Empty<string>());orders.Add(transaction);state.fulfilledOrders=orders.ToArray();
  // Consumables grant every verified order; permanent offers grant contents once and are restorable.
  if(!offer.permanent){if(!restore)Grant(state,offer);}
  else if(!Owned(offer)){var owned=new List<string>(state.ownedOffers??Array.Empty<string>());owned.Add(product);state.ownedOffers=owned.ToArray();if(!restore)Grant(state,offer);}
  if(offer.noAds)state.noAds=true;var cosmetics=new HashSet<string>(state.ownedCosmetics??Array.Empty<string>());foreach(string id in offer.cosmetics)cosmetics.Add(id);state.ownedCosmetics=cosmetics.ToArray();
  if(CampaignProgress.Save()){if(!restore)AnalyticsService.IapPurchase(product);return true;}JsonUtility.FromJsonOverwrite(before,state);return false;
 }
 static void Grant(CampaignSave state,CozyOffer offer){state.coins+=offer.coins;state.extraShots+=offer.shots;state.aimHelpers+=offer.aim;state.rerolls+=offer.swap;state.bombs+=offer.bombs;}
}
public static class CozyAdRules {
 public static bool Grant(string token,int coins){var state=CampaignProgress.State;if(string.IsNullOrEmpty(token)||Array.IndexOf(state.rewardedReceipts??Array.Empty<string>(),token)>=0)return false;string before=JsonUtility.ToJson(state);var tokens=new List<string>(state.rewardedReceipts??Array.Empty<string>());tokens.Add(token);if(tokens.Count>256)tokens.RemoveAt(0);state.rewardedReceipts=tokens.ToArray();state.coins+=Mathf.Max(0,coins);if(CampaignProgress.Save())return true;JsonUtility.FromJsonOverwrite(before,state);return false;}
 public static bool CanDaily=>CampaignProgress.State.rewardDay!=DateTime.UtcNow.ToString("yyyy-MM-dd");
 // Seven-day return streak (retention lever). Missing a UTC day restarts at day 1; day 7 adds a helper and loops.
 public static readonly int[] DailyCoins={100,120,150,180,220,260,400};
 public static int NextDailyDay{get{var s=CampaignProgress.State;string yesterday=DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");int streak=s.rewardDay==yesterday?s.dailyStreak:0;return streak%DailyCoins.Length+1;}}
 public static int NextDailyCoins=>DailyCoins[NextDailyDay-1];
 public static bool GrantDaily(){if(!CanDaily)return false;var state=CampaignProgress.State;string before=JsonUtility.ToJson(state);int day=NextDailyDay;state.dailyStreak=day;state.rewardDay=DateTime.UtcNow.ToString("yyyy-MM-dd");state.coins+=DailyCoins[day-1];if(day==DailyCoins.Length)state.extraShots++;if(CampaignProgress.Save())return true;JsonUtility.FromJsonOverwrite(before,state);return false;}
 // Optional video after the free daily claim: extra coins = today's reward x dailyAdBonusMultiplier, once per UTC day.
 public static bool CanDailyAdBonus{get{var s=CampaignProgress.State;string today=DateTime.UtcNow.ToString("yyyy-MM-dd");return s.rewardDay==today&&s.dailyAdDay!=today;}}
 public static int DailyAdBonusCoins=>DailyCoins[Mathf.Clamp(CampaignProgress.State.dailyStreak,1,DailyCoins.Length)-1]*Mathf.Max(1,MonetizationConfig.Current.dailyAdBonusMultiplier);
 public static bool GrantDailyAdBonus(){if(!CanDailyAdBonus)return false;var s=CampaignProgress.State;int coins=DailyAdBonusCoins;s.dailyAdDay=DateTime.UtcNow.ToString("yyyy-MM-dd");s.coins+=coins;if(CampaignProgress.Save())return true;s.dailyAdDay="";s.coins-=coins;return false;}
}
}
