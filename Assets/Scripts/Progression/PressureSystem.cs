using System.Linq;
using UnityEngine;
namespace CatMerge {
public class PressureSystem:MonoBehaviour {
 public int Value {get;private set;}public int RowsAdded {get;private set;}
 public void ResetPressure(){Value=0;RowsAdded=0;}
 public bool Resolve(LevelData level,int combo,BoardManager board,System.Func<int,CatData> cat){if(!level.useProgression||!level.pressureEnabled)return true;Value=ProgressionRules.Pressure(Value,combo);if(Value<level.pressureThreshold)return true;Value=0;RowsAdded++;
 if(!board.MoveDown())return false;board.mechanics?.Shift();for(int c=0;c<board.grid.columns;c++)board.Add(new Vector2Int(c,0),cat(ProgressionRules.RowCat(level.seed,RowsAdded,c)));return true;
 }
}
}
