using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Game Balance Config")]
public class GameBalanceConfig:ScriptableObject {
 [Range(1,400)]public int levelCount=400;public int generationSeed=74219;public DifficultyProfile difficulty;public PhysicsBalanceConfig physics;public TrophyBalanceConfig trophies;public VictoryPresentationConfig victory;[Range(1,10)]public int maximumAdjustments=10;[Range(1,16)]public int solverBeamWidth=5;[Range(10,120)]public int solverShotLimit=45;public int minimumShotsEarly=18,minimumShotsLate=16;public float difficultyTolerance=4;
}
}


