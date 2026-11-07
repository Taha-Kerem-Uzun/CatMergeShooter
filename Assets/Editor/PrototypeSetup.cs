using System;
using System.Collections.Generic;
using System.IO;
using CatMerge;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class PrototypeSetup {
 [MenuItem("Cat Merge/Open Main Menu")] public static void OpenMainMenu(){if(EditorApplication.isPlaying)throw new Exception("Stop Play Mode first.");EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");}
 [MenuItem("Cat Merge/Validate Project")]
 public static void Validate(){
  foreach(string scene in new[]{"Boot","MainMenu","LevelSelect","Game"})if(!File.Exists("Assets/Scenes/"+scene+".unity"))throw new Exception("Missing scene "+scene);
  foreach(var guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Prefabs"})){var go=AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));foreach(var t in go.GetComponentsInChildren<Transform>(true))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script "+go.name);}
  Debug.Log("CATMERGE: scene and prefab validation PASS");
 }
 public static void Build(){
  if(File.Exists("Assets/Scenes/Boot.unity"))throw new Exception("Project is already generated. Use Validate Project; existing assets are preserved.");
  EditorSettings.defaultBehaviorMode=EditorBehaviorMode.Mode2D;
  PlayerSettings.companyName="Prototype Studio";PlayerSettings.productName="CatMergeShooter";PlayerSettings.defaultScreenWidth=540;PlayerSettings.defaultScreenHeight=960;PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.prototype.catmergeshooter");
  var serialized=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);var handler=serialized.FindProperty("activeInputHandler");if(handler!=null){handler.intValue=0;serialized.ApplyModifiedPropertiesWithoutUndo();}
  var texture=new Texture2D(128,128,TextureFormat.RGBA32,false);for(int y=0;y<128;y++)for(int x=0;x<128;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(63.5f,63.5f));texture.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(63-d)));}texture.Apply();File.WriteAllBytes("Assets/Art/Cats/Placeholder.png",texture.EncodeToPNG());AssetDatabase.ImportAsset("Assets/Art/Cats/Placeholder.png");var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Art/Cats/Placeholder.png");importer.textureType=TextureImporterType.Sprite;importer.spritePixelsPerUnit=128;importer.mipmapEnabled=false;importer.SaveAndReimport();var sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Cats/Placeholder.png");
  AssetDatabase.CreateFolder("Assets/Resources","Cats");var cats=new CatData[6];var colors=new[]{new Color(.45f,.85f,1),new Color(1,.7f,.4f),new Color(.76f,.58f,1),new Color(.45f,1,.7f),new Color(1,.5f,.65f),new Color(1,.9f,.4f)};
  for(int i=0;i<6;i++){cats[i]=ScriptableObject.CreateInstance<CatData>();cats[i].level=i+1;cats[i].catName="Cat Level "+(i+1);cats[i].placeholderColor=colors[i];cats[i].mergeScore=new[]{100,250,500,1000,2000,4000}[i];AssetDatabase.CreateAsset(cats[i],"Assets/Resources/Cats/Cat"+(i+1)+".asset");}
  for(int i=0;i<5;i++){cats[i].nextLevelCat=cats[i+1];EditorUtility.SetDirty(cats[i]);}
  var levels=new LevelData[3];for(int i=0;i<3;i++){var l=ScriptableObject.CreateInstance<LevelData>();l.levelNumber=i+1;l.maximumShots=20+i*5;l.targetCatLevel=i==0?3:4;l.targetCatAmount=i==0?2:1;l.goalType=i==2?LevelGoalType.Score:LevelGoalType.CreateCats;l.targetScore=1500;
  var initial=new List<InitialCat>();for(int c=0;c<9;c++){initial.Add(new InitialCat(c,0,c<3?2:c<6?1:2));initial.Add(new InitialCat(c,1,c<3?2:c<6?1:2));}if(i>0){initial.Add(new InitialCat(1,2,3));initial.Add(new InitialCat(2,2,3));initial.Add(new InitialCat(6,2,2));initial.Add(new InitialCat(7,2,2));}l.initialBoard=initial.ToArray();levels[i]=l;AssetDatabase.CreateAsset(l,"Assets/ScriptableObjects/Levels/Level"+(i+1)+".asset");}
  var catObject=new GameObject("Cat");var node=catObject.AddComponent<CatNode>();node.Configure(cats[0],sprite,.92f);var prefab=PrefabUtility.SaveAsPrefabAsset(catObject,"Assets/Prefabs/Cats/Cat.prefab").GetComponent<CatNode>();UnityEngine.Object.DestroyImmediate(catObject);
  foreach(var name in new[]{"Boot","MainMenu","LevelSelect","Game"}){
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=9;camera.transform.position=new Vector3(0,0,-10);camera.backgroundColor=new Color(.055f,.08f,.14f);camera.clearFlags=CameraClearFlags.SolidColor;camera.gameObject.AddComponent<AudioListener>();
   if(name=="Boot")new GameObject("Boot").AddComponent<BootController>();else{
    var root=new GameObject("Game Systems");var levelManager=root.AddComponent<LevelManager>();levelManager.levels=levels;var ui=root.AddComponent<UIManager>();ui.levels=levelManager;
    if(name=="Game"){
     var grid=new GameObject("Hex Grid").AddComponent<GridManager>();var board=new GameObject("Board").AddComponent<BoardManager>();board.grid=grid;board.catPrefab=prefab;board.fallbackSprite=sprite;
     var score=root.AddComponent<ScoreManager>();var audio=root.AddComponent<AudioManager>();var merge=root.AddComponent<MergeManager>();merge.board=board;merge.score=score;merge.audioManager=audio;
     var launcher=new GameObject("Launcher").AddComponent<LauncherController>();launcher.spawnWeights=new[]{new CatWeight{cat=cats[0],weight=65},new CatWeight{cat=cats[1],weight=25},new CatWeight{cat=cats[2],weight=10}};
     var aim=launcher.gameObject.AddComponent<AimController>();var input=root.AddComponent<InputController>();var game=root.AddComponent<GameManager>();game.board=board;game.merges=merge;game.score=score;game.levels=levelManager;game.launcher=launcher;game.aim=aim;game.input=input;game.audioManager=audio;ui.game=game;
     var danger=new GameObject("Danger Line").AddComponent<LineRenderer>();danger.material=new Material(Shader.Find("Sprites/Default"));danger.positionCount=2;danger.SetPositions(new[]{new Vector3(grid.Left,game.dangerLine),new Vector3(grid.Right,game.dangerLine)});danger.startWidth=danger.endWidth=.025f;danger.startColor=danger.endColor=new Color(1,.35f,.4f,.6f);
    }
   }
   EditorSceneManager.SaveScene(scene,"Assets/Scenes/"+name+".unity");
  }
  EditorBuildSettings.scenes=Array.ConvertAll(new[]{"Boot","MainMenu","LevelSelect","Game"},n=>new EditorBuildSettingsScene("Assets/Scenes/"+n+".unity",true));AssetDatabase.SaveAssets();Validate();EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");Debug.Log("CATMERGE: SETUP COMPLETE");
 }
 public static void FinishPolish(){EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();var feedback=game.gameObject.GetComponent<GameFeedback>();if(!feedback)feedback=game.gameObject.AddComponent<GameFeedback>();feedback.merges=game.merges;feedback.board=game.board;feedback.targetCamera=Camera.main;EditorSceneManager.SaveScene(SceneManager.GetActiveScene());EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");Validate();}
 public static void RunPlayTests(){CampaignTestEntry.Run();}
 [InitializeOnLoadMethod]static void Watch(){EditorApplication.playModeStateChanged+=state=>{if(!SessionState.GetBool("CatMergeTesting",false))return;if(state==PlayModeStateChange.EnteredPlayMode){var game=UnityEngine.Object.FindAnyObjectByType<GameManager>();new GameObject("Play Test Runner").AddComponent<PrototypePlayTests>();}if(state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("CatMergeTesting",false);EditorApplication.Exit(File.Exists("PlayTests.PASS.txt")?0:1);}};}
}




