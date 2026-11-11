using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
namespace CatMerge {
[Serializable]public class LeaderboardEntry {public int rank;public string name;public int score;public bool isPlayer;}
// One leaderboard view: the top of the table plus the rows around the player.
[Serializable]public class LeaderboardSnapshot {
 public string weekId;public int total;public int playerRank;public int playerScore;
 public LeaderboardEntry[] top=Array.Empty<LeaderboardEntry>();public LeaderboardEntry[] around=Array.Empty<LeaderboardEntry>();
 public bool HasPlayerRank=>playerRank>0&&playerScore>0;
}
// Backend for the weekly tournament. Firebase, PlayFab or a custom server implements this.
// Scores sent by the client can be faked, so a real backend must validate them (see TOURNAMENT.md).
public interface ILeaderboardService {
 string Name{get;}
 void Submit(string weekId,int level,string playerId,string playerName,int score,Action<bool> done);
 void Fetch(string weekId,int level,string playerId,int playerScore,Action<LeaderboardSnapshot> done);
}
// Offline stand-in: a deterministic field of a few hundred cat-named rivals per week, scaled to the
// tournament level's par score. Ranks are only illustrative until a real backend is connected.
public class MockLeaderboardService:ILeaderboardService {
 static readonly string[] Names={"Pamuk","Minnoş","Tekir","Boncuk","Duman","Zeytin","Fıstık","Karamel","Mırnav","Paşa","Limon","Biber","Sütlaç","Kurabiye","Tarçın","Bulut","Şeker","Lokum","Mocha","Nane"};
 readonly Func<int,int> scoreScale;
 public MockLeaderboardService(Func<int,int> scoreScale){this.scoreScale=scoreScale;}
 public string Name=>"Mock";
 public void Submit(string weekId,int level,string playerId,string playerName,int score,Action<bool> done)=>done?.Invoke(true);
 public static int Seed(string text){int h=23;foreach(char c in text)h=unchecked(h*31+c);return h;}
 public List<LeaderboardEntry> Rivals(string weekId,int level){
  int seed=Seed(weekId);int count=350+Math.Abs(seed%150);int scale=Mathf.Max(100,scoreScale!=null?scoreScale(level):3000);var list=new List<LeaderboardEntry>(count);
  for(int i=0;i<count;i++){var r=new System.Random(unchecked(seed*7919+i*104729));double u=r.NextDouble();int score=(int)Math.Round(scale*(.25+1.45*Math.Pow(u,1.8))/10.0)*10;list.Add(new LeaderboardEntry{name=Names[r.Next(Names.Length)]+r.Next(10,100),score=score});}
  list.Sort((a,b)=>b.score.CompareTo(a.score));return list;
 }
 public void Fetch(string weekId,int level,string playerId,int playerScore,Action<LeaderboardSnapshot> done){
  var rivals=Rivals(weekId,level);var all=new List<LeaderboardEntry>(rivals);
  if(playerScore>0){int at=all.FindIndex(e=>e.score<playerScore);if(at<0)at=all.Count;all.Insert(at,new LeaderboardEntry{name=CampaignProgress.State.playerName,score=playerScore,isPlayer=true});}
  for(int i=0;i<all.Count;i++)all[i].rank=i+1;
  var snap=new LeaderboardSnapshot{weekId=weekId,total=all.Count,playerScore=playerScore};
  int me=all.FindIndex(e=>e.isPlayer);snap.playerRank=me>=0?me+1:0;
  snap.top=all.GetRange(0,Mathf.Min(10,all.Count)).ToArray();
  if(me>=10){int from=Mathf.Max(10,me-2),to=Mathf.Min(all.Count,me+3);snap.around=all.GetRange(from,to-from).ToArray();}
  done?.Invoke(snap);
 }
}
// Skeleton for a custom HTTPS backend (fill MonetizationConfig.tournamentServerUrl):
//  POST {url}/submit       body {"week","level","playerId","name","score"}  -> 2xx
//  GET  {url}/leaderboard?week=..&level=..&player=..                        -> LeaderboardSnapshot JSON
// Not tested against a live server; adapt to the backend you pick.
public class HttpLeaderboardService:ILeaderboardService {
 [Serializable]class SubmitBody {public string week;public int level;public string playerId;public string name;public int score;}
 readonly string url;
 public HttpLeaderboardService(string url){this.url=url.TrimEnd('/');}
 public string Name=>"HTTP";
 public void Submit(string weekId,int level,string playerId,string playerName,int score,Action<bool> done){
  var body=JsonUtility.ToJson(new SubmitBody{week=weekId,level=level,playerId=playerId,name=playerName,score=score});
  CozyCoroutines.Run(Send(UnityWebRequest.Post(url+"/submit",body,"application/json"),req=>done?.Invoke(req!=null)));
 }
 public void Fetch(string weekId,int level,string playerId,int playerScore,Action<LeaderboardSnapshot> done){
  string query="/leaderboard?week="+UnityWebRequest.EscapeURL(weekId)+"&level="+level+"&player="+UnityWebRequest.EscapeURL(playerId);
  CozyCoroutines.Run(Send(UnityWebRequest.Get(url+query),req=>{LeaderboardSnapshot snap=null;if(req!=null){try{snap=JsonUtility.FromJson<LeaderboardSnapshot>(req.downloadHandler.text);}catch(Exception){snap=null;}}done?.Invoke(snap);}));
 }
 static IEnumerator Send(UnityWebRequest req,Action<UnityWebRequest> done){
  using(req){req.timeout=10;yield return req.SendWebRequest();done(req.result==UnityWebRequest.Result.Success?req:null);}
 }
}
// Small DontDestroyOnLoad runner so plain classes can start coroutines.
public class CozyCoroutines:MonoBehaviour {
 static CozyCoroutines live;
 public static void Run(IEnumerator routine){if(!live){var go=new GameObject("Cozy Coroutines");DontDestroyOnLoad(go);live=go.AddComponent<CozyCoroutines>();}live.StartCoroutine(routine);}
}
}
