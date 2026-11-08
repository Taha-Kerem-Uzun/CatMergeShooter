using System;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// Displays actual campaign requirements; it never changes objective/progress data.
public class CozyGoalRow:MonoBehaviour {
 float viewWidth,viewHeight;GameManager game;int[] lastValues;GoalCondition[] goals;Image[] icons;Text[] counts;CatData[] cats;
 public int GoalCount=>goals?.Length??0;public Sprite TargetSprite(int index)=>icons[index].sprite;public string ProgressText(int index)=>counts[index].text;
 public void Initialize(GameManager owner,float width,float height){viewWidth=width;viewHeight=height;game=owner;cats=Resources.LoadAll<CatData>("Cats");var objective=game.levels.Objective;goals=objective.type==GoalType.MultiGoal?objective.children:new[]{new GoalCondition{type=objective.type,catLevel=objective.catLevel,amount=objective.amount}};lastValues=new int[goals.Length];Array.Fill(lastValues,-1);icons=new Image[goals.Length];counts=new Text[goals.Length];float cell=width/Mathf.Max(1,goals.Length),block=Mathf.Min(205,cell),iconSize=Mathf.Min(61,block*.36f);
  for(int i=0;i<goals.Length;i++){var goal=goals[i];bool catGoal=IsCat(goal.type);var data=catGoal?Array.Find(cats,c=>c.level==goal.catLevel):null;Sprite sprite=data?data.Idle:CozyHubArt.Live?CozyHubArt.Live.Get(goal.type==GoalType.ReachScore?"Trophy":(goal.type==GoalType.ComboGoal||goal.type==GoalType.MergeCount)?"ExtraShot":"Gear"):null;float x=i*cell+(cell-block)*.5f;icons[i]=CozyUI.Image(transform,"Target Cat "+i,sprite,new Rect(x,(height-iconSize)*.5f,iconSize,iconSize));icons[i].preserveAspect=true;float textX=x+iconSize+6,textW=block-iconSize-6;string verb=catGoal?(goal.type==GoalType.ClearSpecificCats?"BİRLEŞTİR":"OLUŞTUR"):goal.type==GoalType.ReachScore?"PUAN":goal.type==GoalType.ComboGoal?"KOMBO":goal.type==GoalType.MergeCount?"BİRLEŞTİR":"ENGEL";CozyUI.Text(transform,"Goal Type "+i,verb,new Rect(textX,2,textW,height*.36f),goals.Length>2?13:17,true);counts[i]=CozyUI.Text(transform,"Goal Progress "+i,"",new Rect(textX,height*.34f,textW,height*.66f),goals.Length>2?20:26,true);counts[i].resizeTextForBestFit=true;counts[i].resizeTextMinSize=12;counts[i].resizeTextMaxSize=goals.Length>2?20:26;}
  Refresh();
 }
 public void Rebuild(){foreach(Transform child in transform){child.gameObject.SetActive(false);Destroy(child.gameObject);}Initialize(game,viewWidth,viewHeight);}
 static bool IsCat(GoalType type)=>type==GoalType.CreateCat||type==GoalType.CreateMultipleCats||type==GoalType.ClearSpecificCats;
 public void Refresh(){if(!game||goals==null)return;var progress=game.levels.Progress;for(int i=0;i<goals.Length;i++){var g=goals[i];int value=g.type==GoalType.ReachScore?game.levels.ObjectiveScore(game.score.Score):g.type==GoalType.ComboGoal?progress.highestCombo:g.type==GoalType.MergeCount?progress.totalMerges:g.type==GoalType.ClearBlockers?progress.blockers:g.type==GoalType.ClearSpecificCats?progress.cleared[g.catLevel]:progress.created[g.catLevel];if(lastValues[i]==value)continue;lastValues[i]=value;counts[i].SetLocalized(Mathf.Min(value,g.amount)+" / "+g.amount);counts[i].color=value>=g.amount?new Color(.22f,.52f,.27f):CozyUI.Ink;}}
 void LateUpdate(){Refresh();}
}
}

