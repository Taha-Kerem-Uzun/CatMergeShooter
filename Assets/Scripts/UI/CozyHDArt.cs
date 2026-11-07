using UnityEngine;
namespace CatMerge {
public class CozyHDArt:ScriptableObject {public Sprite title,play,modal,settings;static CozyHDArt cached;public static CozyHDArt Live=>cached?cached:(cached=Resources.Load<CozyHDArt>("CozyHDArt"));public Sprite Get(string name)=>name=="Title"?title:name=="Play"?play:name=="Modal"?modal:name=="SettingsPanel"?settings:null;}
}
