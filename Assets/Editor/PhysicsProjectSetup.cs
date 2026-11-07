using System;
using System.IO;
using CatMerge;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class PhysicsProjectSetup {
 const string Root="Assets/ScriptableObjects/Physics";
 static T Asset<T>(string name)where T:ScriptableObject{string path=Root+"/"+name+".asset";var asset=AssetDatabase.LoadAssetAtPath<T>(path);if(!asset){asset=ScriptableObject.CreateInstance<T>();AssetDatabase.CreateAsset(asset,path);}return asset;}
 public static void TuneAndInstall(){var config=AssetDatabase.LoadAssetAtPath<PhysicsBalanceConfig>(Root+"/PhysicsBalance.asset");config.attractionStrength=25;config.attractionRange=.22f;EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();Install();}
 [MenuItem("Cat Merge/Physics/Install and Generate Campaign")]
 public static void Install(){Directory.CreateDirectory(Root);AssetDatabase.Refresh();var campaign=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");campaign.config.physics=Asset<PhysicsBalanceConfig>("PhysicsBalance");campaign.config.trophies=Asset<TrophyBalanceConfig>("TrophyBalance");campaign.config.victory=Asset<VictoryPresentationConfig>("VictoryPresentation");EditorUtility.SetDirty(campaign.config);Time.fixedDeltaTime=campaign.config.physics.fixedTimestep;
 var tags=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);var layers=tags.FindProperty("layers");layers.GetArrayElementAtIndex(8).stringValue="Cats";layers.GetArrayElementAtIndex(9).stringValue="Arena";tags.ApplyModifiedPropertiesWithoutUndo();for(int layer=0;layer<32;layer++){Physics2D.IgnoreLayerCollision(8,layer,layer!=8&&layer!=9);Physics2D.IgnoreLayerCollision(9,layer,layer!=8);}
 var old=AssetDatabase.LoadAssetAtPath<CatNode>("Assets/Prefabs/Cats/Cat.prefab");var prefab=AssetDatabase.LoadAssetAtPath<PhysicsCat>("Assets/Prefabs/Cats/PhysicsCat.prefab");if(!prefab){var obj=UnityEngine.Object.Instantiate(old.gameObject);obj.name="PhysicsCat";var component=obj.AddComponent<PhysicsCat>();prefab=PrefabUtility.SaveAsPrefabAsset(obj,"Assets/Prefabs/Cats/PhysicsCat.prefab").GetComponent<PhysicsCat>();UnityEngine.Object.DestroyImmediate(obj);}var sprite=old.GetComponent<SpriteRenderer>().sprite;
 if(!EditorApplication.isPlaying){AssetDatabase.SaveAssets();EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");SessionState.SetBool("PhysicsGenerating",true);SessionState.SetBool("PhysicsGeneratedSuccess",false);EditorApplication.EnterPlaymode();return;}
 foreach(var level in campaign.levels){if(level.manualOverride&&level.usePhysics)continue;PhysicsPuzzleGenerator.Apply(level,campaign.config.physics);level.physicsPuzzle.certificate=PhysicsPuzzleVerifier.Solve(level,campaign.config.physics,prefab,sprite);if(!level.physicsPuzzle.certificate.verified)throw new Exception("Physics route not found for "+level.levelNumber+" / "+level.physicsPuzzle.template);EditorUtility.SetDirty(level);if(level.levelNumber%10==0){AssetDatabase.SaveAssets();Debug.Log("PHYSICS CAMPAIGN VERIFIED: "+level.levelNumber+"/400");}}
 AssetDatabase.SaveAssets();SessionState.SetBool("PhysicsGeneratedSuccess",true);EditorApplication.isPlaying=false;
 }
 static void FinishInstall(){var prefab=AssetDatabase.LoadAssetAtPath<PhysicsCat>("Assets/Prefabs/Cats/PhysicsCat.prefab");EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();var controller=game.GetComponent<PhysicsGameController>();if(!controller)controller=game.gameObject.AddComponent<PhysicsGameController>();controller.catPrefab=prefab;game.physicsGame=controller;EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");PrototypeSetup.Validate();Debug.Log("PHYSICS INSTALL COMPLETE");
 }
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool("PhysicsGenerating",false))return;if(state==PlayModeStateChange.EnteredPlayMode){try{Install();}catch(Exception ex){Debug.LogException(ex);EditorApplication.isPlaying=false;}}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("PhysicsGenerating",false);bool success=SessionState.GetBool("PhysicsGeneratedSuccess",false);if(success)FinishInstall();if(Application.isBatchMode)EditorApplication.Exit(success?0:1);}};}
 public static void ProbeFirstTen(){var campaign=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");var prefab=AssetDatabase.LoadAssetAtPath<PhysicsCat>("Assets/Prefabs/Cats/PhysicsCat.prefab");var sprite=AssetDatabase.LoadAssetAtPath<CatNode>("Assets/Prefabs/Cats/Cat.prefab").GetComponent<SpriteRenderer>().sprite;for(int i=0;i<10;i++){var level=UnityEngine.Object.Instantiate(campaign.levels[i]);PhysicsPuzzleGenerator.Apply(level,campaign.config.physics);var proof=PhysicsPuzzleVerifier.Solve(level,campaign.config.physics,prefab,sprite);Debug.Log("PHYSICS PROBE L"+(i+1)+" "+level.physicsPuzzle.template+" verified="+proof.verified+" shots="+proof.shotsUsed+" combo="+proof.highestCombo);UnityEngine.Object.DestroyImmediate(level);}}
}



