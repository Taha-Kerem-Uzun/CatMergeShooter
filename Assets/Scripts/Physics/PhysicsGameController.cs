using UnityEngine;
namespace CatMerge {
public class PhysicsGameController:MonoBehaviour {
 public PhysicsCat catPrefab;public GameManager game;public PhysicsCatWorld World {get;private set;}public PhysicsAimController aim;public int TotalMerges {get;private set;}public int HighestCombo {get;private set;}public int Pressure {get;private set;}
 public PressureInsertion Insertion {get;private set;}public bool Initialized {get;private set;}public bool ObjectiveSatisfied=>game.levels.Complete(game.score.Score);
 const float PlaySpeed = 1.2f;
 public bool TurboAvailable { get; private set; }
 public bool TurboArmed { get; private set; }
 public CozyPawStreak PawStreak { get; } = new CozyPawStreak();
 public int PressureThreshold => Insertion.MissesUntilRow;
 public void ToggleTurbo(){
  if(TurboAvailable && game.State == GameState.ReadyToAim) TurboArmed = !TurboArmed;
 }
 float quietTime;bool pressureApplied,projectilesPromoted;GameState pausedState;CatNode currentPreview,nextPreview;Camera cameraView;ComboFeedback comboFeedback;
 public void Initialize(GameManager owner){game=owner;var balance=game.levels.campaign.config;var errors=PhysicsLevelValidator.Validate(game.levels.Current,true,balance.physics);if(errors.Count>0)throw new System.InvalidOperationException(string.Join(";",errors));Time.fixedDeltaTime=balance.physics.fixedTimestep;game.dangerLine=balance.physics.dangerLine;cameraView=Camera.main;cameraView.transform.position=new Vector3(0,balance.physics.gameplayCameraOffsetY,-10);game.input.releaseToShoot=true;game.launcher.Configure(game.levels.Current);game.launcher.ResetQueue();var go=new GameObject("Free Physics Arena");World=go.AddComponent<PhysicsCatWorld>();World.config=balance.physics;World.catPrefab=catPrefab;World.fallbackSprite=game.board.fallbackSprite;World.Initialize(game.levels.Current);World.Merged+=OnMerge;World.CrateCleared+=()=>game.levels.Progress.blockers++;World.Impacted+=(p,strength)=>{if(strength>2)game.audioManager.Play(SoundEvent.Attach);};World.Bounced+=()=>game.audioManager.Play(SoundEvent.Bounce);Insertion=new PressureInsertion(World,game.levels.Current);comboFeedback=game.gameObject.AddComponent<ComboFeedback>();comboFeedback.Initialize(World.config,cameraView);World.TurboImpacted+=comboFeedback.TurboImpact;aim=game.launcher.gameObject.AddComponent<PhysicsAimController>();aim.Initialize(World);Previews();game.SetPhysicsState(GameState.ReadyToAim);Initialized=true;Time.timeScale=PlaySpeed;game.gameObject.AddComponent<CozyHelperHUD>().game=game;game.gameObject.AddComponent<CozyPlayStage>().game=game;game.gameObject.AddComponent<CozyCosmeticStage>();game.gameObject.AddComponent<CozyGameHUD>().game=game;}
 CatNode Preview(CatData data,Vector2 position,float scale){var node=Instantiate(game.board.catPrefab,position,Quaternion.identity);node.Configure(data,game.board.fallbackSprite,scale);CozyCosmeticStage.DecorateShot(node.transform);return node;}
 public void RefreshHelperPreviews(){Previews();}
 void Previews(){if(currentPreview)Destroy(currentPreview.gameObject);if(nextPreview)Destroy(nextPreview.gameObject);currentPreview=Preview(game.launcher.Current,game.launcher.origin,World.config.currentPreviewDiameter);nextPreview=Preview(game.launcher.Next,game.launcher.origin+Vector2.left*2,World.config.currentPreviewDiameter*World.config.nextPreviewRatio);}
 void Update(){if(!Initialized)return;float aspect=Screen.width/(float)Mathf.Max(1,Screen.height);cameraView.orthographicSize=Mathf.Max(9,5.2f/aspect);if(game.State!=GameState.ReadyToAim){aim.Refresh(game.launcher.origin,game.launcher.origin+Vector2.up,false);return;}if(CozySceneTransition.Busy)return;game.input.Sample();if(UnityEngine.EventSystems.EventSystem.current&&UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(Input.touchCount>0?Input.GetTouch(0).fingerId:-1))return;var target=cameraView.ScreenToWorldPoint(game.input.Pointer);aim.Refresh(game.launcher.origin,target,game.aim.showAimRay);if(game.input.ShootPressed&&target.y>game.launcher.origin.y+.7f&&game.input.Pointer.y<Screen.height*.87f)Shoot(aim.Direction);}
 public void Shoot(Vector2 direction){if(!Initialized||game.State!=GameState.ReadyToAim||direction.y<.15f)return;var cat=World.Spawn(game.launcher.Current.level,game.launcher.origin);if(!cat)return;game.ConsumePhysicsShot();quietTime=0;pressureApplied=false;projectilesPromoted=false;World.BeginTurn();cat.Launch(direction,TurboArmed);if(TurboArmed){comboFeedback.TurboLaunch(cat);TurboAvailable=false;TurboArmed=false;PawStreak.Consume();}if(currentPreview)Destroy(currentPreview.gameObject);game.audioManager.Play(cat.TurboFlight?SoundEvent.TurboShoot:SoundEvent.Shoot);comboFeedback.BeginTurn();game.SetPhysicsState(GameState.ProjectileFlying);}
 void FixedUpdate(){if(!Initialized||game.State==GameState.Paused||game.State==GameState.Won||game.State==GameState.Lost||game.State==GameState.ReadyToAim)return;
 World.Tick(Time.fixedDeltaTime);Insertion.Tick(Time.fixedDeltaTime);game.SetPhysicsState(World.IsMerging?GameState.ResolvingMerge:World.Cats.Exists(c=>c.airborne)?GameState.ProjectileFlying:GameState.ResolvingPhysics);
 if(Insertion.Active){quietTime=0;World.ResetDangerConfirmation();return;}quietTime=World.Settled()?quietTime+Time.fixedDeltaTime:0;if(World.TurnAge<World.config.minimumResolveTime||quietTime<Mathf.Min(.12f,World.config.settledDuration)){World.ResetDangerConfirmation();return;}
 if(!projectilesPromoted){World.PromoteProjectiles();projectilesPromoted=true;}
 if(!pressureApplied){pressureApplied=true;if(World.MergeCount==0&&Insertion.Enabled){Pressure++;if(Pressure>=PressureThreshold){Pressure=0;if(Insertion.Begin()){comboFeedback.PressureWarning();quietTime=0;return;}}}}
 // The complete chain and any miss insertion settle before win/fail evaluation.
 game.SetPhysicsState(GameState.CheckingGoal);
 if(World.Danger()){if(World.ConfirmDanger(Time.fixedDeltaTime))Complete(false,"SETTLED_BOARD_CROSSED_DANGER_LINE");return;}
 World.ConfirmDanger(Time.fixedDeltaTime);
 if(ObjectiveSatisfied){Complete(true);return;}
 if(World.Cats.Count>=World.config.maximumCats){Complete(false,"BoardFull");return;}if(game.Shots<=0&&!game.infiniteShots){Complete(false,"OutOfShots");return;}World.EndTurn();if(PawStreak.Resolve(World.MergeCount>0))TurboAvailable=true;game.launcher.Advance();Previews();game.SetPhysicsState(GameState.ReadyToAim);
 }
 void OnMerge(PhysicsMergeEvent result){int points=game.score.AwardPhysics(result.source,result.combo,World.config);game.levels.Record(result.result);game.levels.Progress.cleared[result.source.level]+=result.count;game.levels.Progress.highestCombo=Mathf.Max(game.levels.Progress.highestCombo,result.combo);game.analytics.Merge(result.combo);game.levels.Progress.totalMerges=++TotalMerges;HighestCombo=Mathf.Max(HighestCombo,result.combo);game.audioManager.Play(result.combo>=4?SoundEvent.ComboBig:result.combo==3?SoundEvent.Combo3:result.combo==2?SoundEvent.Combo2:SoundEvent.Merge);var feedback=game.GetComponent<GameFeedback>();if(feedback)feedback.PlayPhysicsMerge(result.position,result.result);comboFeedback.Merge(result,points);}
 public void Complete(bool win,string reason=""){if(game.State==GameState.Won||game.State==GameState.Lost)return;World.Freeze();Time.timeScale=1;game.FinishPhysics(win,reason,HighestCombo,TotalMerges);}
 public void Pause(){if(game.State==GameState.Paused){Time.timeScale=PlaySpeed;game.SetPhysicsState(pausedState);return;}if(game.State==GameState.Won||game.State==GameState.Lost)return;pausedState=game.State;Time.timeScale=0;game.SetPhysicsState(GameState.Paused);}
 void OnDestroy(){if(World){World.Merged-=OnMerge;World.TurboImpacted-=comboFeedback.TurboImpact;}if(currentPreview)Destroy(currentPreview.gameObject);if(nextPreview)Destroy(nextPreview.gameObject);}
}
}

