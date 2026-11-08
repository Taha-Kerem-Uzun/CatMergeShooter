using System;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
public static class CozyHomeArtSetup {
 public static void Run(){
  const string sheet="Assets/Resources/CozyHomeSprites.png";
  var importer=(TextureImporter)AssetImporter.GetAtPath(sheet);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.maxTextureSize=2048;importer.mipmapEnabled=false;importer.isReadable=true;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
  var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(sheet);var pixels=texture.GetPixels32();if(!pixels.Any(p=>p.a==0))throw new Exception("Sprite sheet lacks transparency");
  string[] names={"Cushion","Bowl","ScratchTree","Yarn","Brush","AlbumCard"};var rects=new SpriteRect[6];
  for(int i=0;i<6;i++){int left=i%3*texture.width/3,right=(i%3+1)*texture.width/3,bottom=(1-i/3)*texture.height/2,top=(2-i/3)*texture.height/2;int minX=right,minY=top,maxX=left,maxY=bottom;for(int y=bottom;y<top;y++)for(int x=left;x<right;x++)if(pixels[y*texture.width+x].a>200){minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}minX=Math.Max(left,minX-2);minY=Math.Max(bottom,minY-2);maxX=Math.Min(right-1,maxX+2);maxY=Math.Min(top-1,maxY+2);rects[i]=new SpriteRect{name=names[i],rect=new Rect(minX,minY,maxX-minX+1,maxY-minY+1),pivot=Vector2.one*.5f,alignment=SpriteAlignment.Center,spriteID=GUID.Generate()};Debug.Log("HOME SPRITE "+names[i]+" "+rects[i].rect);}
  var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();provider.SetSpriteRects(rects);provider.Apply();importer.isReadable=false;importer.SaveAndReimport();
  var bg=(TextureImporter)AssetImporter.GetAtPath("Assets/Resources/CozyCatRoom.png");bg.textureType=TextureImporterType.Sprite;bg.spriteImportMode=SpriteImportMode.Single;bg.maxTextureSize=2048;bg.mipmapEnabled=false;bg.isReadable=false;bg.textureCompression=TextureImporterCompression.CompressedHQ;bg.SaveAndReimport();
  if(AssetDatabase.LoadAllAssetsAtPath(sheet).OfType<Sprite>().Count()!=6)throw new Exception("Missing home sprites");Debug.Log("COZY HOME ART IMPORT PASS");
 }
}
