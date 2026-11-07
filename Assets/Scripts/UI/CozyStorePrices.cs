using System;
using System.Globalization;
using UnityEngine;
namespace CatMerge {
public enum CozyPriceSource { Preview,Store,Unavailable }
public readonly struct CozyPriceQuote {
 public readonly string label,currency;public readonly CozyPriceSource source;
 public bool CanPurchase=>source==CozyPriceSource.Store;
 public CozyPriceQuote(string label,string currency,CozyPriceSource source){this.label=label;this.currency=currency;this.source=source;}
}
public static class CozyStorePrices {
 [Serializable]public class Market {public string[] countries;public string currency,culture;public int minorDigits=2;public int[] amounts;}
 [Serializable]public class PricePlan {public string[] productIds;public Market[] markets;}
 static PricePlan plan;
 public static PricePlan Plan=>plan??(plan=JsonUtility.FromJson<PricePlan>(Resources.Load<TextAsset>("Commerce/RegionalPricePlan").text));
 #if UNITY_EDITOR
 // Editor-only preview. Never persisted in player settings or used for checkout.
 public static string PreviewRegionOverride="";
 #endif
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){plan=null;
 #if UNITY_EDITOR
 PreviewRegionOverride="";
 #endif
 }
 public static string PreviewRegion {get{
 #if UNITY_EDITOR
  if(!string.IsNullOrEmpty(PreviewRegionOverride))return PreviewRegionOverride;
 #endif
  try{return RegionInfo.CurrentRegion.TwoLetterISORegionName;}catch{return "US";}
 }}
 public static CozyPriceQuote Preview(string product,string country){
  int index=Array.IndexOf(Plan.productIds,product);if(index<0)return new CozyPriceQuote("Mağazada yok","",CozyPriceSource.Unavailable);
  string region=(country??"").Trim().ToUpperInvariant();var market=Array.Find(Plan.markets,m=>Array.IndexOf(m.countries,region)>=0)??Array.Find(Plan.markets,m=>m.currency=="USD");
  if(market==null||index>=market.amounts.Length||market.amounts[index]<=0)return new CozyPriceQuote("Mağazada yok","",CozyPriceSource.Unavailable);
  decimal divisor=market.minorDigits==0?1m:100m;var culture=CultureInfo.GetCultureInfo(market.culture);
  return new CozyPriceQuote((market.amounts[index]/divisor).ToString("C",culture),market.currency,CozyPriceSource.Preview);
 }
 public static CozyPriceQuote Get(string product,CozyStoreProvider store=null){
  if(!store)store=UnityEngine.Object.FindAnyObjectByType<CozyStoreProvider>();
  if(store&&store.Ready){
   string price=store.LocalizedPrice(product);
   // An initialized store may still be missing this product. Never substitute
   // a configured example price for an unavailable live product.
   return !string.IsNullOrWhiteSpace(price)&&store.CanPurchaseProduct(product)?new CozyPriceQuote(price,"",CozyPriceSource.Store):new CozyPriceQuote("Mağazada yok","",CozyPriceSource.Unavailable);
  }
  return Preview(product,PreviewRegion);
 }
}
}
