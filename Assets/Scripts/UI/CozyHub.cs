using System;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public partial class CozyFrontEnd {
 RectTransform hub;int hubTab,requestVersion;Text hubStatus;
 Color Cream=>new Color(1,.95f,.89f,.98f);Color Pink=>new Color(1,.71f,.8f);Color Lilac=>new Color(.85f,.79f,.96f);
 public Button ShopButton{get;private set;}public Button RankButton{get;private set;}
 void BuildHub(){
  
  hub=CozyUI.Rect(design,"Cozy Hub Content");CozyUI.Stretch(hub);
  ShopButton=Tab("MAĞAZA",HubSprite("Shop",art.coin),30,()=>ShowHub(1));var giftBadge=CozyUI.Image(ShopButton.transform,"Daily Gift Badge",HubSprite("NavPaw"),new Rect(150,-6,36,36));giftBadge.color=new Color(1,.5f,.66f);giftBadge.raycastTarget=false;giftBadge.gameObject.AddComponent<CozyDailyGiftBadge>();PlayButton=Tab("OYNA",HubSprite("NavPaw",art.paw),265,()=>ShowHub(0));LevelsButton=PlayButton;RankButton=Tab("SIRALAMA",HubSprite("Trophy",art.trophy),500,()=>ShowHub(2));
  SettingsButton=CozyUI.Button(design,"Settings",HubSprite("Gear",art.settingsIcon),new Rect(628,112,65,65),OpenSettings);var menuPetals=CozyUI.Rect(design,"Menu Petals");CozyUI.Stretch(menuPetals);menuPetals.gameObject.AddComponent<CozyUIPetals>();ShowHub(0);if(CozyTournament.ShowPanelOnMenu){CozyTournament.ShowPanelOnMenu=false;OpenTournament();}
 }
 Sprite HubSprite(string name,Sprite fallback=null)=>CozyHubArt.Live?CozyHubArt.Live.Get(name):fallback;
 Image Paint(Transform parent,string name,string key,Rect rect){var image=CozyUI.Image(parent,name,HubSprite(key),rect);image.type=(key.EndsWith("Card")||key=="RankRow")?Image.Type.Sliced:Image.Type.Simple;if(key=="RankRow")image.pixelsPerUnitMultiplier=image.sprite.rect.height/rect.height;image.preserveAspect=false;return image;}
 Button PaintedButton(Transform parent,string caption,string key,Rect rect,UnityEngine.Events.UnityAction action){var b=CozyUI.Button(parent,caption,HubSprite(key),rect,action);var im=b.GetComponent<Image>();im.type=key=="Tab"?Image.Type.Sliced:Image.Type.Simple;if(key=="Tab")im.pixelsPerUnitMultiplier=im.sprite.rect.height/rect.height;im.preserveAspect=false;CozyUI.Text(b.transform,"Caption",caption,new Rect(0,0,rect.width,rect.height),caption=="OYNA"?35:25,true);return b;}
 Button Tab(string caption,Sprite icon,float x,UnityEngine.Events.UnityAction action){var b=PaintedButton(design,"","Tab",new Rect(x,1155,190,108),action);b.name=caption;CozyUI.Image(b.transform,"Icon",icon,new Rect(61,2,68,65));CozyUI.Text(b.transform,"Caption",caption,new Rect(0,65,190,35),23,true);return b;}
 Button LabelButton(Transform parent,string caption,Rect rect,UnityEngine.Events.UnityAction action,Color color){return PaintedButton(parent,caption,caption=="OYNA"?"Play":"Tab",rect,action);}
 public void ShowHub(int tab){CloseDailyQuests();if(catHomeLauncher)catHomeLauncher.gameObject.SetActive(tab==0);hubTab=tab;requestVersion++;foreach(Transform child in hub){child.gameObject.SetActive(false);Destroy(child.gameObject);}Paint(hub,"Title","Title",new Rect(65,104,590,110));CozyUI.Text(hub,"Title Text",tab==0?"KEDİ YOLU":tab==1?"MAĞAZA":"SIRALAMA",new Rect(110,125,500,65),40,true);if(tab==0)BuildPath();else if(tab==1)BuildMonetizationShop();else BuildRanks();}
 void BuildPath(){chapterLabel=CozyUI.Text(hub,"Map Hint","Yolu kaydır, patilerini takip et",new Rect(250,205,430,40),18,true);var viewport=CozyUI.Rect(hub,"Scrollable Cat Road");CozyUI.Place(viewport,new Rect(40,250,640,610));PathView=viewport.gameObject.AddComponent<CozyScrollPath>();PathView.Initialize(this,levels);{var back=LabelButton(hub,"ŞU ANKİ BÖLÜME DÖN",CozyTournament.Enabled?new Rect(50,874,300,52):new Rect(180,874,360,52),()=>PathView.Focus(CampaignProgress.State.highestUnlocked-1),Cream);FitText(back,23);}if(CozyTournament.Enabled)BuildTournamentButton(new Rect(370,874,300,52));CozyUI.Text(hub,"Current Level","Bölüm "+CampaignProgress.State.highestUnlocked,new Rect(145,925,430,42),27,true);LabelButton(hub,"OYNA",new Rect(155,975,410,100),Play,Pink).gameObject.AddComponent<CozyIdlePulse>();var mascot=CozyUI.Image(hub,"Mascot",HubSprite("Mascot"),new Rect(15,960,140,140)).gameObject.AddComponent<CozyIdlePulse>();mascot.scale=.02f;mascot.bob=5;mascot.speed=1.8f;BuildDailyRow();}
 void ShopSlot(Transform parent,string key,float x,string amount,string label){CozyUI.Image(parent,label+" Icon",HubSprite(key),new Rect(x+25,118,60,42));CozyUI.Text(parent,label+" Amount",amount,new Rect(x,154,110,39),27,true);CozyUI.Text(parent,label+" Label",label,new Rect(x,185,110,36),23,true);}
 void BuildShop(){ShopCategories();if(cosmeticShop){BuildCosmeticShop();return;}
 for(int i=0;i<CozyCatalog.Bundles.Length;i++){var b=CozyCatalog.Bundles[i];var root=CozyUI.Rect(hub,"Bundle Card "+i);CozyUI.Place(root,new Rect(30,280+i*245,660,260));var card=Paint(root,"Card Art",i==0?"MiniCard":i==1?"CozyCard":"BigCard",new Rect(0,0,660,260));card.pixelsPerUnitMultiplier=1.5f;
 CozyUI.Text(root,"Bundle Title",b.title,new Rect(35,78,400,44),30,true);
 ShopSlot(root,"Coins",25,b.coins.ToString("N0",CozyLocalization.Culture),"Altın");ShopSlot(root,"ExtraShot",138,"+"+b.shots,"Atış");ShopSlot(root,"AimIcon",250,b.aim.ToString(),"Sallama");if(b.rerolls>0)ShopSlot(root,"SwapIcon",362,b.rerolls.ToString(),"Değişim");
 var purchase=PaintedButton(root,"","Price",new Rect(485,157,150,70),()=>Purchase(b.id));purchase.name="Purchase";var caption=purchase.GetComponentInChildren<Text>();CozyUI.Place(caption.rectTransform,new Rect(12,0,126,70));caption.fontSize=28;caption.resizeTextForBestFit=true;caption.resizeTextMinSize=18;caption.resizeTextMaxSize=28;caption.horizontalOverflow=HorizontalWrapMode.Wrap;var colors=purchase.colors;colors.disabledColor=Color.white;purchase.colors=colors;purchase.gameObject.AddComponent<CozyCashPriceButton>().Initialize(b.id,()=>purchasePending);
 }
 hubStatus=CozyUI.Text(hub,"Store Status","",new Rect(45,1048,630,32),18);var provider=CozyStoreProvider.Current;hubStatus.SetLocalized(provider&&provider.Ready?"Satın almadan önce mağaza onayı gösterilir.":"Örnek fiyatlar • Satın alma henüz açık değil");
 hubStatus.gameObject.AddComponent<CozyStoreStatus>().Initialize(System.Array.ConvertAll(CozyCatalog.Bundles,b=>b.id));
 var state=CampaignProgress.State;CozyUI.Text(hub,"Inventory",$"Çantam: {state.extraShots} Atış · {state.bombs} Bomba · {state.aimHelpers} Sallama · {state.rerolls} Değişim",new Rect(35,1090,650,40),21,true);
 }
 bool purchasePending;
 void Purchase(string id){
  var store=CozyStoreProvider.Current;var item=CozyCosmetics.FindProduct(id);
  if(purchasePending||!store||!CozyStorePrices.Get(id,store).CanPurchase||(item!=null&&CozyCosmetics.Owned(item.id)))return;
  purchasePending=true;CloseCosmeticPreview();ShowHub(1);int version=requestVersion;bool completed=false;
  try{store.Purchase(id,message=>{if(completed)return;completed=true;purchasePending=false;if(item!=null&&CozyCosmetics.Owned(item.id))CozyCosmetics.Select(item.kind,item.id);if(this&&hubTab==1&&requestVersion==version){ShowHub(1);hubStatus.SetLocalized(message);}});}
  catch(System.Exception ex){completed=true;purchasePending=false;Debug.LogWarning("Store request failed: "+ex.GetType().Name);if(this&&hubTab==1){ShowHub(1);hubStatus.SetLocalized("Satın alma başlatılamadı. Tekrar deneyebilirsin.");}}
 }
 void BuildRanks(){LabelButton(hub,"Rekorlarım",new Rect(45,215,200,60),BuildPersonalRanks,Cream);LabelButton(hub,"Arkadaşlar",new Rect(260,215,200,60),()=>FetchRanks(true),Cream);LabelButton(hub,"Dünya",new Rect(475,215,200,60),()=>FetchRanks(false),Cream);Paint(hub,"Your Score","RankRow",new Rect(45,300,630,110));CozyUI.Text(hub,"Your Score Text","Sen • "+CampaignProgress.State.totalTrophies+" kupa",new Rect(175,322,450,65),32,true);BuildPersonalRanks();}
 RectTransform rankRows;
 void ClearRankRows(){requestVersion++;if(rankRows){rankRows.gameObject.SetActive(false);Destroy(rankRows.gameObject);}rankRows=CozyUI.Rect(hub,"Rank Rows");CozyUI.Stretch(rankRows);}
 void BuildPersonalRanks(){ClearRankRows();CozyUI.Text(rankRows,"Explanation","Kendi bölüm rekorların • Hedefle karşılaştır",new Rect(40,425,640,50),23,true);var scores=CampaignProgress.State.bestScores;var ids=new System.Collections.Generic.List<int>();for(int i=0;i<Mathf.Min(scores.Length,levels.Count);i++)if(scores[i]>0)ids.Add(i);ids.Sort((a,b)=>scores[b].CompareTo(scores[a]));for(int j=0;j<Mathf.Min(5,ids.Count);j++){int index=ids[j];float y=495+j*105;Paint(rankRows,"Record","RankRow",new Rect(45,y,630,92));CozyUI.Text(rankRows,"Record Text",$"Bölüm {index+1}     {scores[index]:N0}\nHedef puan: {levels.Get(index).physicsPuzzle.parScore:N0}",new Rect(195,y+5,440,80),24,true);}if(ids.Count==0){CozyUI.Image(rankRows,"Sleeping Cat",HubSprite("Mascot"),new Rect(210,725,300,230));}if(ids.Count==0)CozyUI.Text(rankRows,"Empty","Yeni oynadığın bölümlerin puanları burada görünecek.",new Rect(65,540,590,120),27,true);}
 void FetchRanks(bool friends){ClearRankRows();int version=requestVersion;var status=CozyUI.Text(rankRows,"Online Status","Sıralama yükleniyor…",new Rect(60,450,600,100),26,true);var service=UnityEngine.Object.FindAnyObjectByType<CozyLeaderboardProvider>();if(!service||!service.Ready){status.SetLocalized("Çevrimiçi sıralama henüz bağlı değil.\nRekorlarım sekmesinde gerçek puanlarını görebilirsin.");return;}service.Fetch(friends,(rows,error)=>{if(!this||version!=requestVersion)return;status.SetLocalized(error??"");if(rows==null)return;for(int i=0;i<Mathf.Min(rows.Length,5);i++){var r=rows[i];float y=550+i*100;Paint(rankRows,"Rank","RankRow",new Rect(45,y,630,90));CozyUI.Text(rankRows,"Rank Text",$"{r.rank}   {r.name}     {r.score:N0}",new Rect(185,y,450,90),27,true);}});}
}
}





