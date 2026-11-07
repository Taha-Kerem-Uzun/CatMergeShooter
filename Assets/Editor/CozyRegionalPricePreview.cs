using CatMerge;
using UnityEngine;
using UnityEditor;
public static class CozyRegionalPricePreview {
 [MenuItem("Cat Merge/Price Preview/Turkey - TRY")]
 public static void Turkey(){Open("TR");}
 [MenuItem("Cat Merge/Price Preview/USA - USD")]
 public static void USA(){Open("US");}
 [MenuItem("Cat Merge/Price Preview/Germany - EUR")]
 public static void Germany(){Open("DE");}
 [MenuItem("Cat Merge/Price Preview/Japan - JPY")]
 public static void Japan(){Open("JP");}
 static void Open(string region){SessionState.SetString("CozyPricePreviewRegion",region);if(EditorApplication.isPlaying){Show();return;}CozyCosmeticPreview.Open();}
 [InitializeOnLoadMethod]static void Watch(){if(!string.IsNullOrEmpty(SessionState.GetString("CozyPricePreviewRegion","")))EditorApplication.update+=Show;EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.EnteredPlayMode&&!string.IsNullOrEmpty(SessionState.GetString("CozyPricePreviewRegion",""))){EditorApplication.update-=Show;EditorApplication.update+=Show;}};}
 static void Show(){if(!EditorApplication.isPlaying)return;var front=Object.FindAnyObjectByType<CozyFrontEnd>();if(!front||!front.Initialized)return;CozyStorePrices.PreviewRegionOverride=SessionState.GetString("CozyPricePreviewRegion","US");SessionState.SetString("CozyPricePreviewRegion","");front.ShowCollection(CozyCosmeticKind.Bubble);EditorApplication.update-=Show;}
}
