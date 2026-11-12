using System;
using UnityEngine;
namespace CatMerge {
public enum PhysicsPuzzleTemplate {DirectMerge,PushMerge,BankShot,GapShot,DominoPush,ChainSetup,HeavyCatPush,ClusterBreak,Reposition,MultiStageMerge}
[Serializable]public struct PhysicsCatSpawn {public Vector2 position;public int level;public BlockerKind blocker;public int hits;public PhysicsCatSpawn(float x,float y,int l){position=new Vector2(x,y);level=l;blocker=BlockerKind.None;hits=0;}}
[Serializable]public struct PhysicsObstacleSpawn {public Vector2 position,size;}
[Serializable]public class PhysicsPuzzleData {
 public PhysicsPuzzleTemplate template;public PhysicsCatSpawn[] cats=Array.Empty<PhysicsCatSpawn>();public PhysicsObstacleSpawn[] obstacles=Array.Empty<PhysicsObstacleSpawn>();public int[] openingCats=Array.Empty<int>();public Vector2 suggestedDirection=Vector2.up;
 public int minimumMeaningfulActions=1,estimatedMinimumActions=1,expectedMisses,expectedPressureRows,startingBoardMergePotential;public bool oneShotCompletionRisk;public float comboPotential,estimatedDurationSeconds;
 public int parShots=2,parScore=250,parCombo=1,parMerges=1;public float physicsPrecisionRequirement=.1f,pushComplexity,bankShotRequirement,chainSetupComplexity;
 public PhysicsSolutionCertificate certificate=new PhysicsSolutionCertificate();
}
[Serializable]public class PhysicsSolutionCertificate {public int version=1;public bool verified;public string fingerprint;public Vector2[] directions=Array.Empty<Vector2>();public int shotsUsed,score,highestCombo;}
public struct PhysicsMergeEvent {public CatData source,result;public Vector2 position;public int count,combo,turnId;public Transform born;}
}
