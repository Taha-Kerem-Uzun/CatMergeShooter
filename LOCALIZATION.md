# Dil seçimi

Ayarlar panelindeki altı düğme: Türkçe, English, 中文 (Basitleştirilmiş Çince), Español, Deutsch ve 日本語. Seçim anında açık/kapalı UI etiketlerine uygulanır; puan/atış gibi dinamik etiketler, mağaza, sıralama, hedefler, duraklatma, kutlama ve sonuç ekranları çevrilir.

Tercih `CatMerge.Language` PlayerPrefs anahtarında saklanır. Eski kurulumlarda Türkçe varsayılandır; bilinmeyen kod Türkçeye döner. Oyun ilerlemesi ve mağaza para birimi değiştirilmez. Fiyat metni mağaza sağlayıcısından gelir; örnek fiyatlar para birimi çevrimi yapmaz.

Çeviriler `Assets/Resources/Localization/CozyStrings.json` içinde. Statik UI kaynak metni saklanır, dil değişikliği olayıyla yeniden çizilir. Dinamik metinler `SetLocalized` kullanır; sayı parametreleri tam eşleşen şablonlarla korunur. Native dil adları kendi fontlarıyla gösterilir. Metinler kutulara uyarlanır.

CJK fontları Android/iOS paketi içine gömülür: NotoSansCJKsc-Regular.otf ve NotoSansCJKjp-Regular.otf; SIL OFL lisansı Resources/Fonts/NotoCJK-LICENSE.txt içinde.
Kaynaklar: https://github.com/notofonts/noto-cjk/tree/main/Sans/OTF/SimplifiedChinese ve https://github.com/notofonts/noto-cjk/tree/main/Sans/OTF/Japanese

Doğrulama: CozyHubTests.Run ve LanguageVisuals.Run. Dil testleri gerçek UI düğmelerini kullanır, tercih kaydını yeniden okur, sahneler arası kalıcılığı ve CJK glif kapsamını sınar. Testler izole ilerleme kaydı kullanır ve orijinal dil tercihini geri yükler. Ekranlar CozyHubReports/Language*.png, sonuç Languages.PASS.txt.
