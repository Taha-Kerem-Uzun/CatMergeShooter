using UnityEditor;
// Generated art (Tools/RoomArt.cs, Tools/CosmeticArt.cs) imports as single UI sprites.
public class CozyRoomDecorImport : AssetPostprocessor {
 void OnPreprocessTexture(){
  string path=assetPath.Replace('\\','/');bool decor=path.Contains("Resources/CozyRoomDecor/");bool cosmetic=path.Contains("Resources/Cosmetics/")&&assetImporter.importSettingsMissing;if(!decor&&!cosmetic)return;
  var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.mipmapEnabled=false;t.alphaIsTransparency=true;t.maxTextureSize=decor?1024:2048;t.textureCompression=TextureImporterCompression.CompressedHQ;t.spritePixelsPerUnit=100;
 }
}
