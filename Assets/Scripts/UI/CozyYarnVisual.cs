using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public class CozyYarnVisual:MonoBehaviour {
 Material material;
 void Start(){var cat=GetComponent<PhysicsCat>();foreach(var sr in GetComponentsInChildren<SpriteRenderer>())sr.enabled=false;var label=GetComponentInChildren<TextMesh>(true);if(label)label.gameObject.SetActive(false);var yarn=CozyHomeArt.Get("Yarn");if(yarn){var visual=new GameObject("Illustrated yarn ball");visual.transform.SetParent(transform,false);var renderer=visual.AddComponent<SpriteRenderer>();renderer.sprite=yarn;renderer.sortingLayerName="Gameplay";renderer.sortingOrder=15;float scale=.98f/Mathf.Max(yarn.bounds.size.x,yarn.bounds.size.y);visual.transform.localScale=Vector3.one*scale;}}
 void LateUpdate(){var label=GetComponentInChildren<TextMesh>(true);if(label)label.gameObject.SetActive(false);}
 void OnDestroy(){if(material)Destroy(material);}
}
}

