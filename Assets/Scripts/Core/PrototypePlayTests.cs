#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
namespace CatMerge {
public class PrototypePlayTests:MonoBehaviour {
 int passed;GameManager game;bool errors;
 void Check(bool condition,string message){if(!condition)throw new Exception(message);passed++;if(!message.StartsWith("Hex adjacency"))Debug.Log("CATMERGE TEST PASS: "+message);}
 void Error(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors=true;}
 IEnumerator Start(){if(File.Exists("PlayTests.PASS.txt"))File.Delete("PlayTests.PASS.txt");DontDestroyOnLoad(gameObject);Application.logMessageReceived+=Error;yield return null;game=UnityEngine.Object.FindAnyObjectByType<GameManager>();var routine=Run();bool done=false;while(!done){object next=null;try{if(!routine.MoveNext())done=true;else next=routine.Current;}catch(Exception ex){Debug.LogException(ex);done=true;errors=true;}if(!done)yield return next;}
 if(!errors)File.WriteAllText("PlayTests.PASS.txt",passed+" assertions passed in Unity Play Mode. "+DateTime.UtcNow.ToString("u"));Application.logMessageReceived-=Error;EditorApplication.isPlaying=false;}
 IEnumerator Run(){
 Check(game.board.Nodes.Count==18,"Initial board / scene references");var grid=game.board.grid;
 foreach(var c in grid.Cells())foreach(var n in grid.Neighbors(c))Check(grid.Neighbors(n).Contains(c),"Hex adjacency symmetry "+c+" -> "+n);
 game.board.Clear();game.board.Add(new Vector2Int(3,0),game.Cat(1));game.board.Add(new Vector2Int(4,0),game.Cat(1));game.board.Add(new Vector2Int(3,1),game.Cat(1));game.board.Add(new Vector2Int(4,1),game.Cat(1));
 Check(game.board.Connected(new Vector2Int(3,1)).Count==4,"BFS finds connected four");
 // Four level-1 cats collapse at (3,0), then join two level-2 cats.
 game.board.Add(new Vector2Int(2,0),game.Cat(2));game.board.Add(new Vector2Int(2,1),game.Cat(2));
 yield return game.merges.Resolve(new Vector2Int(3,1));Check(game.score.Score==600,"Chain score 100 + 250 x2");Check(game.score.Combo==2,"Chain combo x2");Check(game.board.Nodes.Count==1&&game.board.Nodes.First().Value.Data.level==3,"Four-cat merge followed by chain upgrade");Check(game.levels.Created==1,"Created-cat goal records merges");
 game.levels.Record(game.Cat(3));Check(game.levels.Complete(game.score.Score),"Level 1 goal completion");game.Finish(true);Check(game.State==GameState.Won,"Win state");
 game.levels.Load(1);game.levels.Record(game.Cat(4));Check(game.levels.Complete(0),"Level 2 goal");game.levels.Load(2);Check(!game.levels.Complete(1499)&&game.levels.Complete(1500),"Level 3 score threshold");
 game.board.Clear();var origin=game.launcher.origin;var dir=new Vector2(.9f,.44f).normalized;var hit=ShotGeometry.Cast(game.board,origin,dir,40);Check(hit.wall,"Bank shot wall collision");var reflected=new Vector2(-dir.x,dir.y);Check(ShotGeometry.Cast(game.board,hit.point+reflected*.001f,reflected,40).distance>0,"Reflected trajectory");
 Check(game.board.Snap(new Vector2(0,grid.top),null,out var snap)&&snap.y==0,"Ceiling snap");game.board.Add(snap,game.Cat(1));Check(game.board.Snap(grid.Position(snap)+Vector2.down,snap,out var adjacent)&&grid.Neighbors(snap).Contains(adjacent),"Contact snaps to free neighbor");
 game.launcher.forceCatLevel=2;Check(game.launcher.Pick().level==2,"Forced level debug");game.launcher.forceCatLevel=0;
 // Test actual projectile movement, bounce, attach, and shoot limit from a clean scene.
 UnityEngine.SceneManagement.SceneManager.LoadScene("Game");yield return null;game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.board.Clear();game.launcher.projectileSpeed=45;int before=game.Shots;game.Shoot(new Vector2(.9f,.44f).normalized);float until=Time.realtimeSinceStartup+8;while(game.State==GameState.Resolving&&Time.realtimeSinceStartup<until)yield return null;
 Check(game.State==GameState.Playing&&game.board.Nodes.Count==1,"Live projectile bank shot attaches");Check(game.Shots==before-1,"Shot decrements once");game.Pause();Check(game.State==GameState.Paused&&Time.timeScale==0,"Pause");game.Pause();Check(Time.timeScale==1,"Resume");
 game.board.Clear();game.dangerLine=100;game.Shoot(Vector2.up);until=Time.realtimeSinceStartup+8;while(game.State==GameState.Resolving&&Time.realtimeSinceStartup<until)yield return null;Check(game.State==GameState.Lost,"Danger line failure");
 UnityEngine.SceneManagement.SceneManager.LoadScene("Game");yield return null;game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.board.Clear();game.launcher.forceCatLevel=2;game.launcher.ResetQueue();game.launcher.projectileSpeed=100;
game.board.Add(new Vector2Int(4,0),game.Cat(2));game.board.Add(new Vector2Int(5,0),game.Cat(2));game.levels.Record(game.Cat(3));game.Shoot((game.board.grid.Position(new Vector2Int(4,1))-game.launcher.origin).normalized);until=Time.realtimeSinceStartup+8;while(game.State==GameState.Resolving&&Time.realtimeSinceStartup<until)yield return null;Check(game.State==GameState.Won,"Actual shot merge triggers level complete");
UnityEngine.SceneManagement.SceneManager.LoadScene("Game");yield return null;game=UnityEngine.Object.FindAnyObjectByType<GameManager>();game.launcher.projectileSpeed=1000;for(int i=0;i<20;i++){game.board.Clear();game.Shoot(Vector2.up);until=Time.realtimeSinceStartup+3;while(game.State==GameState.Resolving&&Time.realtimeSinceStartup<until)yield return null;}Check(game.Shots==0&&game.State==GameState.Lost,"Shot exhaustion triggers level failed");
Debug.Log("CATMERGE: PLAY TESTS COMPLETE");
 }
}
}
#endif


