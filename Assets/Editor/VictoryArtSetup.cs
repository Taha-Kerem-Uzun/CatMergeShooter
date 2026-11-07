using System.IO;
using UnityEngine;
using UnityEditor;
using CatMerge;
public static class VictoryArtSetup {
 public static void Build(){Directory.CreateDirectory("Assets/Art/UI");var config=AssetDatabase.LoadAssetAtPath<VictoryPresentationConfig>("Assets/ScriptableObjects/Physics/VictoryPresentation.asset");config.trophyFilled=Cup("TrophyFilled",new Color(1,.75f,.18f));config.trophyEmpty=Cup("TrophyEmpty",new Color(.26f,.31f,.43f));EditorUtility.SetDirty(config);AssetDatabase.SaveAssets();Debug.Log("VICTORY ART READY");}
 static Sprite Cup(string name,Color color){int size=128;var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);for(int y=0;y<size;y++)for(int x=0;x<size;x++){float px=x/(float)size,py=y/(float)size;bool bowl=py>.43f&&py<.87f&&px>.22f+(1-py)*.15f&&px<.78f-(1-py)*.15f;bool stem=py>.19f&&py<=.45f&&px>.44f&&px<.56f;bool foot=py>.1f&&py<.23f&&px>.28f&&px<.72f;float dx=(px-.5f)/.41f,dy=(py-.66f)/.23f;float ring=dx*dx+dy*dy;bool handle=ring<1&&ring>.55f&&py>.5f&&py<.85f;Color c=color;if(bowl&&px<.4f)c=Color.Lerp(color,Color.white,.3f);texture.SetPixel(x,y,bowl||stem||foot||handle?c:Color.clear);}texture.Apply();string path="Assets/Art/UI/"+name+".png";File.WriteAllBytes(path,texture.EncodeToPNG());AssetDatabase.ImportAsset(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spritePixelsPerUnit=128;importer.mipmapEnabled=false;importer.SaveAndReimport();Object.DestroyImmediate(texture);return AssetDatabase.LoadAssetAtPath<Sprite>(path);}
}
