using UnityEngine;
namespace CatMerge {
public class CozyHubArt:ScriptableObject {
 public Sprite background;public Sprite[] sprites;
 public Sprite Get(string name){var hd=CozyHDArt.Live?CozyHDArt.Live.Get(name):null;return hd?hd:System.Array.Find(sprites,s=>s&&s.name==name);}
 static CozyHubArt cached;public static CozyHubArt Live=>cached?cached:(cached=Resources.Load<CozyHubArt>("CozyHubArt"));

}
}

