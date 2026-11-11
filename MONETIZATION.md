# Hibrit monetizasyon (reklam + IAP)

Bu oyun bölüm tabanlıdır: "oyun" = bir bölüm denemesi, "oyun sonu" = bölüm kaybı. Bir bölüm üç sebeple kaybedilir: kediler tehlike çizgisini geçer, atış hakkı biter ya da saha dolar.

## Mimari

| Katman | Dosya | Görev |
|---|---|---|
| Ayarlar | `Assets/Resources/Commerce/MonetizationConfig.json` + `Scripts/Monetization/MonetizationConfig.cs` | Tüm sayılar, reklam birimi ID'leri, ürün ID'leri ve bayraklar. `MonetizationConfig.ApplyOverrides(json)` ile remote config uygulanabilir. |
| Reklam arayüzü | `Scripts/Monetization/Ads/IAdsService.cs` | `ShowRewarded(placement, onReward, onFailed)`, `ShowInterstitial(placement, onClosed)`, `IsRewardedReady()`. Ayrıca `InterstitialPolicy` (sıklık kuralları). |
| Reklam uygulamaları | `MockAdsService.cs`, `AdMobAdsService.cs`, `MaxAdsService.cs` | Editörde 2 saniyelik test reklamı; cihazda AdMob; MAX iskeleti. |
| Reklam girişi | `Scripts/Commerce/CozyAds.cs` | Oyun kodu yalnızca bunu çağırır. Reklam açıkken oyunu durdurur, analytics gönderir, geçiş reklamı kurallarını uygular. Reklam başarısız olursa her zaman devam eder. |
| Gizlilik | `Scripts/Monetization/Ads/CozyPrivacy.cs` | Önce UMP (GDPR) onayı, ardından iOS ATT. İkisi bitmeden hiçbir reklam SDK'sı başlatılmaz. |
| IAP | `Scripts/Monetization/IAPService.cs`, `IIAPService` (`UI/CozyServices.cs`) | Unity IAP uygulaması `CozyGooglePlayStore`, editörde `MockStoreProvider`. |
| Analytics | `Scripts/Monetization/AnalyticsService.cs` | Şimdilik konsola yazar. Gerçek servis `IAnalyticsSink` olarak eklenir. |

## Yerleşimler

| Yerleşim (placement) | Nerede | Ödül |
|---|---|---|
| `continue` | Son şans ekranı (her kayıp sebebinde) | Çizgi geçildiyse veya saha dolduysa en alttaki 6 kedi temizlenir; atış bittiyse +3 atış. Oyun başına 1 kez. "Hayır, bitir" seçeneği var. Altınla devam ayrıca mümkün. |
| `powerup_bomb`, `powerup_shake`, `powerup_swap`, `powerup_extra_shot` | Güçlendirici çubuğu | Envanter boşsa reklamla 1 kullanım. Her tür için oyun başına 1 kez. |
| `double_coins` | Kazanma ekranı | Kazanılan altın 2 katına çıkar. |
| `daily_bonus` | Mağaza: günlük ödül butonu | Önce bedava günlük ödül alınır, ardından reklamla aynı miktar ekstra. |
| `in_game_shots` | Oyun içi (mevcut) | +3 atış, oyun başına 1 kez. |

Geçiş reklamı yalnızca sonuç ekranından (kazanma veya kayıp) menüye, sonraki bölüme ya da tekrar oynamaya geçerken gösterilir; oynanış sırasında asla gösterilmez. Kurallar:
- Kurulumdan sonraki ilk 3 oyunda gösterilmez.
- İki geçiş reklamı arasında en az 90 saniye ve en az 2 oyun olur.
- Oyuncu o turda ödüllü reklam izlediyse atlanır.
- "Reklamları kaldır" alındıysa hiç gösterilmez.

Banner yok (`bannerEnabled: false`).

## Güçlendiriciler
- **+1 Atış:** atış hakkına 1 ekler.
- **Bomba:** etkinleştirdikten sonra dokunulan kediyi siler. Envanterdeki hak, kedi silindiği an harcanır.
- **Sallama:** kedilere küçük bir itki verir; atış harcamadan fizik yeniden çözülür. Eski "Nişan" hakları Sallama'ya dönüştü.
- **Değiştir:** sıradaki kediyle şu anki kediyi değiştirir.

Kullanım önceliği: önce envanter, envanter boşsa reklam, reklam yoksa altın.

## Ürünler (ID'ler config'te)

| ID | Tür | İçerik |
|---|---|---|
| `remove_ads` | Kalıcı (non-consumable) | Geçiş reklamlarını kapatır; ödüllü reklamlar kalır. |
| `starter_pack` | Kalıcı | Reklamsız oyun + her güçlendiriciden 5 adet + görünüm. Görünüm şimdilik `bubble_strawberry`; gerçek bir kedi skin'i görseli yok. |
| `powerup_pack_small` | Tüketilebilir (consumable) | Her güçlendiriciden 3 adet. |
| `powerup_pack_large` | Tüketilebilir | Her güçlendiriciden 10 adet. |

Eski ürünler (`catmerge.no_ads`, `catmerge.starter`) geri yüklenebilir ama mağazada gösterilmez. Mağazada "GERİ YÜKLE" butonu var. Satın alımlar ve envanter `progression.json` dosyasına kaydedilir.

