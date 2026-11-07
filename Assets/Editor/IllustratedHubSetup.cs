using System;
using System.IO;
using System.Linq;
using CatMerge;
using UnityEditor;
using UnityEngine;
using UnityEditor.U2D.Sprites;
public static class IllustratedHubSetup {
 [Serializable]class Rects{public Entry[] sprites;}[Serializable]class Entry{public string name;public int x,y,w,h;}
 public static void Run(){
  const string path="Assets/Art/UI/IllustratedHub/CozyAtlas.png";var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.isReadable=false;importer.maxTextureSize=2048;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.spritePixelsPerUnit=100;importer.SaveAndReimport();
  var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var rects=JsonUtility.FromJson<Rects>(File.ReadAllText("ArtReports/IllustratedSlices.json")).sprites.Select(e=>{Vector4 border=Vector4.zero;if(e.name.EndsWith("Card"))border=new Vector4(28,32,210,145);if(e.name=="Title"||e.name=="Play"||e.name=="Price"||e.name=="Tab"||e.name=="RankRow")border=new Vector4(e.name=="RankRow"?145:65,25,65,25);return new SpriteRect{name=e.name,rect=new Rect(e.x,e.y,e.w,e.h),pivot=new Vector2(.5f,.5f),alignment=SpriteAlignment.Center,border=border,spriteID=GUID.Generate()};}).ToArray();provider.SetSpriteRects(rects);provider.Apply();importer.SaveAndReimport();
  const string iconsPath="Assets/Art/UI/IllustratedHub/CozyIcons.png";var icons=(TextureImporter)AssetImporter.GetAtPath(iconsPath);icons.textureType=TextureImporterType.Sprite;icons.spriteImportMode=SpriteImportMode.Multiple;icons.alphaIsTransparency=true;icons.mipmapEnabled=false;icons.isReadable=false;icons.maxTextureSize=2048;icons.textureCompression=TextureImporterCompression.Uncompressed;icons.SaveAndReimport();var ip=factory.GetSpriteEditorDataProviderFromObject(icons);ip.InitSpriteEditorDataProvider();var ir=JsonUtility.FromJson<Rects>(File.ReadAllText("ArtReports/IllustratedIcons.json")).sprites.Select(e=>new SpriteRect{name=e.name,rect=new Rect(e.x,e.y,e.w,e.h),pivot=new Vector2(.5f,.5f),alignment=SpriteAlignment.Center,spriteID=GUID.Generate()}).ToArray();ip.SetSpriteRects(ir);ip.Apply();icons.SaveAndReimport();
  var bg=(TextureImporter)AssetImporter.GetAtPath("Assets/Art/UI/IllustratedHub/CozyGarden.png");bg.textureType=TextureImporterType.Sprite;bg.spriteImportMode=SpriteImportMode.Single;bg.maxTextureSize=2048;bg.mipmapEnabled=false;bg.isReadable=false;bg.SaveAndReimport();
  var art=AssetDatabase.LoadAssetAtPath<CozyHubArt>("Assets/Resources/CozyHubArt.asset");if(!art){art=ScriptableObject.CreateInstance<CozyHubArt>();AssetDatabase.CreateAsset(art,"Assets/Resources/CozyHubArt.asset");}art.sprites=AssetDatabase.LoadAllAssetsAtPath(path).Concat(AssetDatabase.LoadAllAssetsAtPath(iconsPath)).OfType<Sprite>().ToArray();art.background=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/IllustratedHub/CozyGarden.png");EditorUtility.SetDirty(art);AssetDatabase.SaveAssets();Debug.Log("ILLUSTRATED HUB IMPORT PASS: "+art.sprites.Length+" alpha sprites");
 }
}
