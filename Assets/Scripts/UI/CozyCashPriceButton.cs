using System;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
/// <summary>Store-formatted prices remain untouched by UI language or coin formatting.</summary>
public sealed class CozyCashPriceButton:MonoBehaviour {
 public string ProductId {get;private set;}
 public CozyPriceQuote Quote {get;private set;}
 Button button;Text caption,hint;Func<bool> busy;float nextRefresh;string lastPrice,lastLanguage;
 public void Initialize(string id,Func<bool> isBusy,Text status=null){ProductId=id;button=GetComponent<Button>();caption=GetComponentInChildren<Text>();busy=isBusy;hint=status;Refresh();}
 void OnEnable(){CozyLocalization.Changed+=LanguageChanged;}
 void OnDisable(){CozyLocalization.Changed-=LanguageChanged;}
 void LanguageChanged(){lastPrice=null;Refresh();}
 void Update(){if(Time.unscaledTime<nextRefresh)return;nextRefresh=Time.unscaledTime+.35f;Refresh();}
 public void Refresh(){if(!button||string.IsNullOrEmpty(ProductId))return;Quote=CozyStorePrices.Get(ProductId);button.interactable=Quote.CanPurchase&&!(busy?.Invoke()??false);
  string label=Quote.source==CozyPriceSource.Unavailable?CozyLocalization.T(Quote.label):Quote.label;
  if(lastPrice!=label||lastLanguage!=CozyLocalization.Current){lastPrice=label;lastLanguage=CozyLocalization.Current;var localized=caption.GetComponent<CozyLocalizedText>();if(localized){localized.SetNative(CozyLocalization.Current);localized.SetSource(label);}else caption.text=label;}
  if(hint)hint.SetLocalized(Quote.source==CozyPriceSource.Preview?"Örnek fiyatlar • Satın alma henüz açık değil":Quote.source==CozyPriceSource.Unavailable?"Mağazada yok":"Mağaza fiyatı • Onay Google Play'de.");
 }
}
}
