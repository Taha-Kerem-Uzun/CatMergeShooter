using CatMerge;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class CozyCosmeticPreview {
 [MenuItem("Cat Merge/Open Sweet Collection")]
 public static void Open(){SessionState.SetBool("OpenSweetCollection",true);if(EditorApplication.isPlaying){Show();return;}EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.EnterPlaymode();}
 [InitializeOnLoadMethod]static void Watch(){if(SessionState.GetBool("OpenSweetCollection",false))EditorApplication.update+=Show;EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("OpenSweetCollection",false)){EditorApplication.update-=Show;EditorApplication.update+=Show;}};}
 static void Show(){if(!EditorApplication.isPlaying)return;var front=Object.FindAnyObjectByType<CozyFrontEnd>();if(!front||!front.Initialized)return;front.ShowCollection(CozyCosmeticKind.Bubble);SessionState.SetBool("OpenSweetCollection",false);EditorApplication.update-=Show;}
}
