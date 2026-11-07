using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
namespace CatMerge {
public class GameFeedback : MonoBehaviour {
 public MergeManager merges;public BoardManager board;public Camera targetCamera;[Range(0,.2f)]public float shakeAmplitude=.035f;
 ObjectPool<SpriteRenderer> pops;Coroutine shake;
 void Awake(){pops=new ObjectPool<SpriteRenderer>(()=>{var obj=new GameObject("Pooled Merge Pop");obj.transform.SetParent(transform);var sprite=obj.AddComponent<SpriteRenderer>();sprite.sprite=board.fallbackSprite;sprite.sortingLayerName="Effects";sprite.sortingOrder=3;return sprite;},p=>p.gameObject.SetActive(true),p=>p.gameObject.SetActive(false),p=>Destroy(p.gameObject),false,4,16);merges.Merged+=OnMerged;}
 public void PlayPhysicsMerge(Vector2 position,CatData cat){if(GetComponent<ComboFeedback>())return;OnMerged(position,cat);}
 void OnMerged(Vector2 position,CatData cat){StartCoroutine(Pop(position,cat.placeholderColor));if(shake!=null)StopCoroutine(shake);if(targetCamera){targetCamera.transform.position=new Vector3(0,0,-10);shake=StartCoroutine(Shake());}}
 IEnumerator Pop(Vector2 position,Color color){var p=pops.Get();p.transform.position=position;for(float t=0;t<.28f;t+=Time.deltaTime){p.transform.localScale=Vector3.one*Mathf.Lerp(.5f,1.8f,t/.28f);color.a=Mathf.Lerp(.5f,0,t/.28f);p.color=color;yield return null;}pops.Release(p);}
 IEnumerator Shake(){for(float t=0;t<.15f;t+=Time.deltaTime){var offset=Random.insideUnitCircle*shakeAmplitude*(1-t/.15f);targetCamera.transform.position=new Vector3(offset.x,offset.y,-10);yield return null;}targetCamera.transform.position=new Vector3(0,0,-10);shake=null;}
 void OnDestroy(){if(merges)merges.Merged-=OnMerged;pops?.Dispose();}
}
}


