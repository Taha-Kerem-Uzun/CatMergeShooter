using System.IO;using System.Linq;using System.Text;using CatMerge;using UnityEditor;using UnityEngine;
public static class CampaignDump {
 public static void Run(){var c=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");var sb=new StringBuilder("n\tcats\tlevels\tgoal\tspawn\tpressure\tmisses\tparShots\tparScore\tparCombo\topening\tobst\tblockers\n");
  foreach(var l in c.levels){var p=l.physicsPuzzle;var lv=string.Join("",p.cats.GroupBy(x=>x.level).OrderBy(g=>g.Key).Select(g=>g.Key+":"+g.Count()+" "));
   sb.AppendLine(string.Join("\t",l.levelNumber,p.cats.Length,lv,l.objective.Description,string.Join("/",l.spawn.weights),l.pressureEnabled,l.missesPerPressureEvent,p.parShots,p.parScore,p.parCombo,string.Join("",p.openingCats.Take(8)),p.obstacles.Length,p.cats.Count(x=>x.blocker!=BlockerKind.None)));}
  File.WriteAllText("Documentation/Playtest/campaign_dump.tsv",sb.ToString());}
}
