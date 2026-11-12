# Otomatik playtest raporu

`PlaytestBot` 14 kampanya bölümünü (1, 2, 3, 4, 6, 9, 12, 16, 20, 26, 35, 50, 80, 120) iki profille oynar:
- **skilled:** Yüklü kediyle aynı seviyedeki ve önü açık bir kediye düz nişan alır.
- **casual:** Nişanında sapma vardır ve atışların %30'u rastgeledir.

Ham veri `playtest.csv` dosyasında, kampanya dökümü `campaign_dump.tsv` dosyasındadır.

```
Unity.exe -projectPath . -executeMethod PlaytestBot.Run        # Unity kapalıyken
Unity.exe -projectPath . -executeMethod EffectsCapture.Run     # efekt kare dizileri -> CommerceReports/Effects
```

## Bulunan sorunlar
| Sorun | Kanıt | Düzeltme |
|---|---|---|
| 9. bölümden sonra her ıska yeni bir sıra getiriyordu (`missesPerPressureEvent=1`) ve tahta 36–38 kediyle başladığı için 48 kedi sınırına 3 ıskada ulaşılıyordu. | Casual profil 20–120 arası bölümlerin 6'sını "BoardFull" ile, bazılarını yalnızca 7–10 atışta kaybetti. | Iska toleransı en az 2, ilk 8 bölümde en az 3. 120. bölümden sonra 2/1 dönüşümlü. |
| "Saha doldu" kaybı görünmeyen bir sayaca bağlıydı; tehlike çizgisi neredeyse hiç devreye girmiyordu. | Kayıpların hepsi BoardFull'du, hiçbiri tehlike çizgisinden değildi. | Kedi sınırı `maximumCats+12` oldu (`BoardCapacity`). Kaybı artık görünen çizgi ve atışlar belirliyor. Varlıktaki değer değişmediği için çözüm sertifikaları geçerli kalıyor. |
| 1. bölüm (ilk oturum) kaybedilebiliyordu; kodda bu bölüm için baskı zorla açılıyordu. | Casual L1: LOSE, 2 baskı sırası. | 1. bölümde baskı yok. |
| 3 kupa pratikte alınamıyordu: kalan atış oranı 3–4 aşamalı bütçenin tamamına bölünüyordu. | Kusursuz oynayan bot bile her bölümde 2 kupa aldı. | Bütçenin %40'ı kalırsa atış puanı tam sayılıyor. |
| +3 atış videosu ilk atıştan itibaren ekranı kalabalıklaştırıyordu. | Ekran görüntüleri | Buton yalnızca ≤6 atış kalınca çıkıyor (`CozyRewardHUD.BoostShotThreshold`). Reklam bu durumda daha anlamlı. |
| Her bölüm sonunda 2,6 sn'lik kutlama atlanamıyordu. | — | 0,8 sn'den sonra dokununca geçiliyor. |

## Önce / sonra (casual profil, 14 bölüm)
| | Önce | Sonra |
|---|---|---|
| Kazanılan | 5 | 9 |
| BoardFull kaybı | 6 | 0 |
| 1. bölüm | Kayıp | Kazanç |
| Kayıp şekli | Erken, ani | Son atışa kadar, kıl payı (devam teklifi anlamlı) |
| Kupa dağılımı (skilled / casual) | 2 / 0–2 | 3 / 1–3 |

## Efektler
| Göze takılan | Düzeltme |
|---|---|
| Kombo patlamaları uzun izli, eşit aralıklı çubuklar ("diken topu") gibiydi; x3'te kalın daireler çamurlu bir yığın oluşturuyordu. | İzler kısa ve incelen yapıldı, parçacıklara sürtünme (drag) eklendi. Açı, hız, boyut ve ömür rastgele. Sayılar ve boyutlar küçüldü. |
| Atış efekti kusursuz bir halka olarak sıradaki kedinin yüzüne basılıyordu. | Fırlatıcının üstünde yukarı doğru küçük bir kıvılcım. |
| Tahtayı yatay kesen ışın çizgileri, spiral ve yıldız halkalar debug çizimi gibi duruyordu. | Kaldırıldı; daire, taç yaprağı ve kalp halkaları kaldı. |
| Birleşmeden doğan kedi bir anda tam boyutta beliriyordu. | Elastik "pop": küçük başlıyor, hafif taşıyor, oturuyor (yalnızca görsel; fizik etkilenmiyor). |
| Kombo sarsıntısı ~0,01 birimdi ve fark edilmiyordu. | x2'den itibaren kombo seviyesine göre büyüyen, Perlin gürültülü kısa kamera sarsıntısı. |
| Kombo yazıları Türkçede İngilizceydi ("GREAT COMBO"). Puanın yanındaki "x2" ise "x3 kombo" ile çelişiyordu. | SÜPER KOMBO / MUHTEŞEM / DEV KOMBO, seviyeye göre renk ve boyut. Puanda yalnızca "+360" görünüyor. |

## Açık kalan gözlemler (bu turda değiştirilmedi)
- 20. ile 120. bölüm arası skilled bot için istatistik olarak neredeyse aynı (16 atış, ~17 birleşme, kombo 2). Hedef türleri dönüyor ama dizilim ve kedi seviyeleri benzer. İleride engeller, deflektörler ve farklı başlangıç şekilleri ile bölüm "olayları" eklemek gerekir.
- Bölümlerin %90'ında engel veya deflektör yok.
