using System.Collections.Generic;
using System.Text;
using UnityEngine;
namespace CatMerge {
// Pluggable analytics sink. Firebase, GameAnalytics etc. can implement this later.
public interface IAnalyticsSink {void Track(string eventName,IReadOnlyDictionary<string,object> parameters);}
// Logs to the console for now. Register a real sink with AnalyticsService.AddSink.
public static class AnalyticsService {
 static readonly List<IAnalyticsSink> sinks=new List<IAnalyticsSink>();
 public static bool LogToConsole=true;
 public static string LastEvent{get;private set;}
 public static void AddSink(IAnalyticsSink sink){if(sink!=null&&!sinks.Contains(sink))sinks.Add(sink);}
 public static void Track(string eventName,params (string key,object value)[] parameters){
  var data=new Dictionary<string,object>();foreach(var p in parameters)data[p.key]=p.value;LastEvent=eventName;
  if(LogToConsole){var sb=new StringBuilder("[Analytics] ").Append(eventName);foreach(var p in data)sb.Append(' ').Append(p.Key).Append('=').Append(p.Value);Debug.Log(sb.ToString());}
  foreach(var sink in sinks){try{sink.Track(eventName,data);}catch(System.Exception ex){Debug.LogWarning("Analytics sink failed: "+ex.GetType().Name);}}
 }
 // Event helpers keep names and parameter keys consistent across the codebase.
 public static void RewardedOffer(string placement)=>Track("ad_rewarded_offer",("placement",placement));
 public static void RewardedStart(string placement)=>Track("ad_rewarded_start",("placement",placement));
 public static void RewardedComplete(string placement)=>Track("ad_rewarded_complete",("placement",placement));
 public static void InterstitialShow(string placement)=>Track("ad_interstitial_show",("placement",placement));
 public static void ContinueUsed(string source,string reason)=>Track("continue_used",("source",source),("reason",reason));
 public static void PowerupUsed(string type,string source)=>Track("powerup_used",("type",type),("source",source));
 public static void IapPurchase(string product)=>Track("iap_purchase",("product_id",product));
 public static void GameStart(int level)=>Track("game_start",("level",level));
 public static void GameOver(int level,bool win,int score,float seconds,int highestCat,string reason)=>Track("game_over",("level",level),("win",win),("score",score),("duration_s",Mathf.RoundToInt(seconds)),("highest_cat_level",highestCat),("reason",reason));
}
}
