# Reklam ve satın alma kurulumu

8 Kasım 2026. Şu an Google örnek reklam kimlikleri kullanılıyor; gerçek satın alma kapalıdır. Bu değişiklikler Unity projesindedir, önceki APK güncellenmemiştir.

## Oyuncuya sunulanlar

- İsteğe bağlı video: bölüm başına bir kez +3 atış.
- Kazanılan bölümde isteğe bağlı video: o bölümün altın ödülünü ikiye katlar.
- Mağazada isteğe bağlı günlük video: UTC gününde bir kez 100 altın.
- Bölüm arası reklam: en az üç tam bölüm kazanıldıktan sonra, uygulama açılışından en az 120 saniye sonra. İki normal reklam arası en az 180 saniye; ödüllü videodan sonra en az 90 saniye. Reklam hazır değilse oyun devam eder. Atış ve bölüm içi aşama geçişlerinde normal reklam yoktur.
- Huzurlu Oyun veya Tam Pati Koleksiyonu normal reklamları kalıcı kaldırır; ödüllü videolar isteğe bağlı kalır.
- Mevcut altınla kozmetik satın alma korunur. Kalıcı ürünler geri yüklenebilir. Paket bonusları geri yüklemede yeniden verilmez.

## Önerilen yeni ürünler

Play Console'da aşağıdaki beş ürün consumable olmayan kalıcı ürünler olarak oluşturulmalıdır. Türkiye / ABD öneri fiyatları:

- `catmerge.starter`: Hoş Geldin Pati, ₺79,99 / $2.99. 1.000 altın, 8 atış, 3 nişan, 3 değişim, Çilek Balonu ve Fincan Patisi.
- `catmerge.no_ads`: Huzurlu Oyun, ₺149,99 / $4.99. Bölüm arası reklamsız oyun.
- `catmerge.blossom_set`: Sakura Bahçesi, ₺129,99 / $4.99. Çiçekli arka plan, Çilek Balonu, Fincan Patisi, 1.200 altın, 5 atış.
- `catmerge.moon_set`: Luna'nın Rüyası, ₺179,99 / $5.99. Ay arka planı, Ay Köpüğü, Bulut Uykusu, 2.000 altın, 8 atış.
- `catmerge.home_collection`: Tam Pati Koleksiyonu, ₺299,99 / $9.99. Altı kozmetik, bölüm arası reklamsız oyun, 3.000 altın, 15 atış, 5 nişan, 5 değişim.

Mevcut üç yardımcı paketi tüketilebilir ürün, altı ayrı kozmetik kalıcı üründür. Tam ürün kimliği listesi `CozyOffers.ProductIds` üzerinden gelir; toplam 14 üründür. Paketlerin kozmetikleri örtüşebilir; arayüz içerikleri açıkça gösterir, otomatik fiyat indirimi yoktur.

`Assets/Resources/Commerce/RegionalPricePlan.json` yalnızca önizleme fiyat planıdır. Canlı fiyat Play Console'da tanımlanır ve mağazadan gelen `localizedPriceString` doğrudan gösterilir. Dil değiştirmek fiyat veya mağaza ülkesini değiştirmez.

## Canlıya geçmeden önce

1. Google Play Console ve AdMob hesaplarını oluştur. Yayın için kullanılacak kalıcı paket adını seç; mevcut test paket adıyla yanlışlıkla üretime çıkma.
2. AdMob Android uygulamasını ve ödüllü/geçiş reklam birimlerini oluştur. UMP gizlilik mesajını ve gerekiyorsa yaşa uygun reklam yapılandırmasını tamamla. Gizlilik politikası ve Play veri güvenliği beyanını kullanılan SDK'lara göre doldur.
3. `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset` içindeki Android uygulama kimliğini kendi AdMob uygulama kimliğinle değiştir. `Assets/Resources/Commerce/MonetizationSettings.json` içindeki iki reklam birimi kimliğini değiştir. Üretimde `testAds=false` yap; geliştirici cihazını AdMob test cihazı olarak kaydet.
4. Play Console ürünlerini oluştur, yerel fiyatlarını gir ve lisans test kullanıcılarını tanımla. Uygulama paket adı ve imzası Console kaydıyla eşleşmelidir.
5. HTTPS satın alma doğrulama servisini kur. Servis henüz bu projede mevcut değildir. `receiptValidationUrl` alanını doldur; yalnızca bundan sonra `enableLiveStore=true` yap.
6. Play iç test kanalında gerçek Android cihazla reklam kapatma, ödül tamamlama/iptal, bağlantı kaybı, bekleyen satın alma, geri yükleme, yeniden kurulum, yerel fiyat ve gizlilik akışlarını doğrula. Bu aşamalar şu an cihazda test edilmedi.

Test reklam ayarıyla Android AAB üretimi `CozyCommerceBuildGuard` tarafından engellenir; test APK'sı üretilebilir. Canlı mağaza açıkken HTTPS doğrulama adresi zorunludur. Bu koruma Console ürünlerinin veya sunucunun doğru kurulduğunu tek başına kanıtlamaz.

## Doğrulama servisi sözleşmesi

Unity HTTPS POST gövdesi: `packageName`, `productId`, `transactionId`, `receipt`, `restore` alanlarıdır. Başarılı yanıt: `{ "verified": true, "productId": "...", "transactionId": "..." }`. Alanlar istekle eşleşmelidir.

Sunucu istemcinin verified/ürün iddiasına güvenmemeli; Google Play Developer API üzerinden satın alma tokenini, paket/ürün eşleşmesini, ödeme durumunu doğrulamalı, aynı işlemin tekrar kullanımını engellemelidir. Servis hesabı anahtarları yalnızca sunucuda tutulmalıdır. İptal/iade/geri alma ve hesaplar arası hakların yönetimi üretim sunucusunda ayrıca uygulanmalıdır. Bu JSON sözleşmesi tek başına güvenli doğrulama servisi değildir.

Ödüller resmi SDK'nın ödül geri çağrısında verilir. Satın alma ödülü doğrulama ve yerel kaydetme başarılı olduktan sonra onaylanır. Yerel işlem kaydı tekrar gelen geri çağrılarda çift ödülü önler; cihazlar arası kalıcı haklar mağazadan geri yüklenir.

## Kullanılan resmi SDK'lar ve doğrulama

Google Mobile Ads Unity 11.6.0, Unity IAP 5.5.0. Unity 6 için altı vendor DLL meta dosyasının PluginImporter sürümü platform bayrakları korunarak 2'ye uyarlanmıştır.

Unity kontrolleri: tek seferlik ürün teslimi, aynı işlemin tekrarı, geri yüklemede bonus vermeme, reklam sıklığı sınırları, günlük ödül, kaydetme/yükleme, örnek fiyatla satın alma engeli, mağaza kartları, ödüllü atış arayüzü ve resmi SDK editör test reklamının yüklenmesi. Gerçek ödeme ve telefon testi yapılmadı.

Kaynaklar: [Ödüllü reklam](https://developers.google.com/admob/unity/rewarded), [Geçiş reklamı](https://developers.google.com/admob/unity/interstitial), [UMP](https://developers.google.com/admob/unity/privacy), [Unity satın alma akışı](https://docs.unity.com/en-us/iap/purchases).
