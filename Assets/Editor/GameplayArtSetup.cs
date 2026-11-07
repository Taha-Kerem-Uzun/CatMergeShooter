using System;
using System.IO;
using System.Linq;
using CatMerge;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
public static class GameplayArtSetup { [MenuItem("Cat Merge/Open Cozy Gameplay")] public static void OpenGame(){if(EditorApplication.isPlaying)throw new Exception("Stop Play Mode first");GameManager.SelectedLevel=0;UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");}
 [Serializable]class Entries{public Entry[] sprites;}[Serializable]class Entry{public string name;public int x,y,w,h;}
 public static void Run(){const string path="Assets/Art/UI/GameplayCozy/GameplayAtlas.png";var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.maxTextureSize=2048;importer.mipmapEnabled=false;importer.isReadable=false;importer.alphaIsTransparency=true;importer.spritePixelsPerUnit=100;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();provider.SetSpriteRects(JsonUtility.FromJson<Entries>(File.ReadAllText("ArtReports/GameplaySlices.json")).sprites.Select(e=>new SpriteRect{name=e.name,rect=new Rect(e.x,e.y,e.w,e.h),pivot=new Vector2(.5f,.5f),alignment=SpriteAlignment.Center,border=e.name=="Goal"?new Vector4(160,30,45,30):Vector4.zero,spriteID=GUID.Generate()}).ToArray());provider.Apply();importer.SaveAndReimport();
 var bg=(TextureImporter)AssetImporter.GetAtPath("Assets/Art/UI/GameplayCozy/GameplayNook.png");bg.textureType=TextureImporterType.Sprite;bg.spriteImportMode=SpriteImportMode.Single;bg.maxTextureSize=2048;bg.mipmapEnabled=false;bg.isReadable=false;bg.SaveAndReimport();var art=AssetDatabase.LoadAssetAtPath<CozyPlayArt>("Assets/Resources/CozyPlayArt.asset");if(!art){art=ScriptableObject.CreateInstance<CozyPlayArt>();AssetDatabase.CreateAsset(art,"Assets/Resources/CozyPlayArt.asset");}art.background=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/GameplayCozy/GameplayNook.png");art.sprites=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();EditorUtility.SetDirty(art);var theme=Resources.Load<CozyVisualTheme>("CozyVisualTheme");theme.gameBackground=art.background;theme.backgroundOpacity=1;theme.backgroundColor=new Color(1,.94f,.87f);EditorUtility.SetDirty(theme);AssetDatabase.SaveAssets();Debug.Log("GAMEPLAY ART PASS: "+art.sprites.Length+" sprites and full-colour playfield");}
}


