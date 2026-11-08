using System;
using UnityEngine;
namespace CatMerge {
public static class CozyHomeArt {
 static Sprite[] pieces;static Sprite room;
 public static Sprite Get(string name){if(pieces==null)pieces=Resources.LoadAll<Sprite>("CozyHomeSprites");return Array.Find(pieces,s=>s.name==name);}
 public static Sprite Room=>room?room:(room=Resources.Load<Sprite>("CozyCatRoomV2"));
}
}

