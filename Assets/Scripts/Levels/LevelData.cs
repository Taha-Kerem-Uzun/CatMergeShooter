using System;
using UnityEngine;
namespace CatMerge {
public enum LevelGoalType { CreateCats, Score }
[Serializable]public struct InitialCat {public int column,row,level;public InitialCat(int c,int r,int l){column=c;row=r;level=l;}}
[CreateAssetMenu(menuName="Cat Merge/Level")]
public class LevelData:ScriptableObject {
 public int levelNumber=1,maximumShots=20,targetScore=1500,targetCatLevel=3,targetCatAmount=2;public LevelGoalType goalType;public InitialCat[] initialBoard=Array.Empty<InitialCat>();
 [Header("Progression (legacy levels remain supported)")]public bool useProgression,manualOverride;public int seed=12345,chapterNumber=1;public string lesson;public bool relief,satisfying,milestone,introduction;
 public LevelGoal objective=new LevelGoal();public LevelSpawnProfile spawn=new LevelSpawnProfile();public BoardLayoutData layout=new BoardLayoutData();public LevelBalanceMetrics balance=new LevelBalanceMetrics();public StarThresholds stars=new StarThresholds();public bool pressureEnabled;[Min(4)]public int pressureThreshold=8;public SolutionCertificate solution=new SolutionCertificate();
 [Header("Free physics puzzle") ]public bool overridePressurePattern;public PressureRowPattern pressurePattern;public bool tutorial;[UnityEngine.Serialization.FormerlySerializedAs("missesPerPressureEvent")][Min(1)]public int pressureShotsThreshold=3;public int missesPerPressureEvent {get=>pressureShotsThreshold;set=>pressureShotsThreshold=value;}public bool usePhysics;public PhysicsPuzzleData physicsPuzzle=new PhysicsPuzzleData();
 public string Goal=>useProgression?objective.Description:goalType==LevelGoalType.Score?"Score "+targetScore:"Create "+targetCatAmount+" x Level "+targetCatLevel;
}
}

