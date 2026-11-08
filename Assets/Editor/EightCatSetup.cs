using System;
using System.Linq;
using CatMerge;
using UnityEditor;
using UnityEngine;
public static class EightCatSetup {
 public static void Run(){
  foreach(string path in new[]{"Assets/Art/Cats/Cat_Level_07_Sakura.png","Assets/Art/Cats/Cat_Level_08_Luna.png","Assets/Resources/CozyCatRoomV2.png"}){
   var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.maxTextureSize=path.Contains("Room")?2048:1024;importer.textureCompression=TextureImporterCompression.CompressedHQ;importer.spritePixelsPerUnit=1024;importer.isReadable=false;importer.SaveAndReimport();
  }
  var source=AssetDatabase.LoadAssetAtPath<CatData>("Assets/Resources/Cats/Cat6.asset");var previous=source;
  for(int rank=7;rank<=8;rank++){string path="Assets/Resources/Cats/Cat"+rank+".asset";var cat=AssetDatabase.LoadAssetAtPath<CatData>(path);if(!cat){cat=UnityEngine.Object.Instantiate(source);AssetDatabase.CreateAsset(cat,path);}var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(rank==7?"Assets/Art/Cats/Cat_Level_07_Sakura.png":"Assets/Art/Cats/Cat_Level_08_Luna.png");cat.name="Cat"+rank;cat.level=rank;cat.catName=rank==7?"Sakura":"Luna";cat.sprite=cat.idleSprite=cat.surprisedSprite=cat.squishSprite=cat.dizzySprite=cat.happySprite=cat.comboSprite=sprite;cat.reactionFits=Array.Empty<ReactionSpriteFit>();cat.nextLevelCat=null;cat.mergeScore=rank==7?6500:10000;previous.nextLevelCat=cat;EditorUtility.SetDirty(previous);EditorUtility.SetDirty(cat);previous=cat;}
  AssetDatabase.SaveAssets();if(Resources.LoadAll<CatData>("Cats").Length!=8)throw new Exception("Expected eight cats");Debug.Log("EIGHT CAT IMPORT PASS");
 }
}
