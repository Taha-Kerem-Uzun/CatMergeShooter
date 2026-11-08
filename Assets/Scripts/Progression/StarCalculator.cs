using System;
using System.IO;
using UnityEngine;
namespace CatMerge {
public static class StarCalculator {
 public static int Calculate(LevelData level,bool win,int remaining,int score){if(!win)return 0;float ratio=remaining/(float)Math.Max(1,level.maximumShots);if(ratio>=level.stars.threeStarsRemaining||(level.stars.threeStarsScore>0&&score>=level.stars.threeStarsScore))return 3;return ratio>=level.stars.twoStarsRemaining?2:1;}
}
[Serializable]public class CampaignSave {public bool noAds;public string[] ownedOffers=Array.Empty<string>(),rewardedReceipts=Array.Empty<string>();public string rewardDay="";public int roomCat=1;public int discoveredCats=1;public int roomFurniture;public string[] ownedCosmetics=Array.Empty<string>();public string selectedBubble="",selectedFigurine="",selectedBackground="";public int extraShots,aimHelpers,rerolls;public int[] bestScores=new int[400];public string[] fulfilledOrders=Array.Empty<string>();public int audioSettingsVersion;public bool soundEnabled=true,musicEnabled=true;public int version=2;public int coins,totalTrophies;public int[] bestTrophiesPerLevel=new int[400],coinRewardsClaimed=new int[400];public int highestUnlocked=1;public int[] stars=new int[400],attempts=new int[400];}
public static class CampaignProgress {
 static CampaignSave state;public static CampaignSave State {get{if(state==null)Load();return state;}}
 #if UNITY_EDITOR
 public static string StorageRoot {get;private set;}=Path.GetFullPath(Path.Combine(Application.dataPath,"../LocalData"));
#else
 public static string StorageRoot {get;private set;}=Path.Combine(Application.persistentDataPath,"LocalData");
#endif
 public static void UseStorage(string directory){StorageRoot=directory;state=null;}
 static string PathName=>Path.Combine(StorageRoot,"progression.json");
 static void Load(){try{state=File.Exists(PathName)?JsonUtility.FromJson<CampaignSave>(File.ReadAllText(PathName)):new CampaignSave();}catch(Exception ex){Debug.LogWarning("Progress could not be loaded: "+ex.Message);state=new CampaignSave();}if(state==null)state=new CampaignSave();if(state.bestScores==null||state.bestScores.Length<400)Array.Resize(ref state.bestScores,400);if(state.fulfilledOrders==null)state.fulfilledOrders=Array.Empty<string>();if(state.stars==null||state.stars.Length<400)Array.Resize(ref state.stars,400);if(state.attempts==null||state.attempts.Length<400)Array.Resize(ref state.attempts,400);if(state.bestTrophiesPerLevel==null||state.bestTrophiesPerLevel.Length<400)Array.Resize(ref state.bestTrophiesPerLevel,400);if(state.coinRewardsClaimed==null||state.coinRewardsClaimed.Length<400)Array.Resize(ref state.coinRewardsClaimed,400);if(state.audioSettingsVersion<1){state.soundEnabled=state.musicEnabled=true;state.audioSettingsVersion=1;}state.totalTrophies=0;for(int i=0;i<400;i++){state.bestTrophiesPerLevel[i]=Mathf.Clamp(Math.Max(state.stars[i],state.bestTrophiesPerLevel[i]),0,3);state.totalTrophies+=state.bestTrophiesPerLevel[i];}state.stars=state.bestTrophiesPerLevel;state.version=2;state.highestUnlocked=Mathf.Clamp(state.highestUnlocked,1,400);}
 public static void SetAudioSettings(bool sound,bool music){State.soundEnabled=sound;State.musicEnabled=music;State.audioSettingsVersion=1;Save();}
 public static int Attempt(int level){int value=++State.attempts[level-1];Save();return value;}
 public static void Complete(int level,int stars,int total){int old=State.stars[level-1];State.stars[level-1]=Math.Max(old,stars);State.bestTrophiesPerLevel[level-1]=State.stars[level-1];State.totalTrophies+=State.stars[level-1]-old;State.highestUnlocked=Math.Max(State.highestUnlocked,Math.Min(total,level+1));Save();}
 public static bool Save(){try{Directory.CreateDirectory(Path.GetDirectoryName(PathName));File.WriteAllText(PathName+".tmp",JsonUtility.ToJson(State,true));File.Copy(PathName+".tmp",PathName,true);File.Delete(PathName+".tmp");return true;}catch(Exception ex){Debug.LogWarning("Progress could not be saved: "+ex.Message);return false;}}
 public static int ChapterCups(int first,int count){int total=0;for(int i=first;i<Math.Min(first+count,400);i++)total+=State.stars[i];return total;}
 public static bool Unlocked(int number)=>number<=State.highestUnlocked;
}
}




