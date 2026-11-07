using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Cozy Visual Theme")]
public class CozyVisualTheme:ScriptableObject {[Range(0,1)]public float backgroundOpacity=.4f;public Sprite gameBackground;public Color backgroundColor=new Color(1,.91f,.94f),textColor=new Color(.34f,.18f,.27f),panelColor=new Color(1,.97f,.96f),buttonColor=new Color(.94f,.58f,.7f);}
}

