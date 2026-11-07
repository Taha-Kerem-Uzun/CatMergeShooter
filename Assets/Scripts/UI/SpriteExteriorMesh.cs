using UnityEngine;
namespace CatMerge {
// Import-time silhouette data; the original opaque PNG stays byte-for-byte intact.
public class SpriteExteriorMesh:ScriptableObject {
 public Sprite sprite;public Vector2[] normalizedVertices=System.Array.Empty<Vector2>();public int[] triangles=System.Array.Empty<int>();
}
}
