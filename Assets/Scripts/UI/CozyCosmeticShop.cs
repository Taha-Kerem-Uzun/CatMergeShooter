using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public partial class CozyFrontEnd {
 bool cosmeticShop;CozyCosmeticKind cosmeticCategory;RectTransform cosmeticModal;
 public void ShowCollection(CozyCosmeticKind kind){cosmeticShop=true;cosmeticCategory=kind;ShowHub(1);}
 void ShopCategories(){
  var a=PaintedButton(hub,"PAKETLER","Tab",new Rect(45,211,300,52),()=>{cosmeticShop=false;ShowHub(1);});
  var b=PaintedButton(hub,"Tatlı koleksiyon","Tab",new Rect(375,211,300,52),()=>{cosmeticShop=true;ShowHub(1);});
  a.GetComponent<Image>().color=!cosmeticShop?new Color(1,.84f,.86f):Color.white;b.GetComponent<Image>().color=cosmeticShop?new Color(1,.84f,.86f):Color.white;
 }
 void BuildCosmeticShop(){
  string[] names={"Atış balonları","Figürler","Arka planlar"};
  for(int i=0;i<3;i++){var kind=(CozyCosmeticKind)i;var b=PaintedButton(hub,names[i],"Tab",new Rect(35+i*230,280,215,58),()=>ShowCollection(kind));b.GetComponentInChildren<Text>().fontSize=23;b.GetComponent<Image>().color=kind==cosmeticCategory?new Color(.9f,.82f,.98f):Color.white;}
  // 2x2 boutique shelf: newest tangible goods first, each standing on a wooden shelf with a hanging price tag and its material.
  var shown=new System.Collections.Generic.List<CozyCosmetic>();foreach(var item in CozyCosmetics.Items)if(item.kind==cosmeticCategory)shown.Add(item);
  shown.Sort((a,b)=>(System.Array.IndexOf(CozyCosmetics.OriginalSix,a.id)>=0?1:0).CompareTo(System.Array.IndexOf(CozyCosmetics.OriginalSix,b.id)>=0?1:0));
  for(int n=0;n<shown.Count&&n<4;n++){var item=shown[n];float x=35+(n%2)*335,y=352+(n/2)*338;BuildCosmeticTile(item,new Rect(x,y,315,326));}
  PaintedButton(hub,"Varsayılanı kullan","Tab",new Rect(180,1032,360,56),()=>{CozyCosmetics.Select(cosmeticCategory,"");ShowHub(1);});
  var quote=CozyStorePrices.Get(CozyCosmetics.Items[0].ProductId);
  hubStatus=CozyUI.Text(hub,"Cosmetic Status",quote.source==CozyPriceSource.Store?"Mağaza fiyatı • Altınla alma da açık":"Örnek fiyatlar • Satın alma henüz açık değil",new Rect(40,1095,640,46),20);
  var products=new System.Collections.Generic.List<string>();foreach(var item in CozyCosmetics.Items)if(item.kind==cosmeticCategory)products.Add(item.ProductId);hubStatus.gameObject.AddComponent<CozyStoreStatus>().Initialize(products.ToArray());
 }
 void BuildCosmeticTile(CozyCosmetic item,Rect r){
  bool owned=CozyCosmetics.Owned(item.id),selected=owned&&CozyCosmetics.Selected(item.kind)==item.id;
  var tile=CozyUI.Panel(hub,"Cosmetic Card "+item.id,r,selected?new Color(.93f,.98f,.93f,.98f):new Color(1,.97f,.92f,.98f));var t=tile.transform;
  // shelf niche: warm wall, wooden plank with a lighter front edge, soft contact shadow under the item
  CozyUI.Panel(t,"Shelf Wall",new Rect(10,10,295,190),new Color(.96f,.89f,.82f));
  var wallShade=CozyUI.Image(t,"Shelf Light",CozyGeneratedArt.SoftCircle,new Rect(40,0,235,170));wallShade.preserveAspect=false;wallShade.color=new Color(1,1,1,.55f);
  CozyUI.Panel(t,"Shelf Plank",new Rect(4,182,307,22),new Color(.74f,.52f,.34f));CozyUI.Panel(t,"Shelf Edge",new Rect(4,182,307,7),new Color(.86f,.66f,.46f));
  var contact=CozyUI.Image(t,"Contact Shadow",CozyGeneratedArt.SoftCircle,new Rect(85,166,145,26));contact.preserveAspect=false;contact.color=new Color(.35f,.2f,.15f,.35f);
  if(item.kind==CozyCosmeticKind.Bubble){CozyUI.Image(t,"Kitten Preview",Resources.Load<CatData>("Cats/Cat1")?.Idle,new Rect(110,62,95,95));CozyUI.Image(t,"Item Art",item.Sprite,new Rect(78,28,160,160));}
  else if(item.kind==CozyCosmeticKind.Background){CozyUI.Panel(t,"Swatch Frame",new Rect(104,16,108,170),new Color(.62f,.44f,.3f));var sw=CozyUI.Image(t,"Item Art",item.Sprite,new Rect(110,22,96,158));sw.preserveAspect=false;CozyUI.Image(t,"Swatch Gloss",CozyGeneratedArt.SoftCircle,new Rect(104,10,70,60)).color=new Color(1,1,1,.25f);}
  else CozyUI.Image(t,"Item Art",item.Sprite,new Rect(82,18,150,170));
  var look=CozyUI.Button(t,"Önizle "+item.id,CozyGeneratedArt.SoftCircle,new Rect(10,10,295,190),()=>OpenCosmeticPreview(item));look.GetComponent<Image>().color=new Color(1,1,1,0);
  // hanging price tag with string
  var tagString=CozyUI.Panel(t,"Tag String",new Rect(268,8,3,22),new Color(.55f,.4f,.33f));
  var tag=CozyUI.Panel(t,"Price Tag",new Rect(222,26,86,40),owned?new Color(.6f,.84f,.66f):new Color(1,.98f,.93f));tag.rectTransform.localRotation=Quaternion.Euler(0,0,-8);
  CozyUI.Panel(tag.transform,"Tag Hole",new Rect(6,15,10,10),new Color(.8f,.7f,.6f));
  var tagText=CozyUI.Text(tag.transform,"Tag Price",owned?"✓":item.price.ToString("N0",CozyLocalization.Culture),new Rect(14,0,70,40),owned?24:21,true);tagText.color=owned?Color.white:new Color(.55f,.33f,.25f);
  CozyUI.Text(t,"Item Title",item.title,new Rect(8,206,299,34),24,true);
  var material=CozyUI.Text(t,"Item Material",item.material,new Rect(8,238,299,26),17);material.color=new Color(.6f,.42f,.34f);material.fontStyle=FontStyle.Italic;
  if(owned){var choose=PaintedButton(t,selected?"SEÇİLİ":"SEÇ","Play",new Rect(48,270,220,48),()=>{if(purchasePending)return;CozyCosmetics.Select(item.kind,item.id);ShowHub(1);});choose.name="Cosmetic Buy "+item.id;choose.interactable=!selected&&!purchasePending;return;}
  var buy=PaintedButton(t,item.price.ToString("N0",CozyLocalization.Culture)+" Altın","Play",new Rect(8,270,152,48),()=>{if(!purchasePending)OpenCosmeticPreview(item);});buy.name="Cosmetic Buy "+item.id;buy.interactable=!purchasePending;Fit(buy,19);
  var cash=PaintedButton(t,"","Price",new Rect(166,270,141,48),()=>OpenCosmeticPreview(item));cash.name="Cosmetic Cash "+item.id;cash.gameObject.AddComponent<CozyCashPriceButton>().Initialize(item.ProductId,()=>purchasePending);Fit(cash,19);
 }
 static void Fit(Button b,int max){var t=b.GetComponentInChildren<Text>();t.resizeTextForBestFit=true;t.resizeTextMaxSize=max;t.resizeTextMinSize=11;t.fontSize=max;var r=t.rectTransform;r.offsetMin=new Vector2(r.offsetMin.x+10,r.offsetMin.y);r.offsetMax=new Vector2(r.offsetMax.x-10,r.offsetMax.y);}
 void CloseCosmeticPreview(){if(cosmeticModal){cosmeticModal.gameObject.SetActive(false);Destroy(cosmeticModal.gameObject);cosmeticModal=null;}}
 void OpenCosmeticPreview(CozyCosmetic item){
  CloseCosmeticPreview();cosmeticModal=CozyUI.Rect(design,"Cosmetic Preview");CozyUI.Stretch(cosmeticModal);
  var dim=CozyUI.Image(cosmeticModal,"Preview Blocker",null,new Rect(0,0,720,1280));dim.color=new Color(.25f,.13f,.23f,.65f);dim.raycastTarget=true;
  CozyUI.Panel(cosmeticModal,"Preview Card",new Rect(65,190,590,950),new Color(1,.96f,.9f));
  CozyUI.Text(cosmeticModal,"Preview Title",item.title,new Rect(100,215,520,64),36,true);
  if(!string.IsNullOrEmpty(item.material)){var m=CozyUI.Text(cosmeticModal,"Preview Material",item.material,new Rect(100,272,520,34),21);m.color=new Color(.6f,.42f,.34f);m.fontStyle=FontStyle.Italic;}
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

