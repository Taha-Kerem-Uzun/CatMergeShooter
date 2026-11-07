using System.IO;
using CatMerge;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class CampaignTestEntry {
 public static void RunIntroSmoke(){SessionState.SetBool("CampaignIntroSmoke",true);Run();}
 public static void Run(){var active=UnityEditor.AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");if(active&&active.levels[0].usePhysics){PhysicsTests.Run();return;}CampaignEditor.ValidateAll();EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");SessionState.SetBool("CampaignRuntimeTests",true);SessionState.SetBool("CampaignTestsPassed",false);EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool("CampaignRuntimeTests",false))return;if(state==PlayModeStateChange.EnteredPlayMode)new GameObject("Campaign Test Runner").AddComponent<CampaignRuntimeTests>();if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("CampaignRuntimeTests",false);EditorApplication.Exit(SessionState.GetBool("CampaignTestsPassed",false)?0:1);}};}
}


