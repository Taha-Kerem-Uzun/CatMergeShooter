using System;
using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public class ComboFeedback:MonoBehaviour {
 PhysicsBalanceConfig config;Camera view;ComboTextUI text;readonly List<ParticleSystem> pool=new List<ParticleSystem>();readonly System.Random cosmeticRandom=new System.Random(17031);CozyComboSides sides;int cursor;float shakeAge;Vector3 cameraOrigin;
 public int PoolCount=>pool.Count;public int LastBurstCount{get;private set;}public int LastCombo{get;private set;}public float LastBurstLifetime{get;private set;}public Vector2 LastBurstPosition{get;private set;}public int ActiveParticleCount{get{int n=0;foreach(var p in pool)if(p)n+=p.particleCount;return n;}}
 static readonly Color[] Palette={new Color(1,.82f,.53f,.82f),new Color(1,.67f,.77f,.8f),new Color(.79f,.72f,.97f,.8f),new Color(.69f,.88f,.77f,.8f),new Color(1,.9f,.7f,.78f)};
 public void Initialize(PhysicsBalanceConfig c,Camera camera){config=c;view=camera;sides=gameObject.AddComponent<CozyComboSides>();sides.Initialize(GetComponent<GameManager>());cameraOrigin=camera?camera.transform.position:new Vector3(0,0,-10);if(c.comboTextPrefab)text=Instantiate(c.comboTextPrefab,transform).GetComponent<ComboTextUI>();foreach(var prefab in new[]{c.mergeSparklePrefab,c.comboFireworkPrefab,c.bigComboBurstPrefab})if(prefab)for(int i=0;i<(prefab==c.bigComboBurstPrefab?4:2);i++){var ps=Instantiate(prefab,transform).GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);Configure(ps,pool.Count);pool.Add(ps);}}
 void Configure(ParticleSystem ps,int index){ps.useAutoRandomSeed=false;ps.randomSeed=(uint)(817+index);var main=ps.main;main.playOnAwake=false;main.loop=false;main.duration=1.25f;main.startSpeed=0;main.startLifetime=.5f;main.startSize=.07f;main.maxParticles=64;main.simulationSpace=ParticleSystemSimulationSpace.World;main.gravityModifier=.065f;main.useUnscaledTime=false;var emission=ps.emission;emission.enabled=false;emission.SetBursts(Array.Empty<ParticleSystem.Burst>());var shape=ps.shape;shape.enabled=false;
  var color=ps.colorOverLifetime;color.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(.25f,0),new GradientAlphaKey(1,.08f),new GradientAlphaKey(.75f,.45f),new GradientAlphaKey(0,1)});color.color=gradient;
  var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,.45f),new Keyframe(.12f,1),new Keyframe(.6f,.7f),new Keyframe(1,0)));
  var trails=ps.trails;trails.enabled=true;trails.ratio=.55f;trails.lifetime=.22f;trails.dieWithParticles=true;trails.widthOverTrail=new ParticleSystem.MinMaxCurve(.5f);var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sortingLayerName="Effects";renderer.sortingOrder=10;renderer.renderMode=ParticleSystemRenderMode.Billboard;renderer.trailMaterial=renderer.sharedMaterial;
 }
 public void BeginTurn(){if(text)text.ResetCombo();}
 public void PressureWarning(){if(text)text.Pressure();}
 public void TurboLaunch(PhysicsCat cat){
  Burst(3,cat.Body.position,1.5f);
  if(pool.Count==0)return;
  var trail=cat.gameObject.AddComponent<TrailRenderer>();
  trail.sharedMaterial=pool[0].GetComponent<ParticleSystemRenderer>().sharedMaterial;
  trail.sortingLayerName="Effects";
  trail.sortingOrder=8;
  trail.time=.16f;
  trail.startWidth=.43f;
  trail.endWidth=0f;
  trail.startColor=new Color(1f,.62f,.82f,.9f);
  trail.endColor=new Color(.79f,.72f,.97f,0f);
  trail.numCapVertices=4;
  cat.TurboTrail=trail;
 }
 public void TurboImpact(Vector2 point){Burst(5,point,2.7f);}
 void Burst(int combo,Vector2 position,float turboScale=0f){if(pool.Count==0)return;ParticleSystem chosen=null;for(int i=0;i<pool.Count;i++){int at=(cursor+i)%pool.Count;if(!pool[at].IsAlive()){chosen=pool[at];cursor=(at+1)%pool.Count;break;}}if(!chosen){chosen=pool[cursor];cursor=(cursor+1)%pool.Count;chosen.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}int tier=Mathf.Clamp(combo,1,5);int count=tier==1?22:tier==2?34:tier==3?44:tier==4?54:64;float life=tier==1?.82f:tier==2?1.12f:tier==3?1.32f:tier==4?1.45f:1.6f;float speed=tier==1?1.5f:tier==2?2.1f:tier==3?2.6f:tier==4?3.0f:3.4f;float size=tier==1?.16f:tier==2?.21f:.26f;if(turboScale>0f){speed*=turboScale;size*=1.65f;}
  chosen.transform.position=position;chosen.Play();float offset=(float)cosmeticRandom.NextDouble()*Mathf.PI*2;
  for(int i=0;i<count;i++){float angle=offset+i*Mathf.PI*2/count+((float)cosmeticRandom.NextDouble()-.5f)*.12f;float velocity=speed*(i%3==0?.42f:.82f+.18f*(float)cosmeticRandom.NextDouble());var emit=new ParticleSystem.EmitParams{position=position+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*(tier==1?.34f:.38f)*1.065f,velocity=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*velocity,startLifetime=life*(.85f+.15f*(float)cosmeticRandom.NextDouble()),startSize=size*(.7f+.3f*(float)cosmeticRandom.NextDouble()),startColor=Palette[i%Palette.Length],randomSeed=(uint)cosmeticRandom.Next(1,int.MaxValue)};chosen.Emit(emit,1);}
  if(turboScale>0f)return;
  LastBurstCount=count;LastCombo=combo;LastBurstLifetime=life;LastBurstPosition=position;
 }
 public void Merge(PhysicsMergeEvent merge,int points){if(text)text.Show(merge,points,config,view);Burst(merge.combo,merge.position);sides?.Play(merge.combo);if(merge.combo>=config.confettiComboThreshold)shakeAge=config.comboShakeDuration*.65f;}
 void LateUpdate(){if(!view)return;if(shakeAge>0){shakeAge-=Time.deltaTime;float strength=config.comboShakeStrength*.5f*Mathf.Clamp01(shakeAge/config.comboShakeDuration);view.transform.position=cameraOrigin+new Vector3(Mathf.Sin(Time.time*61)*strength,Mathf.Cos(Time.time*47)*strength,0);}else view.transform.position=cameraOrigin;}
}
}


