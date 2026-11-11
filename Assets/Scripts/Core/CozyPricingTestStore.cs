#if UNITY_EDITOR
// Editor-only test double; never compiled into Android/iOS players.
using System;
using System.Collections.Generic;
using CatMerge;
public sealed class CozyPricingTestStore:CozyStoreProvider {
 public bool connected,hold,verify,fail;public int calls;public Action<string> pending;
 public readonly Dictionary<string,string> prices=new Dictionary<string,string>();
 public override bool Ready=>connected;
 public override string LocalizedPrice(string product)=>prices.TryGetValue(product,out var p)?p:null;
 public override void Restore(Action<string> completed){completed?.Invoke("Test provider restore");}
 public override void Purchase(string product,Action<string> completed){calls++;if(fail)throw new InvalidOperationException("Test provider error");if(hold){pending=completed;return;}if(verify)CozyCatalog.FulfillVerifiedOrder(product,"PRICING-VERIFIED-"+calls);completed(verify?"Koleksiyonuna eklendi ve seçildi!":"Cancelled");}
}

#endif
