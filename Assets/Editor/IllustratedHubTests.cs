using System;
using System.IO;
using System.Linq;
using CatMerge;
using UnityEditor;
using UnityEngine;
public static class IllustratedHubTests {
 public static void Run(){var art=Resources.Load<CozyHubArt>("CozyHubArt");if(!art||!art.background||art.sprites.Length!=20)throw new Exception("Illustrated art incomplete");foreach(var s in art.sprites){if(!s||s.rect.width<20)throw new Exception("Missing slice");var import=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(s));if(import.isReadable||import.mipmapEnabled||!import.alphaIsTransparency)throw new Exception("Wrong atlas settings");}if(!Resources.Load<Font>("Fonts/FredokaCozy"))throw new Exception("Rounded font missing");Directory.CreateDirectory("CozyHubReports");File.WriteAllText("CozyHubReports/IllustratedArt.PASS.txt","20 generated alpha sprites, background, fixed rounded font and importer checks PASS. Actual menu screenshots exported separately.");CozyHubTests.Run();}
}
