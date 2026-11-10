using System;
using System.IO;
using UnityEngine;
namespace CatMerge {
[Serializable]public class LevelAttemptDebug {
 public string eventName,levelStarted,levelCompleted,failureReason;public int level,attemptCount,shotsUsed,shotsRemaining,merges,chainMerges,highestCombo,stars;public bool outOfShotsFailure,dangerLineFailure;
}
public class LevelAnalyticsDebug:MonoBehaviour {
 public LevelAttemptDebug Current {get;private set;}public bool writeLocalLog=true;bool ended;
 public void Begin(LevelData level){ended=false;Current=new LevelAttemptDebug{eventName="levelStarted",level=level.levelNumber,levelStarted=DateTime.UtcNow.ToString("o"),attemptCount=level.useProgression?CampaignProgress.Attempt(level.levelNumber):1};Append();}
 public void Merge(int combo){if(Current==null)return;Current.merges++;if(combo>1)Current.chainMerges++;Current.highestCombo=Math.Max(Current.highestCombo,combo);}
 public void End(LevelData level,bool win,int remaining,string reason,int stars){if(Current==null||ended)return;ended=true;Current.eventName=win?"levelCompleted":"levelFailed";Current.levelCompleted=win?DateTime.UtcNow.ToString("o"):null;Current.shotsRemaining=remaining;Current.shotsUsed=level.maximumShots-remaining;Current.failureReason=win?"":reason;Current.outOfShotsFailure=reason=="OutOfShots";Current.dangerLineFailure=reason=="DangerLine"||reason=="SETTLED_BOARD_CROSSED_DANGER_LINE";Current.stars=stars;Append();}
 void Append(){if(!writeLocalLog)return;try{string path=CampaignProgress.StorageRoot;Directory.CreateDirectory(path);File.AppendAllText(Path.Combine(path,"attempts.jsonl"),JsonUtility.ToJson(Current)+Environment.NewLine);}catch(Exception ex){Debug.LogWarning("Local analytics: "+ex.Message);}}
}
}


