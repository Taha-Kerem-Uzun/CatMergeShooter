using System;
using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public class ComboFeedback:MonoBehaviour {
 PhysicsBalanceConfig config;Camera view;ComboTextUI text;readonly List<ParticleSystem> pool=new List<ParticleSystem>();readonly System.Random cosmeticRandom=new System.Random(17031);CozyComboSides sides;CozyRadiantWaves radiance;float echoAt=-1;Vector2 echoPoint;int echoTier;int cursor,burstStyle;float shakeAge;Vector3 cameraOrigin;
 public int PoolCount=>pool.Count;public int LastBurstCount{get;private set;}public int LastCombo{get;private set;}public float LastBurstLifetime{get;private set;}public Vector2 LastBurstPosition{get;private set;}public int ActiveParticleCount{get{int n=0;foreach(var p in pool)if(p)n+=p.particleCount;return n;}}
 static readonly Color[] Palette={new Color(1,.82f,.53f,.82f),new Color(1,.67f,.77f,.8f),new Color(.79f,.72f,.97f,.8f),new Color(.69f,.88f,.77f,.8f),new Color(1,.9f,.7f,.78f)};
 public void Initialize(PhysicsBalanceConfig c,Camera camera){config=c;view=camera;radiance=gameObject.AddComponent<CozyRadiantWaves>();Juice=gameObject.AddComponent<CozyJuice>();discovery=gameObject.AddComponent<CozyDiscoveryBanner>();sides=gameObject.AddComponent<CozyComboSides>();sides.Initialize(GetComponent<GameManager>());cameraOrigin=camera?camera.transform.position:new Vector3(0,0,-10);if(c.comboTextPrefab)text=Instantiate(c.comboTextPrefab,transform).GetComponent<ComboTextUI>();foreach(var prefab in new[]{c.mergeSparklePrefab,c.comboFireworkPrefab,c.bigComboBurstPrefab})if(prefab)for(int i=0;i<(prefab==c.bigComboBurstPrefab?4:2);i++){var ps=Instantiate(prefab,transform).GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);Configure(ps,pool.Count);pool.Add(ps);}}
 void Configure(ParticleSystem ps,int index){ps.useAutoRandomSeed=false;ps.randomSeed=(uint)(817+index);var main=ps.main;main.playOnAwake=false;main.loop=false;main.duration=1.25f;main.startSpeed=0;main.startLifetime=.5f;main.startSize=.07f;main.maxParticles=112;main.simulationSpace=ParticleSystemSimulationSpace.World;main.gravityModifier=.065f;main.useUnscaledTime=false;var emission=ps.emission;emission.enabled=false;emission.SetBursts(Array.Empty<ParticleSystem.Burst>());var shape=ps.shape;shape.enabled=false;
  var color=ps.colorOverLifetime;color.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(.25f,0),new GradientAlphaKey(1,.08f),new GradientAlphaKey(.75f,.45f),new GradientAlphaKey(0,1)});color.color=gradient;
  var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,.45f),new Keyframe(.12f,1),new Keyframe(.6f,.7f),new Keyframe(1,0)));
  var trails=ps.trails;trails.enabled=true;trails.ratio=.3f;trails.lifetime=.1f;trails.dieWithParticles=true;trails.widthOverTrail=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,.4f),new Keyframe(1,0)));var drag=ps.limitVelocityOverLifetime;drag.enabled=true;drag.limit=99;drag.drag=1.8f;drag.multiplyDragByParticleSize=false;drag.multiplyDragByParticleVelocity=false;var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sortingLayerName="Effects";renderer.sortingOrder=10;renderer.renderMode=ParticleSystemRenderMode.Billboard;renderer.trailMaterial=renderer.sharedMaterial;
 }
 float impactAfter,wallAfter;
 // A small upward puff above the launcher; never drawn over the loaded cat.
 public void Shot(Vector2 origin){Accent(origin+Vector2.up*.8f,14,.55f,2.2f,.13f,0,25,155);Juice?.Dust(origin+Vector2.down*.45f,4,.8f);var stage=GetComponent<CozyPlayStage>();if(stage)stage.Recoil();}
 public void Contact(Vector2 point,float force){if(force<3||Time.time<impactAfter)return;impactAfter=Time.time+.16f;Accent(point,10,.5f,2.2f,.14f,1);}
 public void Bank(){if(Time.time<wallAfter)return;wallAfter=Time.time+.2f;var game=GetComponent<GameManager>();if(!game||!game.physicsGame.World)return;foreach(var cat in game.physicsGame.World.Cats)if(cat.airborne){Accent(cat.Body.position,18,.7f,3.2f,.16f,2);break;}}
 public void Charged(Vector2 origin){Accent(origin+Vector2.up*.6f,40,1.2f,3.6f,.2f,3);sides?.Play(2);}
 void Accent(Vector2 point,int count,float life,float speed,float size,int theme,float fromDeg=0,float toDeg=360){
  // Cosmetic cues never interrupt a merge firework that is already alive.
  ParticleSystem chosen=null;foreach(var ps in pool)if(!ps.IsAlive()){chosen=ps;break;}if(!chosen)return;count=Mathf.Min(count,Mathf.Max(0,CozyEffectBudget.ParticleLimit-ActiveParticleCount));if(count==0)return;
  chosen.transform.position=point;chosen.Play();
  // Loose, uneven spray: random angle, speed, size and life per spark so it never reads as a perfect ring.
  float span=(toDeg-fromDeg)*Mathf.Deg2Rad,from=fromDeg*Mathf.Deg2Rad;for(int i=0;i<count;i++){float angle=from+span*((i+R()*.9f)/count);var dir=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0);chosen.Emit(new ParticleSystem.EmitParams{position=(Vector3)point+dir*(.08f+.14f*R()),velocity=dir*speed*(.35f+.75f*R()),startLifetime=life*(.6f+.5f*R()),startSize=size*(.55f+.7f*R()),startColor=Palette[(i+theme)%Palette.Length],randomSeed=(uint)cosmeticRandom.Next(1,int.MaxValue)},1);}
 }
 public void BeginTurn(){if(text)text.ResetCombo();}
 public void StageClear(){if(text)text.Banner("AŞAMA TAMAM!",4);sides?.Play(3);}
 public void PressureWarning(){if(text)text.Pressure();var c=config;if(Juice&&c)Juice.Band(c.left,c.right,c.top,c.pressureWarningDuration+c.pressureDropDuration+c.pressureInsertDuration);ShakeCamera(.06f,.3f);}
 public void TurboLaunch(PhysicsCat cat){
  Burst(3,cat.Body.position,1.5f);
  if(pool.Count==0)return;
  var trail=cat.gameObject.AddComponent<TrailRenderer>();
  trail.sharedMaterial=pool[0].GetComponent<ParticleSystemRenderer>().sharedMaterial;
  trail.sortingLayerName="Effects";
  trail.sortingOrder=8;
  trail.time=.3f;
  trail.startWidth=.72f;
  trail.endWidth=0f;
  trail.startColor=new Color(1f,.62f,.82f,.9f);
  trail.endColor=new Color(.79f,.72f,.97f,0f);
  trail.numCapVertices=4;
  cat.TurboTrail=trail;
 }
 public void TurboImpact(Vector2 point){Burst(5,point,2.7f);radiance.Play(point,5);}
 void Burst(int combo,Vector2 position,float turboScale=0f){if(pool.Count==0)return;ParticleSystem chosen=null;for(int i=0;i<pool.Count;i++){int at=(cursor+i)%pool.Count;if(!pool[at].IsAlive()){chosen=pool[at];cursor=(at+1)%pool.Count;break;}}if(!chosen){chosen=pool[cursor];cursor=(cursor+1)%pool.Count;chosen.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}int tier=Mathf.Clamp(combo,1,5);int count=tier==1?30:tier==2?40:tier==3?52:tier==4?62:72;count=Mathf.Min(count,Mathf.Max(0,CozyEffectBudget.ParticleLimit-ActiveParticleCount));if(count==0)return;float life=tier==1?1.05f:tier==2?1.4f:tier==3?1.7f:tier==4?1.9f:2.1f;float speed=tier==1?2.2f:tier==2?3.2f:tier==3?4f:tier==4?4.7f:5.3f;float size=tier==1?.17f:tier==2?.21f:.25f;if(turboScale>0f){speed*=turboScale;size*=1.65f;}
  int style=burstStyle++%5;chosen.transform.position=position;chosen.Play();float offset=(float)cosmeticRandom.NextDouble()*Mathf.PI*2;
  for(int i=0;i<count;i++){float angle=offset+i*Mathf.PI*2/count+((float)cosmeticRandom.NextDouble()-.5f)*.12f;float velocity=speed*(.35f+.75f*R());Vector2 direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
  Vector2 start=direction*.38f,drift=direction*velocity;
  if(style==1){float petal=.45f+.55f*Mathf.Abs(Mathf.Cos(angle*3));drift*=petal;}
  else if(style==2){start=new Vector2(16*Mathf.Pow(Mathf.Sin(angle),3),13*Mathf.Cos(angle)-5*Mathf.Cos(2*angle)-2*Mathf.Cos(3*angle)-Mathf.Cos(4*angle))*.035f;drift=start*speed;}
  else if(style==3){drift=(direction+new Vector2(-direction.y,direction.x)*1.2f)*velocity;}
  else if(style==4){start=new Vector2(Mathf.Sin(angle)*.7f,0);drift=new Vector2(Mathf.Cos(angle)*speed*.55f,Mathf.Abs(Mathf.Sin(angle))*speed+speed*.55f);}
  var emit=new ParticleSystem.EmitParams{position=position+start,velocity=drift,startLifetime=life*(.85f+.15f*(float)cosmeticRandom.NextDouble()),startSize=size*(.5f+.75f*R()),startColor=Palette[i%Palette.Length],randomSeed=(uint)cosmeticRandom.Next(1,int.MaxValue)};chosen.Emit(emit,1);}
  if(turboScale>0f)return;
  LastBurstCount=count;LastCombo=combo;LastBurstLifetime=life;LastBurstPosition=position;
 }
 public CozyJuice Juice{get;private set;}CozyDiscoveryBanner discovery;float stopUntil,stopScale,stopRestore;
 public void Merge(PhysicsMergeEvent merge,int points){if(text)text.Show(merge,points,config,view);Burst(merge.combo,merge.position);
  int level=merge.result?merge.result.level:1;Juice?.Pop(merge.position,level,merge.combo,merge.born);Nudge(merge.position,merge.combo);sides?.Collect(merge.position,3+Mathf.Min(merge.combo,5));
  if(merge.combo>=3)radiance.Play(merge.position,merge.combo);if(merge.combo>=2){echoAt=Time.time+.17f;echoPoint=merge.position;echoTier=merge.combo;}if(merge.combo>=2)sides?.PlayAt(merge.combo,merge.position);if(merge.combo>=2){Accent(merge.position+Vector2.left*.6f,24,1.35f,2.6f,.2f,2);Accent(merge.position+Vector2.right*.6f,24,1.35f,2.6f,.2f,3);}if(merge.combo>=2){shakeStrength=.035f+.02f*Mathf.Min(merge.combo,5);shakeAge=shakeDuration=.16f+.04f*Mathf.Min(merge.combo,5);}
  // A heartbeat of slow motion sells big chains and high-level cats without stealing control.
  if(merge.combo>=3)HitStop(.05f+.015f*Mathf.Min(merge.combo,6),.22f);else if(level>=6)HitStop(.06f,.3f);}
 // A newly discovered species gets its own banner; called by the controller only when the album gained a cat.
 public void Discovered(CatData cat,Vector2 at){if(!cat)return;discovery?.Show(cat);HitStop(.12f,.25f);Juice?.Pop(at,cat.level,4,null);}
 // Neighbours flinch away from the pop: visual squash/spin only, bodies are untouched.
 void Nudge(Vector2 center,int combo){var game=GetComponent<GameManager>();if(!game||!game.physicsGame||!game.physicsGame.World)return;float reach=2.4f+.25f*Mathf.Min(combo,5);foreach(var cat in game.physicsGame.World.Cats){if(!cat||cat.merging||!cat.Body)continue;Vector2 away=cat.Body.position-center;float d=away.magnitude;if(d<.05f||d>reach)continue;var look=cat.GetComponent<CatVisualController>();if(look)look.Impact(Mathf.Lerp(combo>=3?3.4f:2.6f,.7f,d/reach),away/d);}}
 public void Poof(PhysicsCat cat){if(!cat)return;Juice?.Poof(cat);ShakeCamera(.05f,.18f);}
 public void ShakeCamera(float strength,float duration){if(shakeAge>0&&shakeStrength>strength)return;shakeStrength=strength;shakeAge=shakeDuration=duration;}
 // A soft ribbon behind an ordinary shot; turbo keeps its own wider trail.
 public void FlightTrail(PhysicsCat cat){if(!cat||pool.Count==0||cat.TurboTrail)return;var go=new GameObject("Flight Ribbon");go.transform.SetParent(cat.transform,false);var trail=go.AddComponent<TrailRenderer>();trail.sharedMaterial=pool[0].GetComponent<ParticleSystemRenderer>().sharedMaterial;trail.sortingLayerName="Effects";trail.sortingOrder=2;trail.time=.2f;trail.minVertexDistance=.05f;trail.widthCurve=new AnimationCurve(new Keyframe(0,.5f),new Keyframe(1,0));trail.startColor=new Color(1,.62f,.78f,.7f);trail.endColor=new Color(.8f,.7f,1f,0);trail.numCapVertices=4;cat.TurboTrail=trail;}
 public void HitStop(float seconds,float scale){if(Time.timeScale<=0)return;if(stopUntil<=0){stopRestore=Time.timeScale;stopScale=stopRestore*scale;Time.timeScale=stopScale;}stopUntil=Mathf.Max(stopUntil,Time.unscaledTime+seconds);}
 void Update(){if(stopUntil>0&&Time.unscaledTime>=stopUntil){if(Mathf.Approximately(Time.timeScale,stopScale))Time.timeScale=stopRestore;stopUntil=0;}}
 void OnDestroy(){if(stopUntil>0&&Mathf.Approximately(Time.timeScale,stopScale))Time.timeScale=stopRestore;}
 float R()=>(float)cosmeticRandom.NextDouble();float shakeStrength,shakeDuration=.2f;
 void LateUpdate(){if(echoAt>=0&&Time.time>=echoAt){echoAt=-1;float spread=.8f+Mathf.Min(echoTier,5)*.17f;Accent(echoPoint+Vector2.left*spread,20,1.1f,2.8f,.22f,2);Accent(echoPoint+Vector2.right*spread,20,1.1f,2.8f,.22f,3);}if(!view)return;if(shakeAge>0){shakeAge-=Time.deltaTime;float k=Mathf.Clamp01(shakeAge/shakeDuration);float strength=shakeStrength*k*k;float n=Time.time*38;view.transform.position=cameraOrigin+new Vector3((Mathf.PerlinNoise(n,0)-.5f)*2*strength,(Mathf.PerlinNoise(0,n)-.5f)*2*strength,0);}else view.transform.position=cameraOrigin;}
}
}




