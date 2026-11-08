using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public enum PhysicsCatRole { Projectile, BoardActive, Merging, Despawning, PressureIncoming }
[RequireComponent(typeof(Rigidbody2D),typeof(CircleCollider2D),typeof(CatNode))]
public class PhysicsCat:MonoBehaviour {
 public Rigidbody2D Body {get;private set;}public CircleCollider2D Circle {get;private set;}public CatNode Node {get;private set;}public PhysicsCatWorld World {get;private set;}
 public PhysicsCatRole Role=PhysicsCatRole.BoardActive;public float DangerAge;
 public int runtimeId;public BlockerKind blocker;public int protectionHits,lineage;public bool merging,airborne,enteredBoard;public float FlightAge;public readonly HashSet<PhysicsCat> contacts=new HashSet<PhysicsCat>();
 public float Radius=>Circle.radius*Mathf.Abs(transform.lossyScale.x);public bool CanMerge=>Role!=PhysicsCatRole.PressureIncoming&&Role!=PhysicsCatRole.Despawning&&!merging&&blocker==BlockerKind.None&&Node.Data.nextLevelCat;
 void Awake(){Body=GetComponent<Rigidbody2D>();Circle=GetComponent<CircleCollider2D>();Node=GetComponent<CatNode>();}
 public void Configure(PhysicsCatWorld world,CatData data,Vector2 position,BlockerKind protection=BlockerKind.None,int hits=0){World=world;Node.Configure(data,world.fallbackSprite,world.config.catDiameter);transform.position=position;blocker=protection;protectionHits=hits;gameObject.layer=world.catLayer;Body.bodyType=RigidbodyType2D.Dynamic;Body.gravityScale=world.config.gravityScale;Body.linearDamping=world.config.linearDamping;Body.angularDamping=world.config.angularDamping;Body.mass=world.config.Mass(data.level);Body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;Body.interpolation=RigidbodyInterpolation2D.Interpolate;Body.constraints=world.config.freezeRotation?RigidbodyConstraints2D.FreezeRotation:RigidbodyConstraints2D.None;Circle.radius=.5f;Circle.sharedMaterial=world.CatMaterial;enteredBoard=position.y-Radius>world.config.dangerLine;if(blocker==BlockerKind.Crate)gameObject.AddComponent<CozyYarnVisual>();Label();}
 public bool TurboFlight {get;private set;}
 public TrailRenderer TurboTrail {get;set;}
 public void Launch(Vector2 direction,bool turbo=false){CozyCosmeticStage.DecorateShot(transform);Role=PhysicsCatRole.Projectile;airborne=true;TurboFlight=turbo;FlightAge=0;Body.linearDamping=World.config.flightDamping;Body.linearVelocity=direction.normalized*World.config.launchSpeed*(turbo?1.8f:1f);Body.WakeUp();}
 public void Land(){if(TurboTrail)TurboTrail.emitting=false;CozyCosmeticStage.Land(transform);airborne=false;TurboFlight=false;Body.linearDamping=World.config.linearDamping;}
 public void Damage(){if(blocker==BlockerKind.None)return;protectionHits--;if(protectionHits<=0){if(blocker==BlockerKind.Crate){World.ClearCrate(this);return;}blocker=BlockerKind.None;}Label();}
 void Label(){var label=GetComponentInChildren<TextMesh>(true);if(label){label.gameObject.SetActive(!Node.Data.sprite||blocker!=BlockerKind.None);label.transform.localPosition=Node.Data.sprite?new Vector3(0,-.42f,-.01f):Vector3.zero;label.text=Node.Data.level+(blocker==BlockerKind.None?"":blocker==BlockerKind.Crate?" B":blocker==BlockerKind.Locked?" K":" I"+protectionHits);label.characterSize=blocker==BlockerKind.None?.1f:.065f;}}
 void OnCollisionEnter2D(Collision2D collision){var other=collision.collider.GetComponent<PhysicsCat>();if(other){contacts.Add(other);if(World.ActiveTurn&&(TurboFlight||other.TurboFlight))World.SpreadTurboImpact(collision.GetContact(0).point);Land();other.Land();if(World.ActiveTurn&&runtimeId<other.runtimeId&&collision.relativeVelocity.magnitude>.5f){Damage();if(other)other.Damage();}GetComponent<CatVisualController>()?.Impact(collision.relativeVelocity.magnitude,collision.GetContact(0).normal);World?.Impact(collision.GetContact(0).point,collision.relativeVelocity.magnitude);}else{GetComponent<CatVisualController>()?.Impact(collision.relativeVelocity.magnitude,collision.GetContact(0).normal);World?.WallHit();if(collision.collider.name=="Top Boundary"){if(TurboFlight)World.SpreadTurboImpact(collision.GetContact(0).point);Land();}}}
 void OnCollisionStay2D(Collision2D collision){var other=collision.collider.GetComponent<PhysicsCat>();if(other)contacts.Add(other);}
 void OnCollisionExit2D(Collision2D collision){var other=collision.collider.GetComponent<PhysicsCat>();if(other)contacts.Remove(other);}
 void OnDestroy(){foreach(var other in contacts)if(other)other.contacts.Remove(this);}
}
}




