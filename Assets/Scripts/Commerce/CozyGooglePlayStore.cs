using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Purchasing;
using Unity.Services.Core;
namespace CatMerge {
public class CozyGooglePlayStore:CozyStoreProvider {
 StoreController controller;CozyCommerceSettings settings;bool fetched,busy;Action<string> pending;readonly HashSet<string> verifying=new HashSet<string>();
 public string Status{get;private set;}="Google Play kurulumu bekleniyor.";
 public override bool Ready=>settings!=null&&settings.enableLiveStore&&!Application.isEditor&&fetched&&Uri.TryCreate(settings.receiptValidationUrl,UriKind.Absolute,out var uri)&&uri.Scheme=="https";
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Boot(){if(FindAnyObjectByType<CozyStoreProvider>())return;var go=new GameObject("Google Play Store");DontDestroyOnLoad(go);go.AddComponent<CozyGooglePlayStore>();}
 async void Start(){settings=CozyCommerceSettings.Load();if(Application.isEditor||!settings.enableLiveStore||(!Uri.TryCreate(settings.receiptValidationUrl,UriKind.Absolute,out var endpoint)||endpoint.Scheme!="https"))return;try{await UnityServices.InitializeAsync();controller=UnityIAPServices.StoreController();controller.OnProductsFetched+=products=>{fetched=true;Status="Mağaza hazır";controller.FetchPurchases();};controller.OnProductsFetchFailed+=failure=>{fetched=false;Status="Ürünler yüklenemedi.";};controller.OnStoreDisconnected+=failure=>{fetched=false;Finish("Mağaza bağlantısı kesildi.");};controller.OnPurchasePending+=order=>StartCoroutine(Verify(order,false));controller.OnPurchaseFailed+=order=>Finish("Satın alma tamamlanmadı.");controller.OnPurchaseDeferred+=order=>Finish("Satın alma onay bekliyor.");controller.OnPurchasesFetched+=orders=>{foreach(var order in orders.ConfirmedOrders){var id=ProductId(order);if(CozyOffers.Find(id)?.permanent==true||CozyCosmetics.FindProduct(id)!=null)StartCoroutine(Verify(order,true));}};await controller.Connect();controller.FetchProducts(CozyOffers.ProductIds.Select(id=>new ProductDefinition(id,CozyOffers.Find(id)?.permanent==true||CozyCosmetics.FindProduct(id)!=null?ProductType.NonConsumable:ProductType.Consumable)).ToList());}catch(Exception ex){Status="Mağaza şu anda kullanılamıyor.";Debug.LogWarning("Store initialization: "+ex.GetType().Name);}}
 static string ProductId(Order order)=>order.CartOrdered.Items().FirstOrDefault()?.Product.definition.id??"";
 public override string LocalizedPrice(string product)=>controller?.GetProductById(product)?.metadata.localizedPriceString;
 public override bool CanPurchaseProduct(string product){var offer=CozyOffers.Find(product);var cosmetic=CozyCosmetics.FindProduct(product);return Ready&&!busy&&controller.GetProductById(product)?.availableToPurchase==true&&!string.IsNullOrWhiteSpace(LocalizedPrice(product))&&!(offer!=null&&CozyOffers.Owned(offer))&&!(cosmetic!=null&&CozyCosmetics.Owned(cosmetic.id));}
 public override void Purchase(string product,Action<string> completed){if(!CanPurchaseProduct(product)){completed?.Invoke("Bu ürün şu anda satın alınamıyor.");return;}busy=true;pending=completed;controller.PurchaseProduct(product);}
 public void Restore(){if(!Ready){Status="Google Play bağlantısı henüz hazır değil.";return;}controller.FetchPurchases();Status="Satın alımlar kontrol ediliyor…";}
 public override void Restore(Action<string> completed){Restore();completed?.Invoke(Status);}
 void Finish(string message){Status=message;busy=false;var callback=pending;pending=null;callback?.Invoke(message);}
 [Serializable]class VerifyRequest {public string packageName,productId,transactionId,receipt;public bool restore;}
 [Serializable]class VerifyResponse {public bool verified;public string productId,transactionId;}
 IEnumerator Verify(Order order,bool restore){string transaction=order.Info.TransactionID,id=ProductId(order);if(string.IsNullOrEmpty(transaction)||!verifying.Add(transaction))yield break;var body=JsonUtility.ToJson(new VerifyRequest{packageName=Application.identifier,productId=id,transactionId=transaction,receipt=order.Info.Receipt,restore=restore});using(var request=new UnityWebRequest(settings.receiptValidationUrl,"POST")){request.uploadHandler=new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));request.downloadHandler=new DownloadHandlerBuffer();request.SetRequestHeader("Content-Type","application/json");request.timeout=20;yield return request.SendWebRequest();if(request.result!=UnityWebRequest.Result.Success){verifying.Remove(transaction);Finish("Doğrulama bekliyor. Ücretli ürünü tekrar satın alma; bağlantıda yeniden kontrol edilecek.");yield break;}VerifyResponse result=null;try{result=JsonUtility.FromJson<VerifyResponse>(request.downloadHandler.text);}catch(Exception){}if(result==null||!result.verified||result.productId!=id||result.transactionId!=transaction){verifying.Remove(transaction);Finish("Satın alma doğrulanamadı.");yield break;}}
  bool granted=CozyOffers.Fulfill(id,transaction,restore);verifying.Remove(transaction);if(!granted){Finish("Ödül kaydedilemedi. Satın alma beklemede tutuluyor.");yield break;}if(order is PendingOrder purchase)controller.ConfirmPurchase(purchase);Finish(restore?"Satın alımlar geri yüklendi.":"Satın alma tamamlandı. İyi oyunlar!");
 }
}
}


