using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Menu Art")]
public class CozyMenuArt:ScriptableObject {
 public SpriteExteriorMesh[] exteriorMeshes=System.Array.Empty<SpriteExteriorMesh>();
 public Sprite background,mascots,logo,play,levels,settings,trophy,coin,settingsIcon,home,soundOn,soundOff,heart,paw;
 public Color ink=new Color(.34f,.17f,.25f),panel=new Color(1,.9f,.94f,.96f);
}
}
