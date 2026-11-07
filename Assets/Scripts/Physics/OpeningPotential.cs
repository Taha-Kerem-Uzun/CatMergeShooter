using System;
using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
// Conservative local opening estimate; a sampled real-physics route is still required.
public static class OpeningPotential {
 public static bool CouldFinishInOneShot(LevelData level){var p=level.physicsPuzzle;if(p==null||p.cats==null||p.openingCats.Length==0)return false;int shot=p.openingCats[0];
 for(int i=0;i<p.cats.Length;i++)for(int j=i+1;j<p.cats.Length;j++){var a=p.cats[i];var b=p.cats[j];if(a.level!=shot||b.level!=shot||a.blocker!=BlockerKind.None||b.blocker!=BlockerKind.None||Vector2.Distance(a.position,b.position)>1.2f)continue;
 var remaining=new List<PhysicsCatSpawn>(p.cats);remaining.RemoveAt(j);remaining.RemoveAt(i);var progress=new GoalProgress();int current=shot;Vector2 center=(a.position+b.position)*.5f;int combo=0;
 while(current<6){combo++;progress.created[current+1]++;progress.cleared[current]+=3;progress.highestCombo=combo;var data=Array.Find(Resources.LoadAll<CatData>("Cats"),c=>c.level==current);progress.score+=data?Mathf.RoundToInt(data.mergeScore*Mathf.Min(3,1+(combo-1)*.5f)):0;current++;int first=-1,second=-1;for(int k=0;k<remaining.Count;k++)if(remaining[k].level==current&&remaining[k].blocker==BlockerKind.None&&Vector2.Distance(center,remaining[k].position)<1.15f){if(first<0)first=k;else{second=k;break;}}if(first<0||second<0)break;remaining.RemoveAt(second);remaining.RemoveAt(first);}
 if(progress.Complete(level.objective))return true;
 }
 return false;
 }
}
}
