using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public enum PressureRowPattern { LeftCluster, CenterCluster, RightCluster, Alternating, Scattered, NearMatching, PressureWall }
public sealed class PressureInsertion {
 readonly PhysicsCatWorld world;readonly LevelData level;readonly WeightedCatBag bag;readonly List<PhysicsCat> incoming=new List<PhysicsCat>(),board=new List<PhysicsCat>();readonly List<Vector2> starts=new List<Vector2>(),boardStarts=new List<Vector2>();readonly List<int> deferred=new List<int>();
 public bool Active {get;private set;}public int Events {get;private set;}public int AddedCats {get;private set;}public PressureRowPattern Pattern {get;private set;}public bool Warning=>Active&&age<world.config.pressureWarningDuration;public bool Dropping=>Active&&dropStarted&&!dropFinished;float age;bool dropStarted,dropFinished,spawned;
 public PressureInsertion(PhysicsCatWorld w,LevelData l){world=w;level=l;bag=new WeightedCatBag(l.spawn,l.seed^0x4a731);}
 // Level 1 is the first-session tutorial: no pressure rows there.
 public bool Enabled => world.config.addRowOnMiss&&level.pressureEnabled&&level.levelNumber>1;
 public int MissesUntilRow {
  get {
   // Misses allowed before a new row. Early levels are forgiving; very late levels alternate 2,1 for tension.
   int n=level.levelNumber;int baseline=Mathf.Max(level.missesPerPressureEvent>0?level.missesPerPressureEvent:world.config.missesPerPressureEvent,n<=8?3:2);
   return Mathf.Max(1,baseline-(n>120&&Events%2==1?1:0));
  }
 }
 public bool Begin(){if(world.Cats.Count>=world.config.BoardCapacity-1)return false;Active=true;age=0;incoming.Clear();starts.Clear();board.Clear();boardStarts.Clear();dropStarted=dropFinished=spawned=false;Pattern=level.overridePressurePattern?level.pressurePattern:(PressureRowPattern)((level.levelNumber<=10?Events%3:(level.seed+Events)%6));Events++;return true;}
 void Spawn(){int requested=Pattern==PressureRowPattern.PressureWall?Mathf.FloorToInt((world.config.right-world.config.left-1)/1.05f):world.config.PressureCount(level.levelNumber);int count=Mathf.Min(requested,world.config.BoardCapacity-1-world.Cats.Count);float spacing=1.05f,center=Pattern==PressureRowPattern.LeftCluster?-2.5f:Pattern==PressureRowPattern.RightCluster?2.5f:0;if(Pattern==PressureRowPattern.NearMatching&&level.overridePressurePattern){var match=world.Cats.Find(c=>level.spawn.Useful(c.Node.Data.level));if(match)center=Mathf.Clamp(match.Body.position.x,world.config.left+count*spacing*.5f,world.config.right-count*spacing*.5f);}
 for(int i=0;i<count;i++){float x=Pattern==PressureRowPattern.Scattered||Pattern==PressureRowPattern.Alternating?Mathf.Lerp(world.config.left+.6f,world.config.right-.6f,(i+.5f)/count):center+(i-(count-1)*.5f)*spacing;var cat=world.Spawn(ChooseLevel(x,i),new Vector2(x,world.config.top+.65f));if(!cat)break;cat.Role=PhysicsCatRole.PressureIncoming;cat.Body.bodyType=RigidbodyType2D.Kinematic;if(world.TopBoundary)Physics2D.IgnoreCollision(cat.Circle,world.TopBoundary,true);incoming.Add(cat);starts.Add(cat.Body.position);AddedCats++;}}
 bool WouldTriple(int candidate,float x,int index){int nearby=0;foreach(var c in world.Cats)if(c.Node.Data.level==candidate&&c.Role!=PhysicsCatRole.PressureIncoming&&Vector2.Distance(c.Body.position,new Vector2(x,world.config.top-1))<world.config.catDiameter*1.5f)nearby++;if(index>0&&incoming[index-1].Node.Data.level==candidate)nearby++;if(index>1&&incoming[index-2].Node.Data.level==candidate)nearby++;return nearby>=2;}
 int ChooseLevel(float x,int index){for(int i=0;i<deferred.Count;i++)if(!WouldTriple(deferred[i],x,index)){int chosen=deferred[i];deferred.RemoveAt(i);return chosen;}for(int draw=0;draw<6;draw++){int chosen=bag.Next();if(!WouldTriple(chosen,x,index))return chosen;deferred.Add(chosen);}int fallback=deferred[0];deferred.RemoveAt(0);return fallback;}
 public void Tick(float dt){if(!Active)return;age+=dt;float warning=world.config.pressureWarningDuration;if(age<warning)return;if(!dropStarted){dropStarted=true;world.SuppressMerges=true;foreach(var c in world.Cats)if(c.Role==PhysicsCatRole.BoardActive&&!c.merging){board.Add(c);boardStarts.Add(c.Body.position);}}
 if(!dropFinished){float p=Mathf.Clamp01((age-warning)/Mathf.Max(.01f,world.config.pressureDropDuration));float smooth=p*p*(3-2*p);for(int i=0;i<board.Count;i++)if(board[i]&&!board[i].merging)board[i].Body.MovePosition(boardStarts[i]+Vector2.down*(world.config.pressureDropDistance*smooth));if(p<1)return;dropFinished=true;foreach(var c in board)if(c)c.Body.linearVelocity=Vector2.zero;}
 if(!spawned){Spawn();spawned=true;}float insertion=Mathf.Clamp01((age-warning-world.config.pressureDropDuration)/Mathf.Max(.01f,world.config.pressureInsertDuration));float ease=insertion*insertion*(3-2*insertion);for(int i=0;i<incoming.Count;i++)if(incoming[i])incoming[i].Body.MovePosition(starts[i]+Vector2.down*(1.65f*ease));if(insertion<1)return;
 foreach(var cat in incoming)if(cat){cat.Body.bodyType=RigidbodyType2D.Dynamic;cat.Role=PhysicsCatRole.BoardActive;cat.Body.linearDamping=world.config.settlingDamping;cat.Body.linearVelocity=Vector2.down*world.config.pressurePushSpeed;if(world.TopBoundary)Physics2D.IgnoreCollision(cat.Circle,world.TopBoundary,false);}world.SuppressMerges=false;Active=false;}
}
}
