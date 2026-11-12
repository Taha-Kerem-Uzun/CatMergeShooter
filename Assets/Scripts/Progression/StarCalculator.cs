using System;
using System.IO;
using UnityEngine;
namespace CatMerge {
public static class StarCalculator {
 public static int Calculate(LevelData level,bool win,int remaining,int score){if(!win)return 0;float ratio=remaining/(float)Math.Max(1,level.maximumShots);if(ratio>=level.stars.threeStarsRemaining||(level.stars.threeStarsScore>0&&score>=level.stars.threeStarsScore))return 3;return ratio>=level.stars.twoStarsRemaining?2:1;}
}
[Serializable]public class CampaignSave {public bool noAds;public string[] ownedOffers=Array.Empty<string>(),rewardedReceipts=Array.Empty<string>();public string rewardDay="";public int roomCat=1;public int discoveredCats=1;public int roomFurniture,roomComfortClaimed;public string roomPetDay="";public string[] ownedCosmetics=Array.Empty<string>();public string selectedBubble="",selectedFigurine="",selectedBackground="";public int extraShots,aimHelpers,rerolls;public int[] bestScores=new int[400];public string[] fulfilledOrders=Array.Empty<string>();public int audioSettingsVersion;public bool soundEnabled=true,musicEnabled=true;public int version=2;public int coins,totalTrophies;public int dailyStreak;public int gamesFinished,gamesSinceAd,bombs;public string dailyAdDay="";public string questDay="",challengeDay="",challengeClaimedDay="",lastPlayDay="";public string tournamentWeek="",lastTournamentWeek="",tournamentRewardWeek="",ticketDay="",playerId="",playerName="";public int tournamentBest,tournamentPlays,lastTournamentBest,ticketsUsed,adTicketsUsed;public int[] questIds=new int[3],questProgress=new int[3];public int questClaimed,challengeLevel,daysPlayed,lifetimeMerges,bestCombo;public int[] bestTrophiesPerLevel=new int[400],coinRewardsClaimed=new int[400];public int highestUnlocked=1;public int[] stars=new int[400],attempts=new int[400];}
public static class CampaignProgress {
 public static bool LastLoadRecovered {get;private set;}static CampaignSave state;public static CampaignSave State {get{if(state==null)Load();return state;}}
 #if UNITY_EDITOR
 public static string StorageRoot {get;private set;}=Path.GetFullPath(Path.Combine(Application.dataPath,"../LocalData"));
#else
 public static string StorageRoot {get;private set;}=Path.Combine(Application.persistentDataPath,"LocalData");
#endif
 public static void UseStorage(string directory){StorageRoot=directory;state=null;}
 static string PathName=>Path.Combine(StorageRoot,"progression.json");
 static CampaignSave ReadSave(string path){if(!File.Exists(path))return null;try{string json=File.ReadAllText(path);if(!json.TrimEnd().EndsWith("}")||!json.Contains("\"highestUnlocked\""))return null;return JsonUtility.FromJson<CampaignSave>(json);}catch(Exception ex){Debug.LogWarning("Progress read failed: "+ex.GetType().Name);return null;}}
 static void Load(){LastLoadRecovered=false;state=ReadSave(PathName);if(state==null){state=ReadSave(PathName+".bak");LastLoadRecovered=state!=null;if(LastLoadRecovered)Debug.LogWarning("Progress recovered from last good backup.");}if(state==null)state=new CampaignSave();if(state.bestScores==null||state.bestScores.Length<400)Array.Resize(ref state.bestScores,400);if(state.fulfilledOrders==null)state.fulfilledOrders=Array.Empty<string>();if(state.stars==null||state.stars.Length<400)Array.Resize(ref state.stars,400);if(state.attempts==null||state.attempts.Length<400)Array.Resize(ref state.attempts,400);if(state.bestTrophiesPerLevel==null||state.bestTrophiesPerLevel.Length<400)Array.Resize(ref state.bestTrophiesPerLevel,400);if(state.coinRewardsClaimed==null||state.coinRewardsClaimed.Length<400)Array.Resize(ref state.coinRewardsClaimed,400);if(state.audioSettingsVersion<1){state.soundEnabled=state.musicEnabled=true;state.audioSettingsVersion=1;}state.totalTrophies=0;for(int i=0;i<400;i++){state.bestTrophiesPerLevel[i]=Mathf.Clamp(Math.Max(state.stars[i],state.bestTrophiesPerLevel[i]),0,3);state.totalTrophies+=state.bestTrophiesPerLevel[i];}state.stars=state.bestTrophiesPerLevel;state.version=2;state.highestUnlocked=Mathf.Clamp(state.highestUnlocked,1,400);}
 public static void SetAudioSettings(bool sound,bool music){State.soundEnabled=sound;State.musicEnabled=music;State.audioSettingsVersion=1;Save();}
 public static int Attempt(int level){int value=++State.attempts[level-1];Save();return value;}
 public static void Complete(int level,int stars,int total){int old=State.stars[level-1];State.stars[level-1]=Math.Max(old,stars);State.bestTrophiesPerLevel[level-1]=State.stars[level-1];State.totalTrophies+=State.stars[level-1]-old;State.highestUnlocked=Math.Max(State.highestUnlocked,Math.Min(total,level+1));Save();}
 public static bool Save(){try{Directory.CreateDirectory(StorageRoot);string temporary=PathName+".tmp",backup=PathName+".bak";File.WriteAllText(temporary,JsonUtility.ToJson(State,true));if(File.Exists(PathName)){try{File.Replace(temporary,PathName,LastLoadRecovered?null:backup);}catch(PlatformNotSupportedException){if(!LastLoadRecovered)File.Copy(PathName,backup,true);File.Copy(temporary,PathName,true);File.Delete(temporary);}}else{File.Move(temporary,PathName);if(!File.Exists(backup))File.Copy(PathName,backup);}LastLoadRecovered=false;return true;}catch(Exception ex){Debug.LogWarning("Progress could not be saved: "+ex.Message);return false;}}
 public static int ChapterCups(int first,int count){int total=0;for(int i=first;i<Math.Min(first+count,400);i++)total+=State.stars[i];return total;}
 public static bool Unlocked(int number)=>number<=State.highestUnlocked;
}
}




