using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace CatMerge {
public class BoardMechanics:MonoBehaviour {
 public BoardManager board;public LevelManager levels;public Dictionary<Vector2Int,BoardModifier> Modifiers {get;private set;}=new Dictionary<Vector2Int,BoardModifier>();
 public void Initialize(LevelData level){Modifiers.Clear();if(level.useProgression)foreach(var m in level.layout.modifiers)Modifiers.Add(m.Cell,m);Refresh();}
 public bool CanMerge(Vector2Int cell)=>!Modifiers.ContainsKey(cell);
 public void Hit(Vector2Int? cell){if(cell.HasValue)Damage(new[]{cell.Value});}
 public void Merged(List<Vector2Int> group,int level,int combo){if(!levels.Current.useProgression)return;levels.Progress.cleared[level]+=group.Count;levels.Progress.highestCombo=Mathf.Max(levels.Progress.highestCombo,combo);Damage(group.SelectMany(c=>board.grid.Neighbors(c)).Where(c=>!group.Contains(c)));}
 void Damage(IEnumerable<Vector2Int> cells){foreach(var removed in ProgressionRules.Damage(Modifiers,cells)){board.Remove(removed);levels.Progress.blockers++;}Refresh();}
 public void Shift(){Modifiers=Modifiers.ToDictionary(p=>p.Key+Vector2Int.up,p=>{var m=p.Value;m.row++;return m;});Refresh();}
 public void Refresh(){foreach(var node in board.Nodes.Values){var label=node.GetComponentInChildren<TextMesh>();if(!label)continue;string suffix="";if(Modifiers.TryGetValue(node.Cell,out var m))suffix=m.kind==BlockerKind.Locked?"K":m.kind==BlockerKind.Ice?"I"+m.hits:"B";label.text=node.Data.level+suffix;label.characterSize=suffix.Length>0?.065f:.1f;}}
}
}
