using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Reaction Balance")]
public class CatReactionBalance:ScriptableObject { [Range(.9f,1.2f)]public float visualSizeMultiplier=1.065f;
 public float mediumImpact=3,strongImpact=9,surprisedDuration=.22f,squishDuration=.15f,dizzyDuration=.35f,happyDuration=.22f,comboDuration=.4f,squashStrength=.085f;
}
}
