#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
namespace CatMerge {
public class CampaignRuntimeTests:MonoBehaviour {
 int assertions,levelsPlayed,totalShots;bool errors;string originalStorage;
 void Check(bool condition,string message){if(!condition)throw new Exception(message);assertions++;}
 void Error(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors=true;}
 IEnumerator Start(){DontDestroyOnLoad(gameObject);originalStorage=CampaignProgress.StorageRoot;CampaignProgress.UseStorage(Path.GetFullPath("BalanceReports/RuntimeTestData"));CampaignProgress.State.highestUnlocked=400;Application.logMessageReceived+=Error;var routine=Run();while(true){object next=null;bool done=false;try{if(!routine.MoveNext())done=true;else next=routine.Current;}catch(Exception ex){Debug.LogException(ex);errors=true;done=true;}if(done)break;yield return next;}
 Time.timeScale=1;CampaignProgress.UseStorage(originalStorage);Application.logMessageReceived-=Error;string result=assertions+" assertions; "+levelsPlayed+" campaign levels; "+totalShots+" actual projectile shots; errors="+errors;File.WriteAllText("BalanceReports/RuntimeTests."+(errors?"FAIL":"PASS")+".txt",result);SessionState.SetBool("CampaignTestsPassed",!errors);Debug.Log("CAMPAIGN RUNTIME TESTS: "+result);EditorApplication.isPlaying=false;}
 IEnumerator Run(){
 Check(Math.Abs(LevelBalanceCalculator.BaseValue(6)-243)<.001,"Primitive L6");Check(Math.Abs(LevelBalanceCalculator.Expected(new LevelSpawnProfile())-1.9)<.0001,"ESV example");
 var early=new LevelSpawnProfile();var bag=new WeightedCatBag(early,123);int[] counts=new int[7];for(int i=0;i<2000;i++)counts[bag.Next()]++;Check(counts[1]==1400&&counts[2]==500&&counts[3]==100,"Weighted bag exact distribution");var mid=LevelSpawnProfile.For(150,5);bag=new WeightedCatBag(mid,456);Array.Clear(counts,0,counts.Length);for(int i=0;i<2000;i++)counts[bag.Next()]++;Check(counts[4]==60,"Rare 3% maintained across bags");
 var a=new WeightedCatBag(early,991);var b=new WeightedCatBag(early,991);for(int i=0;i<100;i++)Check(a.Next()==b.Next(),"Seed reproducibility");Check(ProgressionRules.Pressure(4,0)==5&&ProgressionRules.Pressure(4,1)==2&&ProgressionRules.Pressure(4,2)==0,"Pressure rules");
 var sample=ScriptableObject.CreateInstance<LevelData>();sample.maximumShots=20;Check(StarCalculator.Calculate(sample,true,0,0)==1,"Minimum win star");Check(StarCalculator.Calculate(sample,true,4,0)==2,"Two star boundary");Check(StarCalculator.Calculate(sample,true,7,0)==3,"Three star boundary");Check(StarCalculator.Calculate(sample,false,20,9999)==0,"Lose zero stars");Destroy(sample);
 GameManager.SelectedLevel=0;SceneManager.LoadScene("Game");yield return null;var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();var campaign=game.levels.campaign;Check(campaign.levels.Length==400&&campaign.chapters.Length==40,"400 levels / 40 chapters");
 for(int i=0;i<campaign.levels.Length;i++){if(SessionState.GetBool("CampaignIntroSmoke",false)&&!((i>=20&&i<=23)||(i>=40&&i<=43)||(i>=50&&i<=53)||(i>=60&&i<=63)||(i>=70&&i<=73)||(i>=80&&i<=83)||i==0||i==399))continue;
 GameManager.SelectedLevel=i;SceneManager.LoadScene("Game");yield return null;game=UnityEngine.Object.FindAnyObjectByType<GameManager>();Check(game.levels.Current==campaign.levels[i],"Selection "+(i+1));game.analytics.writeLocalLog=false;game.launcher.projectileSpeed=80;Time.timeScale=10;var level=game.levels.Current;var model=new LevelSimulation(level);var stream=new WeightedCatBag(level.spawn,level.seed);
 foreach(var shot in level.solution.shots){Check(game.State==GameState.Playing,"Ready state L"+(i+1));int cat=stream.Next();Check(game.launcher.Current.level==cat&&cat==shot.catLevel,"Queue parity L"+(i+1));model.Step(level,game.board.grid,cat,shot.direction);game.Shoot(shot.direction);totalShots++;float deadline=Time.realtimeSinceStartup+4;while(game.State==GameState.Resolving&&Time.realtimeSinceStartup<deadline)yield return null;
 Check(game.State!=GameState.Resolving,"Shot timeout");Check(game.board.Nodes.Count==model.nodes.Count,"Board count parity L"+(i+1)+" shot"+model.shots);foreach(var node in game.board.Nodes)Check(model.nodes.TryGetValue(node.Key,out int expected)&&node.Value.Data.level==expected,"Grid parity L"+(i+1)+" shot"+model.shots+" cell"+node.Key);
 Check(game.score.Score==model.progress.score,"Score parity");Check(game.pressure.Value==model.pressure,"Pressure parity");Check(game.board.mechanics.Modifiers.Count==model.modifiers.Count,"Blocker parity");Check(game.levels.Progress.blockers==model.progress.blockers,"Cleared blockers parity");
 if(game.State==GameState.Won)break;
 }
 Check(game.State==GameState.Won,"Certificate wins L"+(i+1));Check(game.EarnedStars>=1,"Win stars");levelsPlayed++;if((i+1)%25==0)Debug.Log("CAMPAIGN LIVE REPLAY: "+(i+1)+"/400");
 }
 // Explicit runtime pressure insertion and blocker hit tests, independent of winning certificates.
 GameManager.SelectedLevel=10;SceneManager.LoadScene("Game");yield return null;game=UnityEngine.Object.FindAnyObjectByType<GameManager>();Time.timeScale=1;game.board.Clear();for(int i=0;i<game.levels.Current.pressureThreshold;i++)Check(game.pressure.Resolve(game.levels.Current,0,game.board,game.Cat),"Pressure row insertion");Check(game.pressure.RowsAdded==1&&game.board.Nodes.Count==9,"One new top row");game.board.Clear();var c=new Vector2Int(4,0);game.board.Add(c,game.Cat(1));game.board.mechanics.Modifiers[c]=new BoardModifier{column=4,row=0,hits=2,kind=BlockerKind.Ice};game.board.mechanics.Hit(c);Check(!game.board.mechanics.CanMerge(c),"Ice first hit");game.board.mechanics.Hit(c);Check(game.board.mechanics.CanMerge(c),"Ice second hit");game.board.mechanics.Modifiers[c]=new BoardModifier{column=4,row=0,hits=1,kind=BlockerKind.Crate};game.board.mechanics.Hit(c);Check(!game.board.At(c),"Crate removal");
  Check(CampaignProgress.State.highestUnlocked==400,"Progression cap");
 game.dangerLine=100;game.Shoot(Vector2.up);float timeout=Time.realtimeSinceStartup+4;while(game.State==GameState.Resolving&&Time.realtimeSinceStartup<timeout)yield return null;Check(game.State==GameState.Lost&&game.FailureReason=="DangerLine"&&game.analytics.Current.dangerLineFailure,"Runtime danger failure reason");
 GameManager.SelectedLevel=0;SceneManager.LoadScene("Game");yield return null;game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;game.board.Clear();game.launcher.projectileSpeed=100;typeof(GameManager).GetProperty("Shots").SetValue(game,1);game.Shoot(Vector2.up);timeout=Time.realtimeSinceStartup+4;while(game.State==GameState.Resolving&&Time.realtimeSinceStartup<timeout)yield return null;Check(game.State==GameState.Lost&&game.FailureReason=="OutOfShots"&&game.analytics.Current.outOfShotsFailure,"Runtime shot exhaustion reason");
 GameManager.SelectedLevel=0;SceneManager.LoadScene("Game");yield return null;game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;game.launcher.projectileSpeed=100;var first=game.levels.Current.solution.shots;typeof(GameManager).GetProperty("Shots").SetValue(game,first.Length);foreach(var shot in first){game.Shoot(shot.direction);timeout=Time.realtimeSinceStartup+4;while(game.State==GameState.Resolving&&Time.realtimeSinceStartup<timeout)yield return null;}Check(game.State==GameState.Won&&game.Shots==0,"Winning on final allowed shot");
 var invalid=Instantiate(campaign.levels[0]);invalid.spawn=new LevelSpawnProfile{weights=new float[6]};Check(LevelValidator.Validate(invalid).Any(e=>e.Contains("Spawn pool")),"Empty spawn rejection");invalid=Instantiate(campaign.levels[0]);invalid.maximumShots=0;Check(LevelValidator.Validate(invalid).Any(e=>e.Contains("maximumShots")),"Zero shots rejection");invalid=Instantiate(campaign.levels[0]);invalid.layout.dangerLine=100;Check(LevelValidator.Validate(invalid).Any(e=>e.Contains("Danger line")),"Initial danger rejection");invalid=Instantiate(campaign.levels[0]);invalid.objective.catLevel=9;Check(LevelValidator.Validate(invalid).Any(e=>e.Contains("unavailable")),"Unavailable target rejection");
 }
}
}
#endif



