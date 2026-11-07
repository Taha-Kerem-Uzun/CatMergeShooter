using System.Collections;
using UnityEngine;
namespace CatMerge {
public class MergeManager : MonoBehaviour {
 public BoardManager board;public ScoreManager score;public AudioManager audioManager;
 public event System.Action<CatData> CatCreated; public event System.Action<Vector2,CatData> Merged;
 public IEnumerator Resolve(Vector2Int cell){
 while(true){var source=board.At(cell);if(!source||!source.Data.nextLevelCat)yield break;var group=board.Connected(cell);if(group.Count<3)yield break;
 var old=source.Data;Vector2 center=Vector2.zero;foreach(var c in group)center+=board.grid.Position(c);center/=group.Count;
 float nearest=float.MaxValue;foreach(var c in group){float d=(board.grid.Position(c)-center).sqrMagnitude;if(d<nearest){nearest=d;cell=c;}}
 var scales=new Vector3[group.Count];for(int i=0;i<group.Count;i++)scales[i]=board.At(group[i]).transform.localScale;
 for(float t=0;t<.16f;t+=Time.deltaTime){for(int i=0;i<group.Count;i++){var node=board.At(group[i]);node.transform.localScale=scales[i]*Mathf.Lerp(1,.05f,t/.16f);}yield return null;}
 board.mechanics?.Merged(group,old.level,score.Combo+1);foreach(var c in group)board.Remove(c);var upgraded=board.Add(cell,old.nextLevelCat);score.Award(old);audioManager.Play(score.Combo>1?SoundEvent.Combo:SoundEvent.Merge);CatCreated?.Invoke(old.nextLevelCat);Merged?.Invoke(board.grid.Position(cell),old.nextLevelCat);
 var full=upgraded.transform.localScale;for(float t=0;t<.16f;t+=Time.deltaTime){upgraded.transform.localScale=full*(1+.3f*Mathf.Sin(t/.16f*Mathf.PI));yield return null;}upgraded.transform.localScale=full;
 }
 }
}
}


