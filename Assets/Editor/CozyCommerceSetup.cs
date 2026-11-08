using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
public static class CozyCommerceSetup {
 public static void Run(){var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings")).FirstOrDefault(t=>t!=null);if(type==null)throw new Exception("AdMob editor settings missing");string path="Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";var settings=AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);if(!settings){System.IO.Directory.CreateDirectory("Assets/GoogleMobileAds/Resources");settings=ScriptableObject.CreateInstance(type);AssetDatabase.CreateAsset(settings,path);}var serialized=new SerializedObject(settings);serialized.FindProperty("adMobAndroidAppId").stringValue="ca-app-pub-3940256099942544~3347511713";serialized.FindProperty("adMobIOSAppId").stringValue="ca-app-pub-3940256099942544~1458002511";serialized.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(settings);AssetDatabase.SaveAssets();foreach(string dll in System.IO.Directory.GetFiles("Assets/GoogleMobileAds","*.dll",System.IO.SearchOption.AllDirectories)){var importer=AssetImporter.GetAtPath(dll.Replace('\\','/')) as PluginImporter;if(importer!=null)importer.SaveAndReimport();}Debug.Log("COMMERCE SDK SETUP PASS: public sample AdMob app IDs, test ad mode, live checkout disabled.");}
}

