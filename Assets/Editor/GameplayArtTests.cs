using System;
using System.IO;
using CatMerge;
using UnityEngine;
using UnityEditor;
public static class GameplayArtTests {
 public static void Run(){var art=Resources.Load<CozyPlayArt>("CozyPlayArt");if(!art||!art.background||art.sprites.Length!=9)throw new Exception("Gameplay art refs incomplete");foreach(var s in art.sprites){var importer=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(s));if(importer.isReadable||importer.mipmapEnabled||!importer.alphaIsTransparency)throw new Exception("Gameplay import config");}var theme=Resources.Load<CozyVisualTheme>("CozyVisualTheme");if(theme.gameBackground!=art.background||theme.backgroundOpacity!=1)throw new Exception("Gameplay background not bound");Directory.CreateDirectory("CozyHubReports");File.WriteAllText("CozyHubReports/GameplayArt.PASS.txt","9 alpha sprites, live background/theme and importer checks PASS. Isolated hub/helper suite follows.");CozyHubTests.Run();}
}
