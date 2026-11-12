using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// Cat room: 14 decor items placed in the illustrated room, a comfort score with level rewards,
// resident cats that nap on owned furniture, daily petting reward and small ambient life.
public static class CozyRoomCatalog {
 public class Item {public string name,sprite;public int cost,comfort;public float x,bottom,width;public bool sheet;public Vector3 rest;}
 // x = centre, bottom = feet line, width = share of room width (all normalized to the room view). rest = (x,bottom,width) of a napping spot, z=0 for none.
 public static readonly Item[] Items={
  new Item{name="Pofuduk minder",sprite="Cushion",sheet=true,cost=150,comfort=2,x=.30f,bottom=.96f,width=.21f,rest=new Vector3(.30f,.90f,.12f)},
  new Item{name="Mama köşesi",sprite="Bowl",sheet=true,cost=250,comfort=2,x=.47f,bottom=.995f,width=.10f},
  new Item{name="Tırmalama ağacı",sprite="ScratchTree",sheet=true,cost=400,comfort=4,x=.12f,bottom=.84f,width=.19f,rest=new Vector3(.135f,.47f,.10f)},
  new Item{name="Yün yumağı",sprite="Yarn",sheet=true,cost=80,comfort=1,x=.39f,bottom=.83f,width=.055f},
  new Item{name="Oyuncak fare",sprite="Mouse",cost=100,comfort=1,x=.16f,bottom=.99f,width=.08f},
  new Item{name="Pati halısı",sprite="Rug",cost=200,comfort=2,x=.50f,bottom=.93f,width=.50f},
  new Item{name="Kedi otu",sprite="Plant",cost=180,comfort=2,x=.715f,bottom=.62f,width=.09f},
  new Item{name="Kedi portresi",sprite="Painting",cost=220,comfort=2,x=.105f,bottom=.335f,width=.125f},
  new Item{name="Abajur",sprite="Lamp",cost=300,comfort=3,x=.265f,bottom=.62f,width=.075f},
  new Item{name="Karton ev",sprite="BoxHouse",cost=260,comfort=3,x=.895f,bottom=.995f,width=.16f,rest=new Vector3(.875f,.81f,.075f)},
  new Item{name="Kedi tüneli",sprite="Tunnel",cost=320,comfort=3,x=.68f,bottom=.995f,width=.20f},
  new Item{name="Hasır sepet",sprite="Basket",cost=350,comfort=3,x=.585f,bottom=.79f,width=.18f,rest=new Vector3(.585f,.73f,.12f)},
  new Item{name="Duvar basamakları",sprite="Shelves",cost=450,comfort=4,x=.875f,bottom=.40f,width=.17f,rest=new Vector3(.84f,.135f,.07f)},
  new Item{name="Akvaryum",sprite="Aquarium",cost=600,comfort=5,x=.87f,bottom=.70f,width=.20f},
 };
 public static readonly int[] LevelAt={0,3,7,12,18,25,31,37};
 public static readonly string[] LevelNames={"Boş Oda","Sıcak Köşe","Tatlı Yuva","Mırıl Evi","Pati Konağı","Patili Saray","Kedi Cenneti","Efsane Yuva"};
 public static readonly int[] LevelCoins={0,60,100,150,200,250,300,500};
 public static bool Owned(int i)=>(CampaignProgress.State.roomFurniture&(1<<i))!=0;
 public static int Comfort(){int sum=0;for(int i=0;i<Items.Length;i++)if(Owned(i))sum+=Items[i].comfort;return sum;}
 public static int Level(int comfort){int l=0;for(int i=0;i<LevelAt.Length;i++)if(comfort>=LevelAt[i])l=i;return l;}
 public static Sprite Sprite(Item item)=>item.sheet?CozyHomeArt.Get(item.sprite):CozyHomeArt.Decor(item.sprite);
 // Grants every comfort level reward not yet paid; returns the coins granted.
 public static int ClaimLevels(){var s=CampaignProgress.State;int level=Level(Comfort()),coins=0;while(s.roomComfortClaimed<level){s.roomComfortClaimed++;coins+=LevelCoins[s.roomComfortClaimed];}if(coins>0){s.coins+=coins;CampaignProgress.Save();}return coins;}
 public static int PetReward=>10+5*Level(Comfort());
 public static bool PetToday()=>CampaignProgress.State.roomPetDay==CozyDaily.Today;
 public static int ClaimPet(){if(PetToday())return 0;var s=CampaignProgress.State;int coins=PetReward;s.roomPetDay=CozyDaily.Today;s.coins+=coins;CampaignProgress.Save();return coins;}
}

