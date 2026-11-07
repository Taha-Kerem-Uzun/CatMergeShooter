using System.Collections;
using System.IO;
using CatMerge;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class MenuVisualQA {
 public static void Run(){SessionState.SetString("MenuVisualRealStorage",CampaignProgress.StorageRoot);EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");SessionState.SetBool("MenuVisualQA",true);EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool("MenuVisualQA",false))return;if(state==PlayModeStateChange.EnteredPlayMode){PhysicsTestDriver.Run=Preview;new GameObject("Isolated visual QA").AddComponent<PhysicsTestDriver>();}if(state==PlayModeStateChange.EnteredEditMode){CampaignProgress.UseStorage(SessionState.GetString("MenuVisualRealStorage",Path.GetFullPath("LocalData")));SessionState.SetBool("MenuVisualQA",false);}};}
 static IEnumerator Preview(){string real=CampaignProgress.StorageRoot;string test=Path.GetFullPath("MenuPolishReports/VisualSave");Directory.CreateDirectory(test);string source=Path.Combine(real,"progression.json");if(File.Exists(source))File.Copy(source,Path.Combine(test,"progression.json"),true);CampaignProgress.UseStorage(test);SceneManager.LoadScene("MainMenu");Debug.Log("VISUAL QA uses isolated save: "+test);while(true)yield return null;}
}
