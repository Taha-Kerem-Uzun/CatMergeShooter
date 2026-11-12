using System;
using UnityEngine;
namespace CatMerge {
public enum CozyCosmeticKind { Bubble,Figurine,Background }
public sealed class CozyCosmetic {
 public readonly string id,title,description,material;public readonly int price;public readonly CozyCosmeticKind kind;
 public CozyCosmetic(string id,string title,string description,int price,CozyCosmeticKind kind,string material=""){this.id=id;this.title=title;this.description=description;this.price=price;this.kind=kind;this.material=material;}
 public Sprite Sprite=>Resources.Load<Sprite>("Cosmetics/"+id);
 public string ProductId=>"catmerge.cosmetic."+id;
}
public static class CozyCosmetics {
 public static readonly CozyCosmetic[] Items={
  new CozyCosmetic("bubble_strawberry","Çilek Balonu","Atışına çiçekli, pembe bir dokunuş.",450,CozyCosmeticKind.Bubble,"Sedef cam • Çiçek süslü"),
  new CozyCosmetic("bubble_moon","Ay Köpüğü","Minik ay ve lavanta parıltısı.",650,CozyCosmeticKind.Bubble,"Sabun köpüğü • Ay tılsımı"),
  new CozyCosmetic("figure_teacup","Fincan Patisi","Sana eşlik eden fincan kedisi.",550,CozyCosmeticKind.Figurine,"Porselen fincan"),
  new CozyCosmetic("figure_cloud","Bulut Uykusu","Bulutunda uyuyan minik dostun.",700,CozyCosmeticKind.Figurine,"Pamuk bulut"),
  new CozyCosmetic("background_blossom","Çiçekli Yuva","Şeftali ışığında çiçekli bir köşe.",900,CozyCosmeticKind.Background,"Yağlı boya tablo"),
  new CozyCosmetic("background_moon","Lavanta Rüyası","Ay ışığında sıcacık bir kedi odası.",1100,CozyCosmeticKind.Background,"Suluboya tablo"),
  new CozyCosmetic("bubble_donut","Çilekli Donut","Pembe şekerli kaplama ve renkli serpme şeker.",500,CozyCosmeticKind.Bubble,"Fırından taze • Şeker kaplama"),
  new CozyCosmetic("bubble_knit","Örgü Yün Halka","Lavanta yünden, ahşap düğmeli el örgüsü.",600,CozyCosmeticKind.Bubble,"El örgüsü yün • Ahşap düğme"),
  new CozyCosmetic("figure_ceramic","Seramik Biblo","Kobalt çiçekli, altın tasmalı porselen kedi.",650,CozyCosmeticKind.Figurine,"Sırlı porselen • El boyaması"),
  new CozyCosmetic("figure_plush","Peluş Tekir","Düğme gözlü, dikişli yumuşacık oyuncak.",600,CozyCosmeticKind.Figurine,"Pamuklu kumaş • Düğme göz"),
  new CozyCosmetic("background_picnic","Piknik Örtüsü","Güneşte serilmiş pembe kareli örtü.",950,CozyCosmeticKind.Background,"Pamuklu kumaş • Pötikare"),
  new CozyCosmetic("background_wood","Meşe Parke","Bal rengi, damarlı ahşap zemin.",1000,CozyCosmeticKind.Background,"Doğal meşe • Cilalı")
 };
 // The original six belong to the "Tam Pati" bundle; the tangible line is sold one by one.
 public static readonly string[] OriginalSix={"bubble_strawberry","bubble_moon","figure_teacup","figure_cloud","background_blossom","background_moon"};
 public static CozyCosmetic Find(string id)=>Array.Find(Items,i=>i.id==id);
 public static CozyCosmetic FindProduct(string product)=>Array.Find(Items,i=>i.ProductId==product);
 // Called by the production adapter only after receipt validation. The UI never
 // grants ownership from a price label, a click, or an unverified callback.
 public static bool FulfillVerifiedOrder(string product,string transaction){
  var item=FindProduct(product);if(item==null||!item.Sprite||string.IsNullOrWhiteSpace(transaction))return false;
  var s=CampaignProgress.State;var previousOrders=s.fulfilledOrders??Array.Empty<string>();if(Array.IndexOf(previousOrders,transaction)>=0)return false;
  var previousOwned=s.ownedCosmetics;bool alreadyOwned=Owned(item.id);
  var orders=new string[previousOrders.Length+1];Array.Copy(previousOrders,orders,previousOrders.Length);orders[orders.Length-1]=transaction;s.fulfilledOrders=orders;
  if(!alreadyOwned){var owned=new string[(previousOwned?.Length??0)+1];if(previousOwned!=null)Array.Copy(previousOwned,owned,previousOwned.Length);owned[owned.Length-1]=item.id;s.ownedCosmetics=owned;}
  if(CampaignProgress.Save())return true;s.fulfilledOrders=previousOrders;s.ownedCosmetics=previousOwned;return false;
 }
 public static bool Owned(string id)=>Array.IndexOf(CampaignProgress.State.ownedCosmetics??Array.Empty<string>(),id)>=0;
 public static string Selected(CozyCosmeticKind kind){var s=CampaignProgress.State;return (kind==CozyCosmeticKind.Bubble?s.selectedBubble:kind==CozyCosmeticKind.Figurine?s.selectedFigurine:s.selectedBackground)??"";}
 public static Sprite Equipped(CozyCosmeticKind kind){var item=Find(Selected(kind));return item!=null&&item.kind==kind&&Owned(item.id)?item.Sprite:null;}
 static void Set(CozyCosmeticKind kind,string id){var s=CampaignProgress.State;if(kind==CozyCosmeticKind.Bubble)s.selectedBubble=id;else if(kind==CozyCosmeticKind.Figurine)s.selectedFigurine=id;else s.selectedBackground=id;}
 public static bool Select(CozyCosmeticKind kind,string id){
  if(!string.IsNullOrEmpty(id)){var item=Find(id);if(item==null||item.kind!=kind||!Owned(id)||!item.Sprite)return false;}
  string old=Selected(kind);Set(kind,id??"");if(CampaignProgress.Save())return true;Set(kind,old);return false;
 }
 // All prices use earned in-game coins. An already-owned item can never charge twice.
 public static bool Buy(string id,out string message){
  var item=Find(id);if(item==null||!item.Sprite){message="Görsel yüklenemedi.";return false;}
  if(Owned(id)){message="Zaten koleksiyonunda.";return Select(item.kind,id);}
  var s=CampaignProgress.State;if(s.coins<item.price){message="Biraz daha altın biriktir.";return false;}
  var old=s.ownedCosmetics;string previous=Selected(item.kind);var owned=new string[(old?.Length??0)+1];if(old!=null)Array.Copy(old,owned,old.Length);owned[owned.Length-1]=id;
  s.coins-=item.price;s.ownedCosmetics=owned;Set(item.kind,id);
  if(CampaignProgress.Save()){message="Koleksiyonuna eklendi ve seçildi!";return true;}
  s.coins+=item.price;s.ownedCosmetics=old;Set(item.kind,previous);message="Kaydedilemedi. Altının korunuyor.";return false;
 }
}
}
