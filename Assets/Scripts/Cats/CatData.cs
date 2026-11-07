using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Cat")]
public class CatData : ScriptableObject {
[Header("Visual normalization only — no physics changes")][Range(.2f,.6f)]public float bodyRadiusNormalized=.44f;public Vector2 bodyCenterNormalized=new Vector2(.5f,.5f);[Range(.75f,1f)]public float colliderToVisualBodyRatio=.9f;
 public Sprite idleSprite,surprisedSprite,squishSprite,dizzySprite,happySprite,comboSprite;public ReactionSpriteFit[] reactionFits=System.Array.Empty<ReactionSpriteFit>();
 public Sprite Idle=>idleSprite?idleSprite:sprite;
 public Sprite Reaction(CatReaction reaction){Sprite selected=null;switch(reaction){case CatReaction.Surprised:selected=surprisedSprite;break;case CatReaction.Squish:selected=squishSprite;break;case CatReaction.Dizzy:selected=dizzySprite;break;case CatReaction.Happy:selected=happySprite;break;case CatReaction.Combo:selected=comboSprite;break;}return selected?selected:Idle;}
 public int level=1; public string catName; public Sprite sprite; public Color placeholderColor=Color.white; public int mergeScore=100; public CatData nextLevelCat;
}
}

