using System;
using UnityEngine;
namespace CatMerge {
public static class CozyHomeArt {
 static Sprite[] pieces;static Sprite room;
 public static Sprite Get(string name){if(pieces==null)pieces=Resources.LoadAll<Sprite>("CozyHomeSprites");return Array.Find(pieces,s=>s.name==name);}
 static readonly System.Collections.Generic.Dictionary<string,Sprite> decor=new System.Collections.Generic.Dictionary<string,Sprite>();
 public static Sprite Decor(string name){if(!decor.TryGetValue(name,out var s)||!s)decor[name]=s=Resources.Load<Sprite>("CozyRoomDecor/"+name);return s;}
 public static Sprite Room=>room?room:(room=Resources.Load<Sprite>("CozyCatRoomV2"));
}
}

