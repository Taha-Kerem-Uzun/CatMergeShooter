using System;
using CatMerge;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class PhysicsManualVerifier {
 [MenuItem("Cat Merge/Physics/Verify Selected Level")]
 public static void Run(){if(EditorApplication.isPlaying)throw new Exception("Stop Play Mode before manual verification");var level=Selection.activeObject as LevelData;if(!level||!level.usePhysics)throw new Exception("Select a physics LevelData asset");SessionState.SetString("PhysicsManualAsset",AssetDatabase.GetAssetPath(level));EditorUtility.SetDirty(level);AssetDatabase.SaveAssets();EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{string path=SessionState.GetString("PhysicsManualAsset","");if(string.IsNullOrEmpty(path))return;if(state==PlayModeStateChange.EnteredPlayMode){try{var level=AssetDatabase.LoadAssetAtPath<LevelData>(path);var campaign=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");var prefab=AssetDatabase.LoadAssetAtPath<PhysicsCat>("Assets/Prefabs/Cats/PhysicsCat.prefab");var sprite=AssetDatabase.LoadAssetAtPath<CatNode>("Assets/Prefabs/Cats/Cat.prefab").GetComponent<SpriteRenderer>().sprite;level.physicsPuzzle.certificate=PhysicsPuzzleVerifier.Solve(level,campaign.config.physics,prefab,sprite);level.manualOverride=true;EditorUtility.SetDirty(level);AssetDatabase.SaveAssets();Debug.Log("Manual physics verification: "+level.physicsPuzzle.certificate.verified);}catch(Exception ex){Debug.LogException(ex);}EditorApplication.isPlaying=false;}if(state==PlayModeStateChange.EnteredEditMode)SessionState.EraseString("PhysicsManualAsset");};}
}
