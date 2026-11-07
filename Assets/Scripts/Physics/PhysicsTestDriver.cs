using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace CatMerge {
public class PhysicsTestDriver:MonoBehaviour {
 public static Func<IEnumerator> Run;
 IEnumerator Start(){DontDestroyOnLoad(gameObject);var stack=new Stack<IEnumerator>();bool failed=false;try{stack.Push(Run());}catch(Exception ex){Debug.LogException(ex);failed=true;}
 while(stack.Count>0&&!failed){object current=null;bool done=false;try{done=!stack.Peek().MoveNext();if(!done)current=stack.Peek().Current;}catch(Exception ex){Debug.LogException(ex);failed=true;break;}if(done){stack.Pop();continue;}if(current is IEnumerator nested){stack.Push(nested);continue;}yield return current;}
#if UNITY_EDITOR
 SessionState.SetBool("PhysicsTestsPassed",!failed);EditorApplication.isPlaying=false;
#endif
 }
}
}