public partial class CozyFrontEnd {
 const float RoomX=45,RoomY=290,RoomW=630,RoomH=420;int justBought=-1;
 RectTransform roomStage;
 void PlaceInRoom(RectTransform r,float x,float bottom,float width,Sprite sprite){float w=width*RoomW,h=sprite?w*sprite.rect.height/sprite.rect.width:w;r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(.5f,0);r.sizeDelta=new Vector2(w,h);r.anchoredPosition=new Vector2(x*RoomW,-bottom*RoomH);}
 Image RoomSprite(string name,Sprite sprite,float x,float bottom,float width){var r=CozyUI.Rect(roomStage,name);var im=r.gameObject.AddComponent<Image>();im.sprite=sprite;im.preserveAspect=true;im.raycastTarget=false;PlaceInRoom(r,x,bottom,width,sprite);return im;}
 void DrawRoom(){
  var state=CampaignProgress.State;int granted=CozyRoomCatalog.ClaimLevels();var items=CozyRoomCatalog.Items;
  CozyUI.Panel(catHome,"Room frame",new Rect(RoomX-8,RoomY-8,RoomW+16,RoomH+16),new Color(.86f,.67f,.55f));
  roomStage=CozyUI.Rect(catHome,"Room Stage");CozyUI.Place(roomStage,new Rect(RoomX,RoomY,RoomW,RoomH));roomStage.gameObject.AddComponent<RectMask2D>();
  var roomArt=CozyUI.Image(roomStage,"Illustrated Cat Room",CozyHomeArt.Room,new Rect(0,0,RoomW,RoomH));roomArt.preserveAspect=false;
  var life=roomStage.gameObject.AddComponent<CozyRoomLife>();
  for(int i=0;i<10;i++){var mote=CozyUI.Image(roomStage,"Sun mote",CozyGeneratedArt.SoftCircle,new Rect(0,0,10,10));mote.color=new Color(1,.96f,.8f,0);life.AddMote(mote.rectTransform,i);}
  // Furniture back-to-front by feet line; the rug always lies under everything.
  var order=Enumerable.Range(0,items.Length).Where(CozyRoomCatalog.Owned).OrderBy(i=>items[i].sprite=="Rug"?-1:items[i].bottom).ToList();
  var placed=new Dictionary<int,Image>();
  foreach(int i in order){var item=items[i];var sprite=CozyRoomCatalog.Sprite(item);if(!sprite)continue;var im=RoomSprite(item.name,sprite,item.x,item.bottom,item.width);placed[i]=im;if(item.sprite=="Lamp")life.AddLampGlow(RoomSprite("Lamp glow",CozyGeneratedArt.SoftCircle,item.x,item.bottom-.18f,.42f));if(i==justBought)life.Pop(im.rectTransform,true);}
  if(granted>0||justBought>=0)foreach(var kv in placed)if(kv.Key==justBought)for(int h=0;h<5;h++)life.Hearts(kv.Value.rectTransform,h);
  // Resident cats: the chosen cat plays on the rug; other discovered friends nap on owned resting spots, rotating daily.
  var cats=Resources.LoadAll<CatData>("Cats");roomCat=Mathf.Clamp(state.roomCat,1,8);if(!CozyCatHome.Discovered(roomCat))roomCat=1;
  var friends=Enumerable.Range(1,8).Where(r=>r!=roomCat&&CozyCatHome.Discovered(r)).ToList();int day=DateTime.UtcNow.DayOfYear;
  var spots=Enumerable.Range(0,items.Length).Where(i=>CozyRoomCatalog.Owned(i)&&items[i].rest.z>0).ToList();
  for(int s=0;s<spots.Count&&s<friends.Count;s++){int rank=friends[(s+day)%friends.Count];var data=Array.Find(cats,k=>k.level==rank);if(!data)continue;var rest=items[spots[s]].rest;var friend=CozyUI.Button(roomStage,"Resting cat "+rank,data.Idle,new Rect(0,0,10,10),()=>{});var fim=friend.GetComponent<Image>();Destroy(friend.GetComponent<CozyButtonFeedback>());fim.preserveAspect=true;PlaceInRoom(fim.rectTransform,rest.x,rest.y,rest.z,data.Idle);life.Breathe(fim.rectTransform,s+1);int idx=rank;friend.onClick.AddListener(()=>{life.Hearts(fim.rectTransform,0);life.Pop(fim.rectTransform,false);CozyAudio.Live.Pet();homeMessage.SetLocalized(CozyLocalization.T(CatNames[idx-1])+" • "+CozyLocalization.T("Zzz… mışıl mışıl"));});}
  var kitten=Array.Find(cats,c=>c.level==roomCat);var pet=CozyUI.Button(roomStage,"Pet your cat",kitten?kitten.Idle:null,new Rect(0,0,10,10),()=>{});var pim=pet.GetComponent<Image>();Destroy(pet.GetComponent<CozyButtonFeedback>());pim.preserveAspect=true;PlaceInRoom(pim.rectTransform,.47f,.905f,.17f,kitten?kitten.Idle:null);life.Breathe(pim.rectTransform,0);life.Wander(pim.rectTransform,.47f*RoomW);
  pet.onClick.AddListener(()=>{CozyAudio.Live.Pet();life.Pop(pim.rectTransform,false);for(int h=0;h<3;h++)life.Hearts(pim.rectTransform,h);int coins=CozyRoomCatalog.ClaimPet();string name=CozyLocalization.T(CatNames[roomCat-1]);homeMessage.SetLocalized(coins>0?name+" • "+CozyLocalization.Format("Günlük sevgi: +{0} altın",coins):name+" • "+CozyLocalization.T("Mırr…"));});
  // Comfort meter.
  int comfort=CozyRoomCatalog.Comfort(),level=CozyRoomCatalog.Level(comfort);bool max=level>=CozyRoomCatalog.LevelAt.Length-1;
  CozyUI.Panel(catHome,"Comfort card",new Rect(60,718,600,52),new Color(1,.88f,.86f));
  CozyUI.Image(catHome,"Comfort icon",CozyHomeArt.Decor("Comfort"),new Rect(66,716,56,56));
  var title=CozyUI.Text(catHome,"Comfort level",CozyLocalization.Format("Konfor {0}",level+1)+" • "+CozyLocalization.T(CozyRoomCatalog.LevelNames[level]),new Rect(126,716,330,30),21,true);title.alignment=TextAnchor.MiddleLeft;
  CozyUI.Panel(catHome,"Comfort bar back",new Rect(128,746,320,16),new Color(.93f,.78f,.8f));
  float lo=CozyRoomCatalog.LevelAt[level],hi=max?lo:CozyRoomCatalog.LevelAt[level+1];float fill=max?1:Mathf.Clamp01((comfort-lo)/(hi-lo));
  if(fill>0)CozyUI.Panel(catHome,"Comfort bar fill",new Rect(128,746,Mathf.Max(16,320*fill),16),new Color(.96f,.5f,.62f));
  var next=CozyUI.Text(catHome,"Comfort next",max?CozyLocalization.T("Oda tamamlandı!"):CozyLocalization.Format("Sonraki: +{0} altın",CozyRoomCatalog.LevelCoins[level+1]),new Rect(455,718,200,52),18,true);
  // Cat picker.
  for(int c=0;c<8;c++){int rank=c+1;var data=Array.Find(cats,k=>k.level==rank);bool known=CozyCatHome.Discovered(rank);var b=CozyUI.Button(catHome,"Room Cat "+rank,data?data.Idle:null,new Rect(82+c*70,776,62,54),()=>{if(!CozyCatHome.Discovered(rank)){homeMessage.SetLocalized("Bu kediyi oluşturarak keşfet.");return;}CampaignProgress.State.roomCat=rank;CampaignProgress.Save();justBought=-1;OpenCatHome(true);});var bi=b.GetComponent<Image>();bi.preserveAspect=true;bi.color=known?Color.white:new Color(.5f,.45f,.5f,.55f);if(rank==roomCat){var ring=CozyUI.Panel(catHome,"Chosen cat ring",new Rect(80+c*70,826,66,6),new Color(.96f,.5f,.62f));}}
  DrawDecorShop();
  if(granted>0)CozyAudio.Live.Reward(true,3);
  justBought=-1;
  if(granted>0)pendingRoomMessage=CozyLocalization.Format("Konfor {0}!",level+1)+" "+CozyLocalization.Format("+{0} altın",granted);
 }
 string pendingRoomMessage;
 void DrawDecorShop(){
  var items=CozyRoomCatalog.Items;var viewport=CozyUI.Rect(catHome,"Decor Shop");CozyUI.Place(viewport,new Rect(45,838,630,192));var hit=viewport.gameObject.AddComponent<Image>();hit.color=Color.clear;hit.raycastTarget=true;viewport.gameObject.AddComponent<RectMask2D>();var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.vertical=false;scroll.horizontal=true;scroll.viewport=viewport;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=40;
  var order=Enumerable.Range(0,items.Length).OrderBy(i=>CozyRoomCatalog.Owned(i)?1:0).ThenBy(i=>items[i].cost).ToList();
  var content=CozyUI.Rect(viewport,"Decor Cards");content.anchorMin=new Vector2(0,0);content.anchorMax=new Vector2(0,1);content.pivot=new Vector2(0,.5f);content.sizeDelta=new Vector2(order.Count*150+10,0);scroll.content=content;
  for(int k=0;k<order.Count;k++){int i=order[k];var item=items[i];bool owned=CozyRoomCatalog.Owned(i);bool afford=CampaignProgress.State.coins>=item.cost;float x=6+k*150;
   var card=CozyUI.Button(content,"Decor "+item.sprite,null,new Rect(x,6,140,180),()=>{if(scroll.velocity.magnitude>150)return;BuyDecor(i);});var ci=card.GetComponent<Image>();ci.color=owned?new Color(.9f,.97f,.92f):new Color(1,.99f,.97f);
   CozyUI.Image(card.transform,"Decor icon",CozyRoomCatalog.Sprite(item),new Rect(18,8,104,78));
   CozyUI.Text(card.transform,"Decor name",item.name,new Rect(4,86,132,42),17,true);
   CozyUI.Image(card.transform,"Comfort heart",CozyHomeArt.Decor("Heart"),new Rect(30,128,20,20));CozyUI.Text(card.transform,"Comfort value","+"+item.comfort,new Rect(52,126,60,24),17,true).alignment=TextAnchor.MiddleLeft;
   var tag=CozyUI.Panel(card.transform,"Price tag",new Rect(12,150,116,26),owned?new Color(.55f,.8f,.62f):afford?new Color(.97f,.62f,.7f):new Color(.82f,.78f,.82f));
   CozyUI.Text(card.transform,"Price",owned?"✓":item.cost.ToString(),new Rect(12,150,116,26),18,true).color=Color.white;
   if(!owned)CozyUI.Image(card.transform,"Coin",HubSprite("Coins",art.coin),new Rect(16,150,26,26));}
 }
 void BuyDecor(int i){var item=CozyRoomCatalog.Items[i];if(CozyRoomCatalog.Owned(i)){homeMessage.SetLocalized(CozyLocalization.T(item.name)+" • "+CozyLocalization.T("Odanda duruyor."));return;}if(!CozyCatHome.Buy(i,item.cost)){homeMessage.SetLocalized("Biraz daha altın biriktir.");return;}CozyAudio.Live.Reward(false,2);justBought=i;OpenCatHome(true);homeMessage.SetLocalized(pendingRoomMessage??CozyLocalization.T(item.name)+" • "+CozyLocalization.T("Odaya yerleşti!"));pendingRoomMessage=null;}
}

