using UnityEngine;
namespace CatMerge {public static class SpriteArt {
 public static void Draw(Rect area,Sprite sprite){if(!sprite)return;float aspect=sprite.rect.width/sprite.rect.height;float w=Mathf.Min(area.width,area.height*aspect),h=w/aspect;var rect=new Rect(area.center.x-w*.5f,area.center.y-h*.5f,w,h);GUI.DrawTextureWithTexCoords(rect,sprite.texture,new Rect(sprite.rect.x/sprite.texture.width,sprite.rect.y/sprite.texture.height,sprite.rect.width/sprite.texture.width,sprite.rect.height/sprite.texture.height));}
}}
