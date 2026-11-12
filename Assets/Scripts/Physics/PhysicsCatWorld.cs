using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace CatMerge {
public class PhysicsCatWorld:MonoBehaviour {
 const float FastSlideSpeed = 13.5f;
 public PhysicsBalanceConfig config;public PhysicsCat catPrefab;public Sprite fallbackSprite;public int catLayer=8,arenaLayer=9;public bool manualSimulation;
 public readonly List<PhysicsCat> Cats=new List<PhysicsCat>();public PhysicsMaterial2D CatMaterial {get;private set;}public PhysicsMaterial2D WallMaterial {get;private set;}
 public event Action<PhysicsMergeEvent> Merged;public event Action<Vector2,float> Impacted;public event Action CrateCleared;public event Action<Vector2> CrateBurst;public event Action<Vector2,float,int> MergeStarted;public event Action Bounced;
 public int TurnId {get;private set;}int reservedMerges;
 public bool SuppressMerges;public bool ActiveTurn;public float TurnAge {get;private set;}public int MergeCount {get;private set;}public int HighestCombo {get;private set;}public int BounceCount {get;private set;}public bool IsMerging=>transactions.Count>0;
 readonly HashSet<PhysicsCat> seenCats=new HashSet<PhysicsCat>();
 readonly HashSet<PhysicsCat> groupVisited=new HashSet<PhysicsCat>();
 readonly List<PhysicsCat> groupBuffer=new List<PhysicsCat>(40);
 readonly HashSet<string> retainedKeys=new HashSet<string>();
 readonly List<string> expiredKeys=new List<string>();
 readonly Dictionary<(int,int,int),string> tripletKeys=new Dictionary<(int,int,int),string>();
 readonly Dictionary<string,float> candidates=new Dictionary<string,float>();readonly List<MergeTransaction> transactions=new List<MergeTransaction>();CatData[] catalog;int nextId;readonly List<Material> boundaryMaterials=new List<Material>();readonly List<GameObject> puzzleBoundaries=new List<GameObject>();public BoxCollider2D TopBoundary {get;private set;}public int PuzzleObstacleCount=>puzzleBoundaries.Count;
 class MergeTransaction {public PhysicsCat[] cats;public Vector2[] start;public Vector2 center,velocity;public CatData source;public float age,duration;public int combo;}
 public void Initialize(LevelData level){catalog=Resources.LoadAll<CatData>("Cats");var zone=new GameObject("TopSpawnZone");zone.transform.SetParent(transform);zone.transform.position=new Vector2(0,config.top+.65f);CatMaterial=new PhysicsMaterial2D("Cat Arcade") {bounciness=config.catBounce,friction=config.friction};WallMaterial=new PhysicsMaterial2D("Bank Shot Walls"){bounciness=config.wallBounce,friction=0};Boundary("Left Wall",new Vector2(config.left-.25f,1),new Vector2(.5f,18));Boundary("Right Wall",new Vector2(config.right+.25f,1),new Vector2(.5f,18));Boundary("Top Boundary",new Vector2(0,config.top+.25f),new Vector2(config.right-config.left+1,.5f));RebuildObstacles(level);foreach(var spawn in level.physicsPuzzle.cats)Spawn(spawn.level,spawn.position,spawn.blocker,spawn.hits);}
 void Boundary(string name,Vector2 position,Vector2 size){var go=new GameObject(name);go.transform.SetParent(transform);go.transform.position=position;go.layer=arenaLayer;var collider=go.AddComponent<BoxCollider2D>();collider.size=size;collider.sharedMaterial=WallMaterial;if(name=="Top Boundary")TopBoundary=collider;if(name=="Puzzle Deflector")puzzleBoundaries.Add(go);if(!manualSimulation){var line=go.AddComponent<LineRenderer>();if(boundaryMaterials.Count==0)boundaryMaterials.Add(new Material(Shader.Find("Sprites/Default")));line.sharedMaterial=boundaryMaterials[0];line.startWidth=line.endWidth=.055f;line.sortingLayerName="Gameplay";line.sortingOrder=-10;line.startColor=line.endColor=new Color(.76f,.45f,.56f);line.positionCount=5;var half=size*.5f;line.SetPositions(new[]{new Vector3(-half.x,-half.y),new Vector3(half.x,-half.y),new Vector3(half.x,half.y),new Vector3(-half.x,half.y),new Vector3(-half.x,-half.y)});line.useWorldSpace=false;}}
 public PhysicsCat Spawn(int level,Vector2 position,BlockerKind blocker=BlockerKind.None,int hits=0){if(Cats.Count>=config.BoardCapacity)return null;var cat=Instantiate(catPrefab,position,Quaternion.identity,transform);cat.name="Physics Cat L"+level;cat.runtimeId=++nextId;cat.Configure(this,Array.Find(catalog,c=>c.level==level),position,blocker,hits);Cats.Add(cat);return cat;}
 void RebuildObstacles(LevelData level){foreach(var obstacle in puzzleBoundaries){if(!obstacle)continue;obstacle.SetActive(false);if(manualSimulation)DestroyImmediate(obstacle);else Destroy(obstacle);}puzzleBoundaries.Clear();foreach(var obstacle in level.physicsPuzzle.obstacles)Boundary("Puzzle Deflector",obstacle.position,obstacle.size);}
 public void ResetPuzzle(LevelData level){EndTurn();SuppressMerges=false;RebuildObstacles(level);foreach(var cat in Cats.ToArray())Despawn(cat);Cats.Clear();candidates.Clear();tripletKeys.Clear();transactions.Clear();foreach(var spawn in level.physicsPuzzle.cats)Spawn(spawn.level,spawn.position,spawn.blocker,spawn.hits);ResetDangerConfirmation();}
 public void BeginTurn(){ActiveTurn=true;TurnId++;reservedMerges=0;TurnAge=0;MergeCount=0;HighestCombo=0;BounceCount=0;candidates.Clear();tripletKeys.Clear();foreach(var cat in Cats)cat.lineage=0;}
 public void Impact(Vector2 point,float strength){Impacted?.Invoke(point,strength);}public void WallHit(){BounceCount++;Bounced?.Invoke();}
 public event Action<Vector2> TurboImpacted;
 public void SpreadTurboImpact(Vector2 center){
  TurboImpacted?.Invoke(center);
  const float radius=2.4f;
  foreach(var cat in Cats){
   if(!cat||cat.merging||cat.Role!=PhysicsCatRole.BoardActive)continue;
   Vector2 offset=cat.Body.position-center;
   float distance=offset.magnitude;
   if(distance>=radius)continue;
   float side=Mathf.Abs(offset.x)>.05f?Mathf.Sign(offset.x):(cat.runtimeId%2==0?1f:-1f);
   float strength=1f-distance/radius;
   cat.Body.linearVelocity+=new Vector2(side*8f,Mathf.Clamp(offset.y,-1f,1f)*2f)*strength;
   cat.Body.WakeUp();
  }
 }
 public void ClearCrate(PhysicsCat cat){if(!Cats.Remove(cat))return;cat.Body.simulated=false;CrateBurst?.Invoke(cat.Body.position);Destroy(cat.gameObject);CrateCleared?.Invoke();}
 public void Tick(float dt){Cats.RemoveAll(c=>!c);if(!ActiveTurn)return;TurnAge+=dt;
 for(int index=0;index<Cats.Count;index++){var cat=Cats[index];if(cat.merging)continue;
 if(cat.Role==PhysicsCatRole.Projectile&&cat.Body.position.y<config.projectileBottomExitY){Despawn(cat);index--;continue;}
 if(cat.Role==PhysicsCatRole.PressureIncoming)continue;if(cat.Body.position.y-cat.Radius>config.dangerLine)cat.enteredBoard=true;if(cat.airborne){cat.FlightAge+=dt;if(cat.FlightAge>config.flightTimeout)cat.Land();}else {
  bool fastSlide=cat.Body.linearVelocity.sqrMagnitude>FastSlideSpeed*FastSlideSpeed;
  cat.Body.linearDamping=TurnAge>config.boostDampingAfter?config.settlingDamping:config.linearDamping*(fastSlide?.5f:1f);
 }cat.Body.linearVelocity=Vector2.ClampMagnitude(cat.Body.linearVelocity,config.maxVelocity*(cat.TurboFlight?1.8f:1f));if(TurnAge>config.maximumResolveTime)cat.Body.linearVelocity=Vector2.MoveTowards(cat.Body.linearVelocity,Vector2.zero,config.settlingBrake*dt);}
 // A local spring closes tiny collision gaps only. It never targets a grid position.
 for(int i=0;i<Cats.Count;i++)for(int j=i+1;j<Cats.Count;j++){var a=Cats[i];var b=Cats[j];if(a.merging||b.merging||a.airborne||b.airborne)continue;Vector2 delta=b.Body.position-a.Body.position;float reach=a.Radius+b.Radius+config.attractionRange;if(delta.sqrMagnitude>=reach*reach)continue;float distance=delta.magnitude;float gap=distance-a.Radius-b.Radius;if(gap>config.contactSkin*.3f&&gap<config.attractionRange&&distance>0){var force=delta/distance*config.attractionStrength*gap;a.Body.AddForce(force);b.Body.AddForce(-force);}}
 AnimateMerges(dt);if(!SuppressMerges)FindCandidates(dt);
 }
 public bool Touching(PhysicsCat a,PhysicsCat b)=>!a.merging&&!b.merging&&((a.Body.position-b.Body.position).sqrMagnitude<=(a.Radius+b.Radius+config.contactSkin)*(a.Radius+b.Radius+config.contactSkin));
 public List<PhysicsCat> Group(PhysicsCat start){
  FillGroup(start);
  return new List<PhysicsCat>(groupBuffer);
 }
 void FillGroup(PhysicsCat start){
  groupBuffer.Clear();
  groupVisited.Clear();
  if(!start||!start.CanMerge)return;
  groupBuffer.Add(start);
  groupVisited.Add(start);
  for(int index=0;index<groupBuffer.Count;index++){
   var cat=groupBuffer[index];
   foreach(var other in Cats){
    if(other.CanMerge&&other.Node.Data.level==start.Node.Data.level&&!groupVisited.Contains(other)&&Touching(cat,other)){
     groupVisited.Add(other);
     groupBuffer.Add(other);
    }
   }
  }
 }
 PhysicsCat[] SelectThree(List<PhysicsCat> group){if(config.mergeRule==MergeRule.EntireContactGroup)return group.ToArray();int bestA=-1,bestB=-1,bestC=-1;float value=float.MaxValue;for(int i=0;i<group.Count;i++)for(int j=i+1;j<group.Count;j++)for(int k=j+1;k<group.Count;k++){var a=group[i];var b=group[j];var c=group[k];int edges=(Touching(a,b)?1:0)+(Touching(a,c)?1:0)+(Touching(b,c)?1:0);if(edges<2)continue;float compact=(a.Body.position-b.Body.position).sqrMagnitude+(a.Body.position-c.Body.position).sqrMagnitude+(b.Body.position-c.Body.position).sqrMagnitude;if(compact<value){value=compact;bestA=i;bestB=j;bestC=k;}}return bestA<0?null:new[]{group[bestA],group[bestB],group[bestC]};}
 void FindCandidates(float dt){seenCats.Clear();retainedKeys.Clear();foreach(var cat in Cats){if(!cat||seenCats.Contains(cat)||!cat.CanMerge)continue;FillGroup(cat);var group=groupBuffer;foreach(var node in group)seenCats.Add(node);if(group.Count<3)continue;var selected=SelectThree(group);if(selected==null)continue;string key=CandidateKey(selected);
 bool followUp=false;
 foreach(var member in selected)followUp|=member.lineage>0;
 float speedLimit=config.maxMergeVelocity*(followUp?1.45f:1f);
 bool tooFast=false;foreach(var member in selected)tooFast|=member.Body.linearVelocity.sqrMagnitude>speedLimit*speedLimit;
 if(tooFast){candidates.Remove(key);continue;}retainedKeys.Add(key);float age=candidates.TryGetValue(key,out var old)?old+dt:dt;candidates[key]=age;if(age>=config.mergeContactDuration*(followUp?.48f:.78f)){Reserve(selected);candidates.Remove(key);}}
 expiredKeys.Clear();foreach(var key in candidates.Keys)if(!retainedKeys.Contains(key))expiredKeys.Add(key);foreach(var key in expiredKeys)candidates.Remove(key);
 }
 string CandidateKey(PhysicsCat[] cats){
  if(cats.Length!=3)return string.Join("/",cats.Select(cat=>cat.runtimeId).OrderBy(id=>id));
  int a=cats[0].runtimeId,b=cats[1].runtimeId,c=cats[2].runtimeId;
  if(a>b){int swap=a;a=b;b=swap;}
  if(b>c){int swap=b;b=c;c=swap;}
  if(a>b){int swap=a;a=b;b=swap;}
  var key=(a,b,c);
  if(!tripletKeys.TryGetValue(key,out string value)){
   value=a+"/"+b+"/"+c;
   tripletKeys.Add(key,value);
  }
  return value;
 }
 void Reserve(PhysicsCat[] cats){var transaction=new MergeTransaction{cats=cats,start=cats.Select(c=>c.Body.position).ToArray(),source=cats[0].Node.Data,combo=++reservedMerges};transaction.duration=config.mergeAnimationDuration*(transaction.combo>1?.62f:.85f);float total=0;foreach(var cat in cats){float mass=cat.Body.mass;total+=mass;transaction.center+=cat.Body.position*mass;transaction.velocity+=cat.Body.linearVelocity*mass;cat.GetComponent<CatVisualController>()?.Play(CatReaction.Happy,transaction.duration);cat.merging=true;cat.Role=PhysicsCatRole.Merging;cat.Body.simulated=false;}transaction.center/=total;transaction.velocity=transaction.velocity/total*config.inheritedVelocity;transactions.Add(transaction);MergeStarted?.Invoke(transaction.center,transaction.duration,transaction.combo);}
 void AnimateMerges(float dt){for(int transactionIndex=0;transactionIndex<transactions.Count;){var t=transactions[transactionIndex];t.age+=dt;float p=Mathf.Clamp01(t.age/t.duration);for(int i=0;i<t.cats.Length;i++){t.cats[i].transform.position=Vector2.Lerp(t.start[i],t.center,p);t.cats[i].transform.localScale=Vector3.one*config.catDiameter*(1-p*.9f);}if(p<1){transactionIndex++;continue;}
 float damageRadius=config.catDiameter*1.8f;for(int i=Cats.Count-1;i>=0;i--){var nearby=Cats[i];if(!nearby.merging&&(nearby.Body.position-t.center).sqrMagnitude<damageRadius*damageRadius)nearby.Damage();}foreach(var cat in t.cats){Cats.Remove(cat);Destroy(cat.gameObject);}var upgraded=Spawn(t.source.level+1,t.center);if(upgraded){var look=upgraded.GetComponent<CatVisualController>();if(look){look.Play(t.combo>=2?CatReaction.Combo:CatReaction.Happy);look.PopIn();}upgraded.lineage=t.combo;upgraded.Body.linearVelocity=t.velocity;}transactions.RemoveAt(transactionIndex);MergeCount++;HighestCombo=Math.Max(HighestCombo,t.combo);Merged?.Invoke(new PhysicsMergeEvent{source=t.source,result=t.source.nextLevelCat,position=t.center,count=t.cats.Length,combo=t.combo,turnId=TurnId,born=upgraded?upgraded.transform:null});}
 }
 public bool Settled(){
  if(TurnAge<1.6f)for(int i=0;i<Cats.Count;i++)for(int j=i+1;j<Cats.Count;j++){
   var a=Cats[i];var b=Cats[j];
   if(a.merging||b.merging)continue;
   float radius=a.Radius+b.Radius;
   float distanceSquared=(a.Body.position-b.Body.position).sqrMagnitude;
   float minimum=radius+config.contactSkin,maximum=radius+config.attractionRange;
   if(distanceSquared>minimum*minimum&&distanceSquared<maximum*maximum)return false;
  }
  if(IsMerging||candidates.Count>0)return false;
  if(Cats.Count==0)return true;
  int quiet=0;
  float threshold=config.settledVelocityThreshold*config.settledVelocityThreshold;
  float limit=config.maxMergeVelocity*config.maxMergeVelocity;
  foreach(var cat in Cats){
   float speed=cat.Body.linearVelocity.sqrMagnitude;
   if(cat.airborne||speed>=limit)return false;
   if(speed<=threshold)quiet++;
  }
  return quiet/(float)Cats.Count>=config.settledFraction;
 }
 public void EndTurn(){ActiveTurn=false;foreach(var c in Cats){if(c.Body.linearVelocity.magnitude<config.settledVelocityThreshold)c.Body.Sleep();}}
 public void Freeze(){ActiveTurn=false;foreach(var c in Cats){c.Body.linearVelocity=Vector2.zero;c.Body.angularVelocity=0;c.Body.simulated=false;}}
 public void Despawn(PhysicsCat cat){cat.Role=PhysicsCatRole.Despawning;Cats.Remove(cat);cat.Body.simulated=false;Destroy(cat.gameObject);}
 public void PromoteProjectiles(){foreach(var c in Cats.ToArray())if(c.Role==PhysicsCatRole.Projectile){if(c.Body.position.y-c.Radius<=config.dangerLine)Despawn(c);else c.Role=PhysicsCatRole.BoardActive;}}
 public void ResetDangerConfirmation(){foreach(var c in Cats)c.DangerAge=0;}
 public bool ConfirmDanger(float dt){bool danger=false;foreach(var c in Cats){bool low=c.Role==PhysicsCatRole.BoardActive&&!c.merging&&c.Body.position.y-c.Radius<=config.dangerLine&&c.Body.linearVelocity.magnitude<=config.settledVelocityThreshold;c.DangerAge=low?c.DangerAge+dt:0;danger|=c.DangerAge>=config.dangerConfirmDuration;}return danger;}
 public bool Danger()=>Cats.Any(c=>!c.merging&&c.Role==PhysicsCatRole.BoardActive&&c.Body.linearVelocity.magnitude<=config.settledVelocityThreshold&&c.Body.position.y-c.Radius<=config.dangerLine);
 void OnDestroy(){foreach(var material in boundaryMaterials)if(material)Destroy(material);if(CatMaterial){if(manualSimulation)DestroyImmediate(CatMaterial);else Destroy(CatMaterial);}if(WallMaterial){if(manualSimulation)DestroyImmediate(WallMaterial);else Destroy(WallMaterial);}}
}
}







