using System;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public static class CozyCatHome {
 public static bool Discovered(int rank)=>rank==1||(CampaignProgress.State.discoveredCats&(1<<(rank-1)))!=0;
 public static bool Discover(int rank){int bit=1<<(rank-1);if((CampaignProgress.State.discoveredCats&bit)!=0)return false;CampaignProgress.State.discoveredCats|=bit;CampaignProgress.Save();return true;}
 public static bool Buy(int index,int cost){var state=CampaignProgress.State;int bit=1<<index;if((state.roomFurniture&bit)!=0)return true;if(state.coins<cost)return false;state.coins-=cost;state.roomFurniture|=bit;if(CampaignProgress.Save())return true;state.coins+=cost;state.roomFurniture&=~bit;return false;}
}
public partial class CozyFrontEnd {
 Button catHomeLauncher;int roomCat=1;RectTransform catHome;bool homeRoom;Text homeMessage;
 public static readonly string[] CatNames={"Pamuk","Şeftali","Lavanta","Nane","Lokum","Kral Tombik","Sakura","Luna"};
 static readonly string[] CatTraits={"Uykucu • Minderleri sahiplenir.","Meraklı • Her kutuya sığacağını sanır.","Hayalperest • Güneş lekelerini kovalar.","Sakin • Saksılarla sohbet eder.","Sevecen • Herkese kafa sürter.","Gururlu • Mama saatini asla kaçırmaz.","Neşeli • Çiçekleri koklayıp hapşırır.","Hayalci • Yıldızları sayarken uyur."};
 void BuildCatHome(){
  catHomeLauncher=PaintedButton(design,"ALBÜM / ODA","Tab",new Rect(34,213,205,48),()=>OpenCatHome(false));
  catHome=CozyUI.Rect(design,"Cat Album and Room");CozyUI.Stretch(catHome);catHome.gameObject.SetActive(false);
 }
 public void OpenCatHome(bool room){homeRoom=room;foreach(Transform child in catHome){child.gameObject.SetActive(false);Destroy(child.gameObject);}catHome.gameObject.SetActive(true);
  var shade=CozyUI.Image(catHome,"Blocker",null,new Rect(0,0,720,1280));shade.color=new Color(.23f,.12f,.21f,.7f);shade.raycastTarget=true;
  CozyUI.Panel(catHome,"Cream home card",new Rect(30,120,660,1010),new Color(1,.95f,.9f));
  CozyUI.Text(catHome,"Heading",room?"KEDİ ODAM":"KEDİ ALBÜMÜ",new Rect(80,140,560,65),36,true);
  PaintedButton(catHome,"ALBÜM","Tab",new Rect(65,215,270,65),()=>OpenCatHome(false));PaintedButton(catHome,"ODAM","Tab",new Rect(385,215,270,65),()=>OpenCatHome(true));
  if(room)DrawRoom();else DrawAlbum();
  homeMessage=CozyUI.Text(catHome,"Home Message",room?(pendingRoomMessage??(CozyRoomCatalog.PetToday()?"Eşyaları kaydır • Dokun ve satın al.":"Kedini sev • Günlük altın seni bekliyor!")):"Sekiz dostunu keşfet • Albümü kaydır.",room?new Rect(60,1030,600,32):new Rect(70,1000,580,50),room?19:21,true);if(room)pendingRoomMessage=null;
  PaintedButton(catHome,"KAPAT","Play",room?new Rect(230,1066,260,56):new Rect(220,1060,280,65),()=>catHome.gameObject.SetActive(false));
 }
 void DrawAlbum(){var viewport=CozyUI.Rect(catHome,"Album Viewport");CozyUI.Place(viewport,new Rect(35,295,650,680));var hit=viewport.gameObject.AddComponent<Image>();hit.color=Color.clear;hit.raycastTarget=true;viewport.gameObject.AddComponent<RectMask2D>();var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.vertical=true;scroll.viewport=viewport;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=40;var albumRoot=CozyUI.Rect(viewport,"Eight Cat Cards");albumRoot.anchorMin=new Vector2(0,1);albumRoot.anchorMax=new Vector2(1,1);albumRoot.pivot=new Vector2(.5f,1);albumRoot.sizeDelta=new Vector2(0,1005);scroll.content=albumRoot;var cats=Resources.LoadAll<CatData>("Cats");for(int i=0;i<8;i++){int rank=i+1;bool known=CozyCatHome.Discovered(rank);float x=20+(i%3)*205,y=5+(i/3)*335;var frame=CozyUI.Image(albumRoot,"Cat card "+rank,CozyHomeArt.Get("AlbumCard"),new Rect(x,y,190,315));frame.preserveAspect=false;frame.color=known?Color.white:new Color(.83f,.81f,.86f);var cat=Array.Find(cats,c=>c.level==rank);var icon=CozyUI.Image(albumRoot,"Album Cat "+rank,cat?cat.Idle:null,new Rect(x+35,y+45,120,115));icon.color=known?Color.white:new Color(.4f,.35f,.4f,.55f);CozyUI.Text(albumRoot,"Cat Name",known?CatNames[i]:"???",new Rect(x+12,y+165,166,38),21,true);CozyUI.Text(albumRoot,"Personality",known?CatTraits[i]:"Bu kediyi oluşturarak keşfet.",new Rect(x+16,y+215,158,72),17);}}
}
}


