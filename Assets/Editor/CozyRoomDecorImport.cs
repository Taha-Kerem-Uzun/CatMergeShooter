using UnityEditor;
// Room decor PNGs (rendered by Tools/RoomArt) import as single, uncompressed-quality UI sprites.
public class CozyRoomDecorImport : AssetPostprocessor {
 void OnPreprocessTexture(){if(!assetPath.Replace('\\','/').Contains("Resources/CozyRoomDecor/"))return;var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.mipmapEnabled=false;t.alphaIsTransparency=true;t.maxTextureSize=1024;t.textureCompression=TextureImporterCompression.CompressedHQ;t.spritePixelsPerUnit=100;}
}
