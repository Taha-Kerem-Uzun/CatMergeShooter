using UnityEngine;
namespace CatMerge {
public class CozyPlayArt:ScriptableObject {public Sprite background;public Sprite[] sprites;public Sprite Get(string name){var hd=CozyHDArt.Live?CozyHDArt.Live.Get(name):null;return hd?hd:System.Array.Find(sprites,s=>s&&s.name==name);}static CozyPlayArt cached;public static CozyPlayArt Live=>cached?cached:(cached=Resources.Load<CozyPlayArt>("CozyPlayArt"));}
}
