# Ekonomi ve oynanış güncellemesi (10 Kasım 2026)

Geliştirici ve oyun ekonomisi açısından yapılan inceleme ve uygulanan değişiklikler.

## Tespit edilen eksikler

| Alan | Sorun | Etkisi |
|---|---|---|
| Ekonomi | Altının tek harcama yeri 6 kozmetik (toplam 4.350) ve 3 oda eşyası. Bölüm başına 30–85 altın kazanılıyor, yani yaklaşık 60–80 bölümden sonra altının hiçbir değeri kalmıyor. | Altın paketleri (Mini/Cozy/Büyük Pati) ve başlangıç teklifindeki altın değersizleşiyor. Oyuncu kazandığı ödülü hissetmiyor. |
| Monetizasyon | Atışlar bitince oyun hemen kaybediliyordu. Türün en önemli gelir ve tutundurma anı olan "devam et" (son bir şans) yoktu. | Hedefe çok yaklaşan oyuncu doğrudan kaybediyor. Hayal kırıklığı artıyor, gelir fırsatı kaçıyor. |
| Yardımcılar | +1 Atış, Nişan ve Kedi Değiştir yalnızca gerçek parayla veya paketlerle elde ediliyordu. Çanta boşken butonlar ölü kalıyordu. | Ücretsiz oynayan oyuncu bu sistemi hiç kullanamıyor. |
| Tutundurma | Günlük video ödülü her gün aynı 100 altındı. Geri dönmek için bir neden yoktu. | 1. gün ve 7. gün dönüşü (D1/D7) zayıf kalıyor. |
| Reklam | Geçiş reklamları 3. bölümden sonra açılabiliyordu. | Oyuncuların en çok kaybedildiği ilk oturumlarda reklam baskısı oluşuyordu. |
| Oyun hissi | Atış sayacı son atışlarda hiçbir uyarı vermiyordu. | Kayıp "birden" geliyor ve haksız hissettiriyordu. |

## Uygulanan değişiklikler

### 1. Son bir şans (devam et) — `CozyContinueHUD`, `PhysicsGameController`
- Atışlar bittiğinde oyun hemen kaybettirmiyor. Tahta tutuluyor, yeni `GameState.LastChance` durumu açılıyor.
- Teklifler:
  - **+5 atış, altınla:** 300, ikinci kullanımda 600 altın. Her denemede en fazla 2 devam hakkı var.
  - **+3 atış, isteğe bağlı videoyla:** denemede bir kez.
  - **Vazgeç:** normal kayıp ekranına geçer.
- Ekranda hedefin yüzde kaçının tamamlandığı ve bir ilerleme çubuğu gösteriliyor ("Hedefin %80'i tamam. Bırakma!"). Teklifin kabul edilmesinde en etkili tetikleyici bu.
- Çok aşamalı bölümlerde aşama hedefi tamamlandı ama atış kalmadıysa da teklif çıkıyor. Kabul edilirse sonraki aşamaya geçiliyor.
- Dokunma güvenliği: ekran açıldıktan sonraki 0,35 saniye boyunca butonlar dokunuşa tepki vermiyor. Böylece yanlışlıkla satın alma olmuyor.
- Tahta taşması ve "Saha doldu" kayıplarında teklif çıkmıyor. Bu durumda atış eklemek sorunu çözmez, oyuncunun parasını boşa harcatır.

### 2. Altın harcama alanı: altınla yardımcı alma — `CozyHelpers.BuyAndUse`
- Çanta boşken butonda fiyat görünüyor: +1 Atış 150, Nişan 90, Kedi Değiştir 60 altın. Dokununca tek adet alınıp hemen kullanılıyor.
- Fiyatlar 2–3 bölümlük kazanca denk gelecek şekilde ayarlandı. Böylece altın sürekli değerli kalıyor ve gerçek parayla alınan altın paketlerinin bir amacı oluyor.
- Kayıt başarısız olursa altın geri veriliyor.

