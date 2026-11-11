using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace CatMerge {
public enum GameState{Preparing,ReadyToAim,ProjectileFlying,ResolvingPhysics,ResolvingMerge,CheckingGoal,LevelComplete,LevelFailed,Pause,LastChance,Playing=ReadyToAim,Resolving=ResolvingPhysics,Paused=Pause,Won=LevelComplete,Lost=LevelFailed}
public class GameManager : MonoBehaviour {
 public BoardManager board;public MergeManager merges;public ScoreManager score;public LevelManager levels;public LauncherController launcher;public AimController aim;public InputController input;public AudioManager audioManager;
 public PhysicsGameController physicsGame;public float Performance {get;private set;}public int CoinsEarned {get;private set;}public int BonusCoins {get;private set;}public void SetRewardedCoinBonus(int value){BonusCoins=Mathf.Max(0,value);}
 public PressureSystem pressure;public LevelAnalyticsDebug analytics;public int PersonalBestBefore {get;private set;}public bool NewPersonalBest=>PersonalBestBefore>0&&score.Score>PersonalBestBefore;public int EarnedStars {get;private set;}public string FailureReason {get;private set;}
 public bool infiniteShots;public float dangerLine=-4.6f;float startedAt;
 public GameState State {get;private set;}public int Shots {get;private set;} public static int SelectedLevel;CatNode currentView,nextView;Camera gameCamera;
 void Start(){if(SceneManager.GetActiveScene().name!="Game")return;gameCamera=Camera.main;levels.Load(SelectedLevel);PersonalBestBefore=CozyTournament.Active?CozyTournament.Best:CampaignProgress.State.bestScores[Mathf.Clamp(SelectedLevel,0,399)];if(levels.Current.usePhysics){if(!physicsGame)physicsGame=gameObject.AddComponent<PhysicsGameController>();score.ResetScore();var level=levels.Current;int par=level.physicsPuzzle?.parShots??0;
 Shots=levels.StageShotBudget;if(!analytics)analytics=gameObject.AddComponent<LevelAnalyticsDebug>();physicsGame.Initialize(this);analytics.Begin(levels.Current);startedAt=Time.realtimeSinceStartup;CozyAds.Live.RecordGameStart();AnalyticsService.GameStart(levels.Current.levelNumber);return;}if(levels.Current.useProgression){var errors=LevelValidator.Validate(levels.Current);if(errors.Count>0)throw new System.InvalidOperationException(string.Join("; ",errors));var layout=levels.Current.layout;board.grid.columns=layout.columns;board.grid.rows=layout.rows;board.grid.spacing=layout.spacing;board.grid.top=layout.top;dangerLine=layout.dangerLine;launcher.origin=layout.launcher;}launcher.Configure(levels.Current);
 if(!pressure)pressure=gameObject.AddComponent<PressureSystem>();pressure.ResetPressure();if(!analytics)analytics=gameObject.AddComponent<LevelAnalyticsDebug>();analytics.Begin(levels.Current);merges.Merged+=OnMerge;score.ResetScore();Shots=levels.Current.maximumShots;merges.CatCreated+=levels.Record;
 foreach(var c in levels.Current.initialBoard)board.Add(new Vector2Int(c.column,c.row),Cat(c.level));if(!board.mechanics){board.mechanics=gameObject.AddComponent<BoardMechanics>();board.mechanics.board=board;board.mechanics.levels=levels;}board.mechanics.Initialize(levels.Current);launcher.ResetQueue();RefreshQueue();State=GameState.Playing;}
 public CatData Cat(int level){foreach(var cat in Resources.LoadAll<CatData>("Cats"))if(cat.level==level)return cat;throw new System.InvalidOperationException("Missing cat "+level);}
 CatNode Preview(CatData data,Vector2 at,float scale){var view=Instantiate(board.catPrefab,at,Quaternion.identity);view.Configure(data,board.fallbackSprite,scale);return view;}
 void RefreshQueue(){if(currentView)Destroy(currentView.gameObject);if(nextView)Destroy(nextView.gameObject);currentView=Preview(launcher.Current,launcher.origin,.92f);nextView=Preview(launcher.Next,launcher.origin+Vector2.left*2,.65f);}
 void Update(){if(physicsGame&&physicsGame.Initialized)return;if(!gameCamera)return;float aspect=Screen.width/(float)Mathf.Max(1,Screen.height);gameCamera.orthographicSize=Mathf.Max(9,5.2f/aspect);
 if(State!=GameState.Playing){aim.Refresh(board,launcher.origin,launcher.origin+Vector2.up,false);return;}
 input.Sample();var target=gameCamera.ScreenToWorldPoint(input.Pointer);aim.Refresh(board,launcher.origin,target,true);
 if(input.ShootPressed&&target.y>launcher.origin.y+.7f&&input.Pointer.y<Screen.height*.87f)Shoot(aim.Direction);
 }
 public void Shoot(Vector2 direction){if(physicsGame&&physicsGame.Initialized){physicsGame.Shoot(direction);return;}if(State!=GameState.Playing)return;State=GameState.Resolving;if(!infiniteShots)Shots--;score.BeginShot();audioManager.Play(SoundEvent.Shoot);StartCoroutine(Shot(direction));}
 IEnumerator Shot(Vector2 direction){var flying=currentView;currentView=null;Vector2 landing=default;Vector2Int? contact=null;
 var projectile=flying.gameObject.AddComponent<ProjectileCat>();yield return projectile.Fly(board,flying,direction,launcher.projectileSpeed,audioManager,(p,c)=>{landing=p;contact=c;});Destroy(flying.gameObject);
 if(!board.Snap(landing,contact,out var cell)){Finish(false,"NoSnapSpace");yield break;}board.mechanics?.Hit(contact);board.Add(cell,launcher.Current);audioManager.Play(SoundEvent.Attach);yield return merges.Resolve(cell);
 if(levels.Complete(score.Score)){Finish(true);yield break;}if(!pressure.Resolve(levels.Current,score.Combo,board,Cat)){Finish(false,"DangerLine");yield break;}foreach(var pair in board.Nodes)if(board.grid.Position(pair.Key).y-board.grid.spacing*.46f<=dangerLine){Finish(false,"DangerLine");yield break;}
 if(Shots<=0&&!infiniteShots){Finish(false,"OutOfShots");yield break;}launcher.Advance();RefreshQueue();State=GameState.Playing;
 }
 void OnMerge(Vector2 at,CatData data){analytics?.Merge(score.Combo);}
 public void Finish(bool win,string reason="Unknown"){if(physicsGame&&physicsGame.Initialized){physicsGame.Complete(win,reason);return;}State=win?GameState.Won:GameState.Lost;FailureReason=win?"":reason;EarnedStars=StarCalculator.Calculate(levels.Current,win,Shots,score.Score);if(win&&levels.Current.useProgression)CampaignProgress.Complete(levels.Current.levelNumber,EarnedStars,levels.Count);analytics?.End(levels.Current,win,Shots,reason,EarnedStars);audioManager.Play(win?SoundEvent.Win:SoundEvent.Lose);}
 public void Pause(){if(physicsGame&&physicsGame.Initialized){physicsGame.Pause();return;}if(State==GameState.Playing){State=GameState.Paused;Time.timeScale=0;}else if(State==GameState.Paused){Time.timeScale=1;State=GameState.Playing;}}
 public void SetPhysicsState(GameState state){State=state;}
 public void ConsumePhysicsShot(){if(!infiniteShots)Shots--;score.BeginShot();}
 public void AddHelperShots(int count){Shots+=Mathf.Max(0,count);}
 public void FinishPhysics(bool win,string reason,int combo,int merges){bool tournament=CozyTournament.Active;if(!tournament)CampaignProgress.State.bestScores[SelectedLevel]=Mathf.Max(CampaignProgress.State.bestScores[SelectedLevel],score.Score);CampaignProgress.Save();State=win?GameState.Won:GameState.Lost;CozyAds.Live.RecordGameEnd();AnalyticsService.GameOver(levels.Current.levelNumber,win,score.Score,Time.realtimeSinceStartup-startedAt,physicsGame?physicsGame.HighestCatLevel:0,win?"win":reason);FailureReason=win?"":reason;var config=levels.campaign.config;Performance=TrophyCalculator.Performance(config.trophies,levels.Current,Shots,score.Score,combo,merges);EarnedStars=TrophyCalculator.Cups(win,Performance,config.trophies);CoinsEarned=win&&!tournament?PlayerCurrency.Award(levels.Current,EarnedStars,config.trophies):0;CozyDaily.RecordFinish(win,EarnedStars,score.Score);if(tournament)CozyTournament.Submit(score.Score);else CoinsEarned+=CozyDaily.ClaimChallenge(SelectedLevel,win);if(win&&!tournament)CampaignProgress.Complete(levels.Current.levelNumber,EarnedStars,levels.Count);else CampaignProgress.Save();analytics.End(levels.Current,win,Shots,reason,EarnedStars);audioManager.Play(win?SoundEvent.Win:SoundEvent.Lose);}
 public void Navigate(string scene){Time.timeScale=1;SceneManager.LoadScene(scene);}void OnDestroy(){if(levels&&levels.Current&&State!=GameState.Won&&State!=GameState.Lost)analytics?.End(levels.Current,false,Shots,"Abandoned",0);Time.timeScale=1;if(merges){merges.CatCreated-=levels.Record;merges.Merged-=OnMerge;}}
 void OnDrawGizmos(){if(Application.isPlaying&&GetComponent<CozyPlayStage>())return;if(!board||!board.grid)return;Gizmos.color=Color.red;Gizmos.DrawLine(new Vector3(board.grid.Left,dangerLine),new Vector3(board.grid.Right,dangerLine));}
}
}





