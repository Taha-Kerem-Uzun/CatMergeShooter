using System;
using System.Collections;
using System.IO;
using System.Linq;
using CatMerge;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class HarderDenseChecks {
 public static void Run(){SessionState.SetBool("HarderDenseChecks",true);SessionState.SetBool("PhysicsTestsPassed",false);UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=s=>{if(!SessionState.GetBool("HarderDenseChecks",false))return;if(s==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Check;new GameObject("Dense campaign checks").AddComponent<PhysicsTestDriver>();}if(s==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("HarderDenseChecks",false);EditorApplication.Exit(SessionState.GetBool("PhysicsTestsPassed",false)?0:1);}};}
 static void Require(bool value,string text){if(!value)throw new Exception(text);Debug.Log("DENSE PASS: "+text);}
 static IEnumerator Check(){Application.runInBackground=true;CampaignProgress.UseStorage(Path.GetFullPath("DenseReports/Save-"+DateTime.UtcNow.Ticks));CampaignProgress.State.highestUnlocked=400;
  var campaign=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");var prefab=AssetDatabase.LoadAssetAtPath<PhysicsCat>("Assets/Prefabs/Cats/PhysicsCat.prefab");var sprite=AssetDatabase.LoadAssetAtPath<CatNode>("Assets/Prefabs/Cats/Cat.prefab").GetComponent<SpriteRenderer>().sprite;int yarn=0;
  foreach(var original in campaign.levels){Require(original.physicsPuzzle.cats.Length>=36,"Density L"+original.levelNumber);Require(PhysicsLevelValidator.Validate(original,true,campaign.config.physics).Count==0,"Certificate L"+original.levelNumber);
   if(original.levelNumber%5!=0)continue;var clone=UnityEngine.Object.Instantiate(original);int index=clone.physicsPuzzle.cats.Length-1;var spawn=clone.physicsPuzzle.cats[index];spawn.blocker=BlockerKind.Crate;spawn.hits=2;clone.physicsPuzzle.cats[index]=spawn;var result=PhysicsPuzzleVerifier.Simulate(clone,campaign.config.physics,prefab,sprite,clone.physicsPuzzle.certificate.directions);if(result.won){clone.physicsPuzzle.certificate.fingerprint=PhysicsLevelValidator.Fingerprint(clone,campaign.config.physics);EditorUtility.CopySerialized(clone,original);EditorUtility.SetDirty(original);yarn++;}UnityEngine.Object.DestroyImmediate(clone);
  }AssetDatabase.SaveAssets();Require(yarn>0,"Retained certified yarn levels "+yarn);
  foreach(int number in new[]{1,2,5,13,40,90,121,210,360,400}){GameManager.SelectedLevel=number-1;SceneManager.LoadScene("Game");yield return null;yield return null;var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.analytics.writeLocalLog=false;Require(game.physicsGame.World.Cats.Count>=36,"Live density L"+number);Require(game.Shots==(number<20?9:8),"Tighter shot allowance L"+number);int used=0;foreach(var direction in game.levels.Current.physicsPuzzle.certificate.directions){used++;game.Shoot(direction);float deadline=Time.realtimeSinceStartup+20;while(game.State!=GameState.ReadyToAim&&game.State!=GameState.Won&&game.State!=GameState.Lost&&Time.realtimeSinceStartup<deadline)yield return null;if(game.State!=GameState.ReadyToAim)break;}Require(game.State==GameState.Won&&used>=4,"Dense live win L"+number+" shots="+used);}
  Debug.Log("HARDER DENSE CHECKS COMPLETE");
 }
}