### 3. 7 günlük giriş serisi — `CozyAdRules.GrantDaily`
- Günlük ödüller: 100 → 120 → 150 → 180 → 220 → 260 → 400 altın. 7. gün ayrıca +1 atış veriliyor, sonra seri baştan başlıyor.
- Bir gün atlanırsa seri 1. günden yeniden başlıyor (UTC'ye göre).
- Buton "GÜN 3/7 · VİDEO · 150 ALTIN" şeklinde ilerlemeyi gösteriyor.
- Kayda yeni `dailyStreak` alanı eklendi. Eski kayıtlarla uyumlu.

### 4. Yeni oyuncu reklam koruması — `CozyAds.FirstInterstitialLevel = 12`
- Bölüm 12 açılana kadar geçiş reklamı gösterilmiyor. Ödüllü videolar her zaman isteğe bağlı kalıyor.

### 5. Az atış uyarısı — `CozyGameHUD`
- Son 3 atışta sayaç gül kırmızısına dönüyor ve hafifçe nabız gibi atıyor.
- Son atışta "Son atış! İyi nişan al" ipucu çıkıyor.

### 6. Yerelleştirme
- Yeni metinler `Resources/Localization/CozyEconomyStrings.json` dosyasında: TR ve EN, ayrıca JA çevirisi. Diğer diller şimdilik EN metne düşüyor.

### 7. Testler
- `PhysicsTests` ve `CozyAuditPolishChecks` atışlar bitince önce devam teklifinin çıktığını (fiyat 300), ardından "Vazgeç" ile `OutOfShots` kaybının oluştuğunu doğrulayacak şekilde güncellendi.

## Ölçülmesi önerilen metrikler
- Devam teklifinin kabul oranı (altınla ve videoyla ayrı ayrı), kabulden sonra bölümü kazanma oranı.
- Kazanılan ve harcanan altın dengesi (her 10 bölümde bir).
- Günlük serinin 2., 3. ve 7. güne ulaşma oranı.
- Bölüm 1–12 arası oyuncu kaybı: reklam korumasından önce ve sonra.

Fiyatlar ilk tahmindir. Gerçek oyuncu verisiyle ayarlanmalıdır.

## Görsel güncelleme (11 Kasım 2026)

Unity'de 720×1280 çözünürlükte alınan ekran görüntüleri: [Documentation/VisualRefresh](Documentation/VisualRefresh). Yeniden almak için `VisualRefreshCapture.Run` kullanılabilir.

| Sorun | Düzeltme |
|---|---|
| "ATIŞA HAZIR" yazısı video butonunun altında kalıyordu. | Bu yazı kaldırıldı. Yerine, atışa hazır kedi yuvasında hafifçe yukarı aşağı sallanıyor. "Kediler yerleşiyor…" ipucu ise yerinde duruyor. |
| "BÖLÜM 1 · 1/2" yazısı pati ikonunun üstüne biniyor ve iki satıra kırılıyordu. | Yazı alanı sağa kaydırıldı ve tek satıra sığacak şekilde küçülüyor. |
| Baskı patileri "BASKI 0/2" yazısından kopuk duruyordu. | Patiler yazının hemen yanında diziliyor. Yazı uzadığında da birlikte kayıyor. |
| İpucu metni arka plansız havada duruyordu ve okunması zordu. | Metnin uzunluğuna göre boyutlanan krem renkli bir hap arka planı eklendi. |
| Tehlike çizgisi hem çok soluktu hem de alt buton sırasının arkasında kalıyordu. | Kediler çizgiye yaklaştıkça çizgi gül kırmızısına dönüyor ve kalınlaşıyor. Ayrıca çizginin üzerinde yükselen, nabız gibi atan bir kırmızı parıltı belirdiği için tehlike buton sırasının üstünden de görülüyor. |
| Zafer ekranında yalnızca kazanılan kupalar ortalanıyordu. Oyuncu en fazla 3 kupa alınabildiğini göremiyordu. | Her zaman 3 kupa yuvası gösteriliyor. Kazanılamayanlar soluk silüet olarak duruyor ve tekrar oynama isteği uyandırıyor. |
| "VİDEO · 2× ALTIN" düz pembe bir kutuydu, bitmemiş görünüyordu. | Diğer butonlarla aynı boyalı görsel kullanıldı ve altın ikonu eklendi. |
| Turbo serisi göstergesi düz renkli bir paneldi. | Boyalı tepsi görseli uygulandı. |
| Altınla alınan yardımcıların etiketleri dağınık şekilde iki satıra kırılıyordu. | Etiketler düzenli iki satıra ayrıldı: üstte ad, altta fiyat. |
| Son şans ekranı %0 ilerlemede "Hedefin %0 tamam" gibi moral bozucu bir metin gösteriyordu. | İlerleme düşükken "Birkaç atış daha her şeyi değiştirebilir!" yazıyor. |

## Uzun süreli günlük oyuncu güncellemesi (11 Kasım 2026)

Her gün oynayan bir oyuncunun gözünden bulunan eksikler:

| Eksik | Neden önemli | Çözüm |
|---|---|---|
| Bugün tamamlanacak bir hedef yoktu. | Günlük oyuncu "bugün ne yapacağım?" sorusuna cevap arar. Cevap bulamazsa oturum kısalır. | **Günlük görevler.** Her gün (UTC) 3 görev gelir. "Bölüm kazan" görevi her gün sabit; diğer ikisi 6 görev arasından tarihe göre seçilir: birleştirme, ×3 kombo, kupa, turbo atış, 4. seviye kedi, toplam puan. Her görev 70–90 altın verir. Üçü de bitince +150 altın ve +1 atış büyük ödülü alınır. |
| 400 bölüm bitince veya ilerleme takılınca oynanacak yeni bir şey yoktu. Tekrar oynamak da altın kazandırmıyordu. | Uzun süreli oyuncunun içeriği tükenir ve oyunu bırakır. | **Günün Bölümü.** Her gün daha önce bitirilmiş bölümlerden biri seçilir; öncelik hâlâ 3 kupası olmayan bölümlerde. Günde bir kez kazanınca +200 altın verir. Seçim gün boyunca sabit kalır. |
| Günlük video ödülü mağazanın içinde gizliydi. | Bulunmayan ödül tutundurmaya katkı sağlamaz. | Ödül alınmamışsa Mağaza sekmesinde nabız gibi atan bir pati işareti çıkar. Görevlerde alınacak ödül varsa görevler butonunda da aynı işaret ve "ÖDÜL VAR!" yazısı görünür. |
| Oyuncunun uzun vadeli ilerlemesi hiçbir yerde görünmüyordu. | Biriken emeği görmek bağlılığı artırır. | Görev ekranında oynanan gün sayısı, en iyi kombo ve toplam birleştirme sayısı gösterilir. |

Teknik notlar:
- Görev ilerlemesi oyun sırasında bellekte tutulur. Bölüm sonunda (kazanınca da kaybedince de) ve uygulama arka plana atıldığında kaydedilir.
- Kayıt dosyasına yeni alanlar eklendi. Eski kayıtlarla uyumlu.
- Kod: `Progression/CozyDaily.cs` (görev ve Günün Bölümü mantığı), `UI/CozyDailyHub.cs` (Kedi Yolu'ndaki görev ve Günün Bölümü butonları, görev paneli, mağaza işareti).
- Ekran görüntüleri: `Documentation/VisualRefresh/05-HomeDaily.png` ve `06-DailyQuests.png`. Yakalama betiği ödül alma işlemini de doğruluyor: görev ödülü bir kez veriliyor, ikinci deneme reddediliyor ve altın doğru artıyor.

## Görsel canlılık güncellemesi (11 Kasım 2026)

Önceki görsel düzeltmeler oynarken pek fark edilmiyordu. Bu turda oyuncunun ilk bakışta göreceği değişiklikler yapıldı:

- **Tahta kontrastı:** Kedilerin arkasına yukarıdan aşağıya soluklaşan gül rengi bir panel eklendi. Krem rengi kediler eskiden aynı renkteki oda zemininde kayboluyordu.
- **Kedi gölgeleri:** Tahtadaki her kedinin altında yumuşak bir gölge var, kediler artık ağırlığı olan nesneler gibi duruyor.
- **Sıcak vinyet:** Ekran kenarları hafifçe koyulaşıyor, göz tahtanın ortasına odaklanıyor.
- **Uçuşan yapraklar:** Oyun ekranında kedilerin arkasında, menüde arayüzün üzerinde pembe ve lila yapraklar dönerek süzülüyor. Dokunmayı engellemiyorlar.
- **Yeni nişan çizgisi:** Düz çizginin yerine ileri doğru akan pembe noktalar var. Atış bir kediye değecekse, kedinin ineceği yerde yarı saydam bir "hayalet" kedi ve parıltı görünüyor.
- **Sayaç animasyonları:** Puan sayarak artıyor ve hafifçe büyüyor. Atış sayacı her atışta zıplıyor. Hedef çubuğu birden değil, yumuşakça doluyor.
- **Menü:** OYNA butonu nefes alır gibi büyüyüp küçülüyor, maskot hafifçe aşağı yukarı sallanıyor.
- **Atışa hazır kedi:** Fırlatma yuvasında hafifçe zıplıyor.

Bu efektler için ek görsel dosyası gerekmiyor; yumuşak daire, nokta, yaprak, vinyet ve panel şekilleri kodla üretiliyor (`UI/CozyAmbience.cs`). Önce/sonra karşılaştırması: `Documentation/VisualRefresh/00-Before-Ready.png` ile `07-Aim.png`, `00-Before-Home.png` ile `05-HomeDaily.png`.
