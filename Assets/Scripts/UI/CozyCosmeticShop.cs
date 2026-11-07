using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public partial class CozyFrontEnd {
 bool cosmeticShop;CozyCosmeticKind cosmeticCategory;RectTransform cosmeticModal;
 public void ShowCollection(CozyCosmeticKind kind){cosmeticShop=true;cosmeticCategory=kind;ShowHub(1);}
 void ShopCategories(){
  var a=PaintedButton(hub,"Yardımcılar","Tab",new Rect(45,211,300,52),()=>{cosmeticShop=false;ShowHub(1);});
  var b=PaintedButton(hub,"Tatlı koleksiyon","Tab",new Rect(375,211,300,52),()=>{cosmeticShop=true;ShowHub(1);});
  a.GetComponent<Image>().color=!cosmeticShop?new Color(1,.84f,.86f):Color.white;b.GetComponent<Image>().color=cosmeticShop?new Color(1,.84f,.86f):Color.white;
 }
 void BuildCosmeticShop(){
  string[] names={"Atış balonları","Figürler","Arka planlar"};
  for(int i=0;i<3;i++){var kind=(CozyCosmeticKind)i;var b=PaintedButton(hub,names[i],"Tab",new Rect(35+i*230,280,215,58),()=>ShowCollection(kind));b.GetComponentInChildren<Text>().fontSize=23;b.GetComponent<Image>().color=kind==cosmeticCategory?new Color(.9f,.82f,.98f):Color.white;}
  int row=0;
  foreach(var item in CozyCosmetics.Items){if(item.kind!=cosmeticCategory)continue;float y=360+row++*320;
   var panel=CozyUI.Panel(hub,"Cosmetic Card "+item.id,new Rect(35,y,650,300),new Color(1,.97f,.92f,.97f));
   var thumb=CozyUI.Panel(panel.transform,"Art Cushion",new Rect(15,18,240,260),new Color(.99f,.88f,.91f));
   if(item.kind==CozyCosmeticKind.Bubble)CozyUI.Image(thumb.transform,"Kitten Preview",Resources.Load<CatData>("Cats/Cat1")?.Idle,new Rect(38,53,164,164));
   var image=CozyUI.Image(thumb.transform,"Item Art",item.Sprite,new Rect(12,12,216,236));
   CozyUI.Text(panel.transform,"Item Title",item.title,new Rect(265,20,370,55),30,true);
   var desc=CozyUI.Text(panel.transform,"Item Description",item.description,new Rect(273,78,353,65),22);desc.horizontalOverflow=HorizontalWrapMode.Wrap;desc.verticalOverflow=VerticalWrapMode.Truncate;
   bool owned=CozyCosmetics.Owned(item.id),selected=owned&&CozyCosmetics.Selected(item.kind)==item.id;
   string label=selected?"SEÇİLİ":owned?"SEÇ":item.price.ToString("N0",CozyLocalization.Culture)+" Altın";
   var action=PaintedButton(panel.transform,label,"Play",new Rect(285,owned?177:148,330,owned?70:54),()=>{if(purchasePending)return;if(owned){CozyCosmetics.Select(item.kind,item.id);ShowHub(1);}else OpenCosmeticPreview(item);});action.name="Cosmetic Buy "+item.id;action.interactable=!selected&&!purchasePending;
   if(!owned){var cash=PaintedButton(panel.transform,"","Price",new Rect(285,209,330,54),()=>OpenCosmeticPreview(item));cash.name="Cosmetic Cash "+item.id;cash.gameObject.AddComponent<CozyCashPriceButton>().Initialize(item.ProductId,()=>purchasePending);}
   PaintedButton(panel.transform,"Önizle","Tab",new Rect(325,owned?255:270,250,owned?35:26),()=>OpenCosmeticPreview(item));
  }
  PaintedButton(hub,"Varsayılanı kullan","Tab",new Rect(180,1025,360,60),()=>{CozyCosmetics.Select(cosmeticCategory,"");ShowHub(1);});
  var quote=CozyStorePrices.Get(CozyCosmetics.Items[0].ProductId);
  hubStatus=CozyUI.Text(hub,"Cosmetic Status",quote.source==CozyPriceSource.Store?"Mağaza fiyatı • Altınla alma da açık":"Örnek fiyatlar • Satın alma henüz açık değil",new Rect(40,1095,640,46),20);
  var products=new System.Collections.Generic.List<string>();foreach(var item in CozyCosmetics.Items)if(item.kind==cosmeticCategory)products.Add(item.ProductId);hubStatus.gameObject.AddComponent<CozyStoreStatus>().Initialize(products.ToArray());
 }
 void CloseCosmeticPreview(){if(cosmeticModal){cosmeticModal.gameObject.SetActive(false);Destroy(cosmeticModal.gameObject);cosmeticModal=null;}}
 void OpenCosmeticPreview(CozyCosmetic item){
  CloseCosmeticPreview();cosmeticModal=CozyUI.Rect(design,"Cosmetic Preview");CozyUI.Stretch(cosmeticModal);
  var dim=CozyUI.Image(cosmeticModal,"Preview Blocker",null,new Rect(0,0,720,1280));dim.color=new Color(.25f,.13f,.23f,.65f);dim.raycastTarget=true;
  CozyUI.Panel(cosmeticModal,"Preview Card",new Rect(65,190,590,950),new Color(1,.96f,.9f));
  CozyUI.Text(cosmeticModal,"Preview Title",item.title,new Rect(100,225,520,70),36,true);
  if(item.kind==CozyCosmeticKind.Bubble){var cats=Resources.LoadAll<CatData>("Cats");foreach(var cat in cats)if(cat.level==1){CozyUI.Image(cosmeticModal,"Preview Cat",cat.Idle,new Rect(210,430,300,300));break;}}
  CozyUI.Image(cosmeticModal,"Preview Art",item.Sprite,new Rect(135,315,450,475));
  CozyUI.Text(cosmeticModal,"Preview Description",item.description,new Rect(110,790,500,65),24);
  var status=CozyUI.Text(cosmeticModal,"Preview Status","Sadece görünüm değişir.",new Rect(95,850,530,50),21);
  bool owned=CozyCosmetics.Owned(item.id);
  var buy=PaintedButton(cosmeticModal,owned?"SEÇ":item.price.ToString("N0",CozyLocalization.Culture)+" Altın", "Play",new Rect(owned?145:90,930,owned?430:255,72),()=>{
   if(purchasePending)return;bool ok=CozyCosmetics.Buy(item.id,out string message);if(ok){CloseCosmeticPreview();ShowHub(1);hubStatus.SetLocalized(message);}else status.SetLocalized(message);
  });buy.name="Confirm Cosmetic "+item.id;
  buy.interactable=!purchasePending;
  if(!owned){var hint=CozyUI.Text(cosmeticModal,"Cash Availability","",new Rect(95,1010,530,50),19);var cash=PaintedButton(cosmeticModal,"","Price",new Rect(375,930,255,72),()=>Purchase(item.ProductId));cash.name="Confirm Cash "+item.id;cash.gameObject.AddComponent<CozyCashPriceButton>().Initialize(item.ProductId,()=>purchasePending,hint);}
  PaintedButton(cosmeticModal,"KAPAT","Tab",new Rect(245,1075,230,50),CloseCosmeticPreview);
 }
}
}

