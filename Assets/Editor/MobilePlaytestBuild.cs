using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class MobilePlaytestBuild {
 public static void Android(){Build(BuildTarget.Android);}
 public static void IOS(){Build(BuildTarget.iOS);}
 public static void Windows(){Build(BuildTarget.StandaloneWindows64);}
 static void Build(BuildTarget target){
  Directory.CreateDirectory("MobileTestReports");
  if(!BuildPipeline.IsBuildTargetSupported(BuildPipeline.GetBuildTargetGroup(target),target))throw new Exception("Missing build module: "+target);
  string root=Environment.GetEnvironmentVariable("MEWLUME_PLAYTEST_OUTPUT");if(string.IsNullOrEmpty(root))root=Path.GetFullPath("Builds/Playtests");
  string folder=Path.Combine(root,target==BuildTarget.Android?"Android":target==BuildTarget.iOS?"iOS-Xcode":"Windows");Directory.CreateDirectory(folder);
  string output=target==BuildTarget.Android?Path.Combine(folder,"CatMergeShooter-Test.apk"):target==BuildTarget.iOS?folder:Path.Combine(folder,"CatMergeShooter-Test.exe");
  var named=target==BuildTarget.Android?NamedBuildTarget.Android:target==BuildTarget.iOS?NamedBuildTarget.iOS:NamedBuildTarget.Standalone;
  string settingsFile="ProjectSettings/ProjectSettings.asset";byte[] before=File.ReadAllBytes(settingsFile);
  var oldBackend=PlayerSettings.GetScriptingBackend(named);string oldId=PlayerSettings.GetApplicationIdentifier(named);string oldProduct=PlayerSettings.productName;
  bool oldBundle=EditorUserBuildSettings.buildAppBundle;
  var oldOrientation=PlayerSettings.defaultInterfaceOrientation;var oldArchitectures=PlayerSettings.Android.targetArchitectures;bool oldKeystore=PlayerSettings.Android.useCustomKeystore;var oldSdk=PlayerSettings.Android.targetSdkVersion;
  try{
   PlayerSettings.productName="Cat Merge Playtest";
   if(target!=BuildTarget.StandaloneWindows64){PlayerSettings.SetApplicationIdentifier(named,"com.prototype.catmergeshooter.playtest");PlayerSettings.SetScriptingBackend(named,ScriptingImplementation.IL2CPP);}
   if(target==BuildTarget.Android){EditorUserBuildSettings.buildAppBundle=false;PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;PlayerSettings.Android.useCustomKeystore=false;PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;}
   PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
   var options=new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName=output,target=target,options=BuildOptions.CompressWithLz4HC};
   if(target!=BuildTarget.Android){options.options|=BuildOptions.Development;options.extraScriptingDefines=new[]{"MEWLUME_PLAYTEST"};}
   var report=BuildPipeline.BuildPlayer(options);var s=report.summary;
   File.WriteAllText("MobileTestReports/Build-"+target+".txt",$"Result: {s.result}\nTarget: {target}\nOutput: {output}\nBytes: {s.totalSize}\nErrors: {s.totalErrors}\nWarnings: {s.totalWarnings}\nDuration: {s.totalTime}\nAndroid test package; no live payments.\n");
   if(s.result!=BuildResult.Succeeded)throw new Exception("Playtest build failed: "+s.result);
   Debug.Log("PLAYTEST BUILD PASS: "+output);
  }finally{
   if(target!=BuildTarget.StandaloneWindows64){PlayerSettings.SetScriptingBackend(named,oldBackend);PlayerSettings.SetApplicationIdentifier(named,oldId);}PlayerSettings.productName=oldProduct;EditorUserBuildSettings.buildAppBundle=oldBundle;
   PlayerSettings.defaultInterfaceOrientation=oldOrientation;PlayerSettings.Android.targetArchitectures=oldArchitectures;PlayerSettings.Android.useCustomKeystore=oldKeystore;PlayerSettings.Android.targetSdkVersion=oldSdk;
   // Also restore settings not individually listed above, including target SDK,
   // orientation and signing. Do not leave test package IDs in release settings.
   File.WriteAllBytes(settingsFile,before);AssetDatabase.Refresh();
  }
 }
}
