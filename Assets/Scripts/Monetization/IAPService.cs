using System;
using UnityEngine;
namespace CatMerge {
// Single entry point for purchases. Uses whichever IIAPService provider is alive:
// MockStoreProvider in the Editor (MonetizationConfig.useMockIapInEditor), otherwise CozyGooglePlayStore (Unity IAP).
public static class IAPService {
 public static IIAPService Provider=>CozyStoreProvider.Current;
 public static bool Ready=>Provider!=null&&Provider.Ready;
 public static void Purchase(string product,Action<string> completed){var p=Provider;if(p==null||!p.CanPurchaseProduct(product)){completed?.Invoke("Mağaza şu anda hazır değil.");return;}p.Purchase(product,completed);}
 public static void Restore(Action<string> completed){var p=Provider;if(p==null){completed?.Invoke("Mağaza şu anda hazır değil.");return;}p.Restore(completed);}
}
// Editor-only store: instant, free "purchases" that run the real fulfillment path with a mock transaction id.
// Never created in player builds.
public sealed class MockStoreProvider:CozyStoreProvider {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Boot(){
  if(!Application.isEditor||!MonetizationConfig.Current.useMockIapInEditor||FindAnyObjectByType<CozyStoreProvider>())return;
  var go=new GameObject("Mock Store (Editor)");DontDestroyOnLoad(go);go.AddComponent<MockStoreProvider>();
 }
 public override bool Ready=>Application.isEditor;
 public override string LocalizedPrice(string product){var quote=CozyStorePrices.Preview(product,CozyStorePrices.PreviewRegion);return quote.source==CozyPriceSource.Unavailable?null:quote.label+" (TEST)";}
 public override void Purchase(string product,Action<string> completed){
  bool ok=CozyOffers.Fulfill(product,"mock-"+Guid.NewGuid().ToString("N"));
  completed?.Invoke(ok?"Test satın alması tamamlandı.":"Test satın alması işlenemedi.");
 }
 public override void Restore(Action<string> completed){
  // Re-applies entitlements of permanent offers already recorded as owned.
  int restored=0;foreach(var id in CampaignProgress.State.ownedOffers??Array.Empty<string>()){var offer=CozyOffers.Find(id);if(offer!=null&&offer.permanent&&CozyOffers.Fulfill(id,"mock-restore-"+id+"-"+Guid.NewGuid().ToString("N"),true))restored++;}
  completed?.Invoke(restored>0?"Satın alımlar geri yüklendi.":"Geri yüklenecek satın alma bulunamadı.");
 }
}
}
