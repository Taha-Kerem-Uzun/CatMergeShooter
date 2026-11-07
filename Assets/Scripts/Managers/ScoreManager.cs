using UnityEngine;
namespace CatMerge {
public class ScoreManager : MonoBehaviour {
 public int Score {get;private set;} public int Combo {get;private set;}
 public void ResetScore(){Score=0;Combo=0;} public void BeginShot(){Combo=0;}
 public int AwardPhysics(CatData merged,int combo,PhysicsBalanceConfig config){int points=Mathf.RoundToInt(merged.mergeScore*config.ComboMultiplier(combo));Combo=Mathf.Max(Combo,combo);Score+=points;return points;}
 public void Award(CatData merged,int combo){Combo=Mathf.Max(Combo,combo);Score+=merged.mergeScore*combo;}
 public void Award(CatData merged){Combo++;Score+=merged.mergeScore*Combo;}
}
}

