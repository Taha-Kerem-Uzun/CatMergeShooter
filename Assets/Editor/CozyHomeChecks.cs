using System;
using System.Collections;
using System.IO;
using System.Linq;
using CatMerge;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class CozyHomeChecks {
 public static void Run(){SessionState.SetBool("CozyHomeChecks",true);SessionState.SetBool("PhysicsTestsPassed",false);UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=s=>{if(!SessionState.GetBool("CozyHomeChecks",false))return;if(s==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Checks;new GameObject("Cozy home checks").AddComponent<PhysicsTestDriver>();}if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("CozyHomeChecks",false);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static void Check(bool condition,string text){if(!condition)throw new Exception(text);Debug.Log("COZY HOME PASS: "+text);}
 static IEnumerator Checks(){Application.runInBackground=true;CampaignProgress.UseStorage(Path.GetFullPath("CozyHomeReports/Save-"+DateTime.UtcNow.Ticks));CampaignProgress.State.highestUnlocked=400;
  Check(CozyCatHome.Discovered(1)&&!CozyCatHome.Discovered(6),"Album starts with Pamuk");CozyCatHome.Discover(3);Check(CozyCatHome.Discovered(3),"Merged species is discovered");
  CampaignProgress.State.coins=500;Check(CozyCatHome.Buy(0,150)&&CampaignProgress.State.coins==350,"Furniture charges earned coins");Check(CozyCatHome.Buy(0,150)&&CampaignProgress.State.coins==350,"Owned furniture does not charge twice");Check(!CozyCatHome.Buy(2,400)&&CampaignProgress.State.coins==350,"Insufficient balance protected");CampaignProgress.Save();var root=CampaignProgress.StorageRoot;CampaignProgress.UseStorage(root);Check(CozyCatHome.Discovered(3)&&CampaignProgress.State.roomFurniture==1,"Album and furniture persist");
  var campaign=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");var prefab=AssetDatabase.LoadAssetAtPath<PhysicsCat>("Assets/Prefabs/Cats/PhysicsCat.prefab");var sprite=AssetDatabase.LoadAssetAtPath<CatNode>("Assets/Prefabs/Cats/Cat.prefab").GetComponent<SpriteRenderer>().sprite;int accepted=0;
  foreach(var original in campaign.levels.Where(l=>false)){
   var clone=UnityEngine.Object.Instantiate(original);int index=clone.physicsPuzzle.cats.Length-1;var spawn=clone.physicsPuzzle.cats[index];spawn.blocker=BlockerKind.Crate;spawn.hits=2;clone.physicsPuzzle.cats[index]=spawn;
   var trial=PhysicsPuzzleVerifier.Simulate(clone,campaign.config.physics,prefab,sprite,clone.physicsPuzzle.certificate.directions);
   if(trial.won){clone.physicsPuzzle.certificate.fingerprint=PhysicsLevelValidator.Fingerprint(clone,campaign.config.physics);EditorUtility.CopySerialized(clone,original);EditorUtility.SetDirty(original);accepted++;}
   UnityEngine.Object.DestroyImmediate(clone);
  }AssetDatabase.SaveAssets();
  SceneManager.LoadScene("MainMenu");yield return null;yield return null;var front=UnityEngine.Object.FindAnyObjectByType<CozyFrontEnd>();Check(front&&front.Initialized,"Home navigation initializes");front.OpenCatHome(false);yield return null;front.OpenCatHome(true);yield return null;Check(GameObject.Find("Pet your cat")!=null,"Room and pet interaction build");
  foreach(int number in new[]{5}){GameManager.SelectedLevel=number-1;SceneManager.LoadScene("Game");yield return null;yield return null;var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;foreach(var direction in game.levels.Current.physicsPuzzle.certificate.directions){game.Shoot(direction);float deadline=Time.realtimeSinceStartup+20;while(game.State!=GameState.ReadyToAim&&game.State!=GameState.Won&&game.State!=GameState.Lost&&Time.realtimeSinceStartup<deadline)yield return null;if(game.State!=GameState.ReadyToAim)break;}Check(game.State==GameState.Won,"Live campaign win L"+number);}
  GameManager.SelectedLevel=0;SceneManager.LoadScene("Game");yield return null;yield return null;var brushGame=UnityEngine.Object.FindAnyObjectByType<GameManager>();int before=brushGame.physicsGame.World.Cats.Count;CampaignProgress.State.bombs=1;Check(!brushGame.physicsGame.TryBomb(brushGame.physicsGame.World.Cats[0]),"Unarmed bomb does nothing");Check(CozyHelpers.Use(brushGame,CozyHelper.Bomb)&&brushGame.physicsGame.TryBomb(brushGame.physicsGame.World.Cats[0]),"Bomb removes selected cat");Check(brushGame.physicsGame.World.Cats.Count==before-1&&CampaignProgress.State.bombs==0&&!brushGame.physicsGame.TryBomb(brushGame.physicsGame.World.Cats[0]),"Bomb charge is spent once");
  Debug.Log("COZY HOME CHECKS COMPLETE");
 }
}


