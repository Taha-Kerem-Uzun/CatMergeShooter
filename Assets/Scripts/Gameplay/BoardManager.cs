using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public class BoardManager : MonoBehaviour {
 public BoardMechanics mechanics; public GridManager grid; public CatNode catPrefab; public Sprite fallbackSprite;
 readonly Dictionary<Vector2Int,CatNode> nodes=new Dictionary<Vector2Int,CatNode>();
 public IReadOnlyDictionary<Vector2Int,CatNode> Nodes=>nodes;
 public void Clear(){foreach(var n in nodes.Values)if(n)Destroy(n.gameObject);nodes.Clear();mechanics?.Modifiers.Clear();}
 public CatNode Add(Vector2Int cell,CatData data){if(!grid.Valid(cell)||nodes.ContainsKey(cell))return null;var n=Instantiate(catPrefab,grid.Position(cell),Quaternion.identity,transform);n.name="Cat L"+data.level+" "+cell;n.Cell=cell;n.Configure(data,fallbackSprite,grid.spacing*.92f);nodes.Add(cell,n);return n;}
 public void Remove(Vector2Int c){if(nodes.TryGetValue(c,out var n)){nodes.Remove(c);Destroy(n.gameObject);}}
 public bool MoveDown(){var moved=new Dictionary<Vector2Int,CatNode>();foreach(var pair in nodes){var cell=pair.Key+Vector2Int.up;if(!grid.Valid(cell))return false;moved.Add(cell,pair.Value);}nodes.Clear();foreach(var pair in moved){pair.Value.Cell=pair.Key;pair.Value.transform.position=grid.Position(pair.Key);nodes.Add(pair.Key,pair.Value);}return true;}
 public CatNode At(Vector2Int c)=>nodes.TryGetValue(c,out var n)?n:null;
 public bool Snap(Vector2 position,Vector2Int? contact,out Vector2Int cell){
 float best=float.MaxValue;cell=default;bool found=false;
 foreach(var c in contact.HasValue?grid.Neighbors(contact.Value):grid.Cells()){
 if(nodes.ContainsKey(c)||(!contact.HasValue && c.y!=0))continue;
 float d=(grid.Position(c)-position).sqrMagnitude;if(d<best){best=d;cell=c;found=true;}}
 return found;
 }
 public List<Vector2Int> Connected(Vector2Int start){var result=new List<Vector2Int>();var source=At(start);if(!source||(mechanics&&!mechanics.CanMerge(start)))return result;var visited=new HashSet<Vector2Int>();var pending=new Queue<Vector2Int>();pending.Enqueue(start);visited.Add(start);
 while(pending.Count>0){var c=pending.Dequeue();result.Add(c);foreach(var n in grid.Neighbors(c)){var cat=At(n);if(cat && (!mechanics||mechanics.CanMerge(n)) && cat.Data.level==source.Data.level && visited.Add(n))pending.Enqueue(n);}}return result;}
}
}

