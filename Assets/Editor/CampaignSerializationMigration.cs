using System;
using System.IO;
using CatMerge;
using UnityEngine;
using UnityEditor;
public static class CampaignSerializationMigration {
 public static void Run(){var campaign=AssetDatabase.LoadAssetAtPath<CampaignData>("Assets/ScriptableObjects/Progression/Campaign.asset");if(!campaign)throw new Exception("Missing campaign");var go=new GameObject("Migration Validation Grid");var grid=go.AddComponent<GridManager>();try{foreach(var level in campaign.levels){CampaignEditor.ApplyGrid(grid,level);level.solution.contentHash=LevelSolver.Fingerprint(level);if(!LevelSolver.Replay(level,grid))throw new Exception("Migration replay failed at "+level.levelNumber);EditorUtility.SetDirty(level);}campaign.config.difficulty.ValidateConfig();EditorUtility.SetDirty(campaign.config.difficulty);AssetDatabase.SaveAssets();CampaignEditor.ValidateAll();PrototypeSetup.Validate();Debug.Log("CAMPAIGN: serialization migration and all replays PASS");}finally{UnityEngine.Object.DestroyImmediate(go);}}
}