// Ambient life inside the room stage: breathing cats, wandering pet, sun motes, lamp glow, pop-in and floating hearts.
public class CozyRoomLife : MonoBehaviour {
 class Motion {public RectTransform r;public int kind;public float phase,start,baseX;public Vector2 basePos,velocity;public Vector3 baseScale;public Image image;}
 readonly List<Motion> list=new List<Motion>();readonly Dictionary<RectTransform,float> pop=new Dictionary<RectTransform,float>(),facing=new Dictionary<RectTransform,float>();readonly HashSet<RectTransform> breathing=new HashSet<RectTransform>();
 public void Breathe(RectTransform r,int seed){breathing.Add(r);list.Add(new Motion{r=r,kind=0,phase=seed*1.7f,baseScale=r.localScale});}
 public void Wander(RectTransform r,float x)=>list.Add(new Motion{r=r,kind=1,phase=0,baseX=x,basePos=r.anchoredPosition});
 public void AddMote(RectTransform r,int i){var m=new Motion{r=r,kind=2,phase=i*.37f,image=r.GetComponent<Image>()};Reset(m,true);list.Add(m);}
 public void AddLampGlow(Image glow){glow.color=new Color(1,.85f,.55f,.35f);list.Add(new Motion{r=glow.rectTransform,kind=3,image=glow});}
 public void Pop(RectTransform r,bool big)=>list.Add(new Motion{r=r,kind=4,start=Time.unscaledTime,phase=big?1:0,baseScale=Vector3.one});
 public void Hearts(RectTransform from,int i){var sprite=CozyHomeArt.Decor("Heart");var h=CozyUI.Image(transform,"Heart",sprite,new Rect(0,0,26,26));h.rectTransform.anchorMin=h.rectTransform.anchorMax=from.anchorMin;var p=from.anchoredPosition+new Vector2(UnityEngine.Random.Range(-.3f,.3f)*from.sizeDelta.x,from.sizeDelta.y*(1-from.pivot.y)*.9f);h.rectTransform.anchoredPosition=p;list.Add(new Motion{r=h.rectTransform,kind=5,start=Time.unscaledTime+i*.12f,basePos=p,phase=UnityEngine.Random.Range(-1f,1f),image=h});h.color=new Color(1,1,1,0);}
 void Reset(Motion m,bool first){var size=(transform as RectTransform).rect.size;if(size.x<1)size=new Vector2(630,420);m.basePos=new Vector2(UnityEngine.Random.Range(.36f,.72f)*size.x,-UnityEngine.Random.Range(.35f,.85f)*size.y);m.velocity=new Vector2(UnityEngine.Random.Range(-6f,6f),UnityEngine.Random.Range(4f,10f));m.start=Time.unscaledTime-(first?UnityEngine.Random.Range(0,6f):0);float s=UnityEngine.Random.Range(5f,11f);m.r.sizeDelta=new Vector2(s,s);m.r.anchorMin=m.r.anchorMax=new Vector2(0,1);}
 void Update(){float t=Time.unscaledTime;
  for(int i=list.Count-1;i>=0;i--){var m=list[i];if(!m.r){list.RemoveAt(i);continue;}
   switch(m.kind){
    case 0:{float b=Mathf.Sin(t*2.1f+m.phase);float k=pop.TryGetValue(m.r,out var pk)?pk:1,f=facing.TryGetValue(m.r,out var fk)?fk:1;m.r.localScale=new Vector3(f*k*m.baseScale.x*(1-.012f*b),k*m.baseScale.y*(1+.025f*b),1);break;}
    case 1:{float w=Mathf.Sin(t*.35f)*.5f+Mathf.Sin(t*.13f+1)*.5f;float hop=Mathf.Abs(Mathf.Sin(t*3.2f))*Mathf.Clamp01(Mathf.Abs(Mathf.Cos(t*.35f))*1.2f);m.r.anchoredPosition=new Vector2(m.baseX+w*60,m.basePos.y+hop*4);facing[m.r]=Mathf.Cos(t*.35f)>=0?1:-1;break;}
    case 2:{float age=t-m.start,life=6;if(age>life){Reset(m,false);age=0;}float a=Mathf.Sin(age/life*Mathf.PI);m.r.anchoredPosition=m.basePos+m.velocity*age+new Vector2(Mathf.Sin(age*1.3f+m.phase)*6,0);m.image.color=new Color(1,.96f,.8f,.55f*a);break;}
    case 3:{m.image.color=new Color(1,.85f,.55f,.28f+.06f*Mathf.Sin(t*1.6f));break;}
    case 4:{float p=Mathf.Clamp01((t-m.start)/(m.phase>0?.6f:.4f));float s=p>=1?1:1-(m.phase>0?.7f:.18f)*Mathf.Exp(-5*p)*Mathf.Cos(9*p);pop[m.r]=s;if(!breathing.Contains(m.r))m.r.localScale=new Vector3(s,s,1);if(p>=1){pop.Remove(m.r);list.RemoveAt(i);}break;}
    case 5:{float age=t-m.start;if(age<0)break;float p=age/1.1f;if(p>=1){Destroy(m.r.gameObject);list.RemoveAt(i);break;}m.r.anchoredPosition=m.basePos+new Vector2(Mathf.Sin(p*6+m.phase*3)*10+m.phase*20*p,p*80);m.image.color=new Color(1,1,1,p<.2f?p*5:1-(p-.2f)/.8f);float s=.7f+.5f*Mathf.Min(1,p*4);m.r.localScale=Vector3.one*s;break;}
   }
  }
 }
}
}
