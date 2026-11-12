using UnityEngine;
namespace CatMerge {
public enum MergeRule { BestThree, EntireContactGroup }
[CreateAssetMenu(menuName="Cat Merge/Physics Balance")]
public class PhysicsBalanceConfig:ScriptableObject {
 [Header("Motion")][Min(.005f)]public float fixedTimestep=.01f;public float catDiameter=.92f,launchSpeed=22,gravityScale=0,linearDamping=6,flightDamping=.015f,angularDamping=12,maxVelocity=24,catBounce=.02f,wallBounce=.82f,friction=.25f;
 public float[] masses={1,1.1f,1.22f,1.36f,1.52f,1.7f};public bool freezeRotation=true;
 [Header("Contact merge") ]public MergeRule mergeRule=MergeRule.BestThree;public float mergeContactDuration=.2f,maxMergeVelocity=.85f,contactSkin=.045f,mergeAnimationDuration=.14f,inheritedVelocity=.18f;
 [Header("Local stabilization: force only, no positional snap") ]public float attractionRange=.22f,attractionStrength=25f;
 [Header("Turn settling") ]public float settledVelocityThreshold=.16f,settledDuration=.18f,settledFraction=.95f,minimumResolveTime=.3f,boostDampingAfter=1.1f,settlingDamping=14,flightTimeout=1.6f,maximumResolveTime=4,settlingBrake=8;
 [Header("Arena") ]public float left=-4.75f,right=4.75f,top=7.1f,dangerLine=-4.6f;[Range(15,60)]public int maximumCats=40;public float pressureDisplacement=.75f;
 [Header("Ineffective-shot pressure") ]public bool addRowOnMiss=true;public int missesPerPressureEvent=2,earlyPressureSpawnCount=3,midPressureSpawnCount=5,latePressureSpawnCount=6;public float gameplayCameraOffsetY=.6f,currentPreviewDiameter=1.12f,nextPreviewRatio=.7f;public float pressureDropDistance=.69f,pressureDropDuration=.32f;public int confettiComboThreshold=3;public float postBouncePreviewDiameters=1.1f,aimMainOpacity=.65f,aimBounceOpacity=.3f;public float pressureWarningDuration=.45f,pressureInsertDuration=.8f,pressurePushSpeed=1.1f;
 [Header("Safe exits and confirmed danger") ]public float projectileBottomExitY=-7.3f,dangerConfirmDuration=.5f;
 public GameObject comboTextPrefab,mergeSparklePrefab,comboFireworkPrefab,bigComboBurstPrefab;
 [Header("Combo rewards") ]public float[] comboScoreMultipliers={1,1.5f,2,2.5f,3};public int comboVfxThreshold=2,fireworkComboThreshold=4;public float comboShakeStrength=.025f,comboShakeDuration=.14f;public string[] comboLabels={"COMBO", "GREAT COMBO", "AMAZING", "BIG COMBO"};
 [Header("Pacing targets: 1 / 2-5 / 6-10 / 11-30 / 31+") ]public int[] minimumActionsByLevelRange={1,3,5,6,6};
 // Hard cap on cats in play. Kept above maximumCats so the visible danger line, not a hidden counter, ends most runs.
 public int BoardCapacity=>maximumCats+12;
 public int PressureCount(int number)=>number<=30?earlyPressureSpawnCount:number<=120?4:number<=220?midPressureSpawnCount:latePressureSpawnCount;
 public float ComboMultiplier(int combo)=>comboScoreMultipliers[Mathf.Clamp(combo-1,0,comboScoreMultipliers.Length-1)];
 public float Mass(int level)=>masses[Mathf.Clamp(level-1,0,masses.Length-1)];
}
}