## Analytics olayları
`ad_rewarded_offer`, `ad_rewarded_start`, `ad_rewarded_complete` (placement ile), `ad_interstitial_show`, `continue_used` (kaynak: ad/coins ve kayıp sebebi), `powerup_used` (tür ve kaynak: ad/inventory), `iap_purchase` (product_id), `game_start` (bölüm), `game_over` (bölüm, kazandı mı, skor, süre, ulaşılan en yüksek kedi seviyesi, sebep).

## Test
1. Editörde Play'e bas. Reklamlar 2 saniyelik "ÖDÜLLÜ TEST REKLAMI" kartıyla gelir. "GEÇ (ödül yok)" ile başarısız reklam akışı da denenebilir.
2. Mağazada fiyatların yanında "(TEST)" yazar. Satın almalar ücretsizdir ve gerçek ödül verme kodundan geçer.
3. Otomatik kontroller (Unity kapalıyken çalıştırılmalı):
   ```
   Unity.exe -projectPath . -executeMethod MonetizationChecks.Run
   ```
   30 kontrol yapar ve ekran görüntülerini `Documentation/Monetization/` klasörüne kaydeder.
4. Cihazda gerçek AdMob test reklamı görmek için `testAds: true` ile bir Android derlemesi al.

## Yayından önce doldurulması gerekenler

| Ayar | Nerede | Not |
|---|---|---|
| AdMob App ID (Android ve iOS) | Unity > Assets > Google Mobile Ads > Settings | Şu an Google'ın örnek uygulama ID'leri var (`ca-app-pub-3940256099942544~…`); yayından önce kendi ID'lerinle değiştir. |
| `admobRewardedAndroid`, `admobInterstitialAndroid`, `admobRewardedIos`, `admobInterstitialIos` | MonetizationConfig.json | Şu an Google'ın herkese açık test birimleri. |
| `testAds` | MonetizationConfig.json | Yayında `false`. |
| `maxSdkKey`, `max*` reklam birimleri | MonetizationConfig.json + AppLovin Integration Manager | Yalnızca MAX kullanılacaksa. |
| UMP gizlilik mesajları | AdMob konsolu > Privacy & messaging | GDPR ve ABD eyaletleri için mesaj oluştur. |
| Ürün ID'leri ve fiyatlar | Google Play Console / App Store Connect + MonetizationConfig.json | Uygulamadaki fiyat önizlemesi yalnızca tahmindir; gerçek fiyatı mağaza belirler. |
| `receiptValidationUrl` | MonetizationConfig.json | Makbuz doğrulayan HTTPS sunucun. Bu olmadan canlı satış açılmaz. |
| `enableLiveStore` | `Resources/Commerce/MonetizationSettings.json` | Sunucu hazır olunca `true`. |
| iOS ATT | Package Manager: `com.unity.ads.ios-support`; Player Settings: `CATMERGE_ATT` define; "User Tracking Usage Description" metni | ATT iskeleti bunlar olmadan çalışmaz. |
| `childDirected`, `underAgeOfConsent` | MonetizationConfig.json | Aşağıya bak. |

## AppLovin MAX kurulumu (isteğe bağlı)
1. AppLovin MAX Unity Plugin'i içe aktar (AppLovin dashboard > Integrations > Unity).
2. AppLovin > Integration Manager'da SDK key gir; kullanacağın mediation ağlarını ekle.
3. Player Settings > Scripting Define Symbols'a `CATMERGE_MAX` ekle.
4. MonetizationConfig.json'da `"adProvider": "max"` yap ve `max*` birimlerini doldur.
5. `MaxAdsService.cs` içindeki callback imzalarını kurulu plugin sürümüyle karşılaştır; iskelet derlenmeden yazıldı.

AdMob kurulu ve çalışır durumda kalıyor. MAX seçilmezse veya define yoksa AdMob kullanılır.

## Çocuklar için ayar (hangisini seçmelisin?)
- **Hedef kitle 13 yaş ve üstü:** `childDirected: false`, `underAgeOfConsent: false`. Google Play'de hedef yaş grubunu 13+ seç. Onay akışı UMP ile yürür.
- **Oyun çocukları da hedefliyor** (Play "Families" / "Teacher Approved" veya hedef yaş grubunda 13 yaş altı): `childDirected: true`. AdMob'a çocuklara yönelik etiket gider, reklam içeriği G seviyesiyle sınırlanır, ATT gösterilmez. Gelir belirgin şekilde düşer. Bildiğim kadarıyla AppLovin çocuklara yönelik trafiği desteklemiyor; bu yüzden kod `childDirected: true` iken MAX yerine AdMob kullanır. Bunu AppLovin'in güncel politikasından teyit et.
- **Karışık kitle** (hem çocuk hem yetişkin): Google Play'in karışık kitle kurallarına göre bir yaş kapısı (neutral age screen) eklemen ve 13 yaş altına `childDirected: true` ile reklam göstermen gerekir. Yaş kapısı henüz eklenmedi.

Görsel üslup (pastel kediler) çocuklara da hitap ettiği için mağaza incelemesinde "çocuklara hitap ediyor" işaretlenebilir. Yayından önce hedef kitleyi netleştirmeni öneririm.
