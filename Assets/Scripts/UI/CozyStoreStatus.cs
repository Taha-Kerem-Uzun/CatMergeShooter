using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public sealed class CozyStoreStatus:MonoBehaviour {
 string[] products;Text label;int previous=-1;float next;
 public void Initialize(params string[] ids){products=ids;label=GetComponent<Text>();Refresh();}
 void Update(){if(Time.unscaledTime<next)return;next=Time.unscaledTime+.35f;Refresh();}
 void Refresh(){if(!label||products==null||products.Length==0)return;var quote=CozyStorePrices.Get(products[0]);foreach(var id in products){var other=CozyStorePrices.Get(id);if(other.CanPurchase){quote=other;break;}}if((int)quote.source==previous)return;previous=(int)quote.source;label.SetLocalized(quote.source==CozyPriceSource.Store?(CozyCosmetics.FindProduct(products[0])!=null?"Mağaza fiyatı • Altınla alma da açık":"Satın almadan önce mağaza onayı gösterilir."):quote.source==CozyPriceSource.Unavailable?"Mağazada yok":"Örnek fiyatlar • Satın alma henüz açık değil");}
}
}
