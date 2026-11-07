using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
public class GridManager : MonoBehaviour {
 [Range(4,12)] public int columns=9; [Range(5,20)] public int rows=12; public float spacing=1f, top=6.3f; public bool showGrid;
 public float Left => -(columns+.5f)*spacing/2; public float Right => -Left;
 public bool Valid(Vector2Int c)=>c.x>=0 && c.x<columns && c.y>=0 && c.y<rows;
 public Vector2 Position(Vector2Int c)=>new Vector2(Left+spacing*.5f+c.x*spacing+(c.y%2)*spacing*.5f,top-c.y*spacing*.8660254f);
 public IEnumerable<Vector2Int> Cells(){for(int r=0;r<rows;r++)for(int c=0;c<columns;c++)yield return new Vector2Int(c,r);}
 public IEnumerable<Vector2Int> Neighbors(Vector2Int c){
  int shift=c.y%2==0?-1:1; var a=new[]{new Vector2Int(c.x-1,c.y),new Vector2Int(c.x+1,c.y),new Vector2Int(c.x,c.y-1),new Vector2Int(c.x+shift,c.y-1),new Vector2Int(c.x,c.y+1),new Vector2Int(c.x+shift,c.y+1)};
  foreach(var n in a)if(Valid(n))yield return n;
 }
 void OnDrawGizmos(){if(!showGrid)return;Gizmos.color=new Color(1,1,1,.2f);foreach(var c in Cells())Gizmos.DrawWireSphere(Position(c),spacing*.46f);}
}
}

