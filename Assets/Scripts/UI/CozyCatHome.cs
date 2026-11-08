using System;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public static class CozyCatHome {
 public static bool Discovered(int rank)=>rank==1||(CampaignProgress.State.discoveredCats&(1<<(rank-1)))!=0;
 public static void Discover(int rank){int bit=1<<(rank-1);if((CampaignProgress.State.discoveredCats&bit)!=0)return;CampaignProgress.State.discoveredCats|=bit;CampaignProgress.Save();}
 public static bool Buy(int index,int cost){var state=CampaignProgress.State;int bit=1<<index;if((state.roomFurniture&bit)!=0)return true;if(state.coins<cost)return false;state.coins-=cost;state.roomFurniture|=bit;if(CampaignProgress.Save())return true;state.coins+=cost;state.roomFurniture&=~bit;return false;}
}
public partial class CozyFrontEnd {
 Button catHomeLauncher;int roomCat=1;RectTransform catHome;bool homeRoom;Text homeMessage;
 static readonly string[] CatNames={"Pamuk","Şeftali","Lavanta","Nane","Lokum","Kral Tombik","Sakura","Luna"};
 static readonly string[] CatTraits={"Uykucu • Minderleri sahiplenir.","Meraklı • Her kutuya sığacağını sanır.","Hayalperest • Güneş lekelerini kovalar.","Sakin • Saksılarla sohbet eder.","Sevecen • Herkese kafa sürter.","Gururlu • Mama saatini asla kaçırmaz.","Neşeli • Çiçekleri koklayıp hapşırır.","Hayalci • Yıldızları sayarken uyur."};
 static readonly string[] Furniture={"Pofuduk minder","Mama köşesi","Tırmalama ağacı"};
 static readonly int[] Costs={150,250,400};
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
  homeMessage=CozyUI.Text(catHome,"Home Message",room?"Eşyalar kazanılan altınlarla alınır.":"Sekiz dostunu keşfet • Albümü kaydır.",new Rect(70,1000,580,50),21,true);
  PaintedButton(catHome,"KAPAT","Play",new Rect(220,1060,280,65),()=>catHome.gameObject.SetActive(false));
 }
 void DrawAlbum(){var viewport=CozyUI.Rect(catHome,"Album Viewport");CozyUI.Place(viewport,new Rect(35,295,650,680));var hit=viewport.gameObject.AddComponent<Image>();hit.color=Color.clear;hit.raycastTarget=true;viewport.gameObject.AddComponent<RectMask2D>();var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.vertical=true;scroll.viewport=viewport;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=40;var albumRoot=CozyUI.Rect(viewport,"Eight Cat Cards");albumRoot.anchorMin=new Vector2(0,1);albumRoot.anchorMax=new Vector2(1,1);albumRoot.pivot=new Vector2(.5f,1);albumRoot.sizeDelta=new Vector2(0,1005);scroll.content=albumRoot;var cats=Resources.LoadAll<CatData>("Cats");for(int i=0;i<8;i++){int rank=i+1;bool known=CozyCatHome.Discovered(rank);float x=20+(i%3)*205,y=5+(i/3)*335;var frame=CozyUI.Image(albumRoot,"Cat card "+rank,CozyHomeArt.Get("AlbumCard"),new Rect(x,y,190,315));frame.preserveAspect=false;frame.color=known?Color.white:new Color(.83f,.81f,.86f);var cat=Array.Find(cats,c=>c.level==rank);var icon=CozyUI.Image(albumRoot,"Album Cat "+rank,cat?cat.Idle:null,new Rect(x+35,y+45,120,115));icon.color=known?Color.white:new Color(.4f,.35f,.4f,.55f);CozyUI.Text(albumRoot,"Cat Name",known?CatNames[i]:"???",new Rect(x+12,y+165,166,38),21,true);CozyUI.Text(albumRoot,"Personality",known?CatTraits[i]:"Bu kediyi oluşturarak keşfet.",new Rect(x+16,y+215,158,72),17);}}
 void DrawRoom(){var roomArt=CozyUI.Image(catHome,"Illustrated Cat Room",CozyHomeArt.Room,new Rect(65,300,590,390));roomArt.preserveAspect=false;var state=CampaignProgress.State;
  if((state.roomFurniture&1)!=0)CozyUI.Image(catHome,"Soft cushion",CozyHomeArt.Get("Cushion"),new Rect(135,535,230,145));
  if((state.roomFurniture&2)!=0)CozyUI.Image(catHome,"Food bowl",CozyHomeArt.Get("Bowl"),new Rect(400,590,130,82));
  if((state.roomFurniture&4)!=0)CozyUI.Image(catHome,"Scratch tree",CozyHomeArt.Get("ScratchTree"),new Rect(475,370,150,270));
  var cats=Resources.LoadAll<CatData>("Cats");roomCat=Mathf.Clamp(CampaignProgress.State.roomCat,1,8);if(!CozyCatHome.Discovered(roomCat))roomCat=1;var kitten=Array.Find(cats,c=>c.level==roomCat);var pet=CozyUI.Button(catHome,"Pet your cat",kitten?kitten.Idle:null,new Rect(170,475,190,170),()=>{homeMessage.SetLocalized(CozyLocalization.T(CatNames[roomCat-1])+" • "+CozyLocalization.T("Mırr…"));CozyAudio.Live.Pet();});pet.GetComponent<Image>().preserveAspect=true;
  for(int c=0;c<8;c++){int rank=c+1;var data=Array.Find(cats,k=>k.level==rank);bool known=CozyCatHome.Discovered(rank);var b=CozyUI.Button(catHome,"Room Cat "+rank,data?data.Idle:null,new Rect(82+c*70,700,65,57),()=>{if(!CozyCatHome.Discovered(rank)){homeMessage.SetLocalized("Bu kediyi oluşturarak keşfet.");return;}CampaignProgress.State.roomCat=rank;CampaignProgress.Save();OpenCatHome(true);});b.GetComponent<Image>().preserveAspect=true;b.GetComponent<Image>().color=known?Color.white:new Color(.5f,.45f,.5f,.55f);}
  for(int i=0;i<3;i++){int choice=i;bool owned=(state.roomFurniture&(1<<i))!=0;var furnitureButton=PaintedButton(catHome,CozyLocalization.T(Furniture[i])+(owned?"  ✓":"  •  "+Costs[i]+" "+CozyLocalization.T("altın")),"Tab",new Rect(85,770+i*75,550,65),()=>{if(CozyCatHome.Buy(choice,Costs[choice]))OpenCatHome(true);else homeMessage.SetLocalized("Biraz daha altın biriktir.");});CozyUI.Image(furnitureButton.transform,"Furniture preview",CozyHomeArt.Get(i==0?"Cushion":i==1?"Bowl":"ScratchTree"),new Rect(8,3,60,59));var caption=furnitureButton.GetComponentInChildren<Text>();CozyUI.Place(caption.rectTransform,new Rect(78,0,460,65));caption.fontSize=23;}
 }
}
}


