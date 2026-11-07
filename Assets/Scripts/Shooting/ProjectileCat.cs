using System.Collections;
using UnityEngine;
namespace CatMerge {
public class ProjectileCat : MonoBehaviour {
 public IEnumerator Fly(BoardManager board,CatNode visual,Vector2 direction,float speed,AudioManager audioManager,System.Action<Vector2,Vector2Int?> attached){
 Vector2 position=visual.transform.position;visual.transform.localScale=new Vector3(.82f,1.05f,1)*board.grid.spacing;float distanceBudget=100;
 while(distanceBudget>0){float remaining=speed*Time.deltaTime;for(int i=0;i<6&&remaining>0;i++){
 var hit=ShotGeometry.Cast(board,position,direction,remaining);
 float step=remaining;position=hit.point;remaining-=hit.distance;distanceBudget-=hit.distance;visual.transform.position=position;
 if(hit.distance<step-.00001f){if(hit.wall){direction.x=-direction.x;position+=direction*.001f;audioManager.Play(SoundEvent.Bounce);}else{attached(position,hit.cell);yield break;}}else break;
 }yield return null;}
 attached(position,null);
 }
}
}

