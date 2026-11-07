# Beyaz kedi ve 46 dil

Sorun: uzun scripted openingCats dizileri normal ağırlıklı havuzu tüm bölüm boyunca devre dışı bırakıyordu. Artık tutorial olmayan bölümlerin uzun açılış dizisine, ilk doğrulanmış 6 atıştan sonra seed ile belirlenen seyrek beyaz Cat1 eklenir. İlk beyaz 7.–12. atış aralığında, devamı her 12 slotta bir gelir. 20 slotluk dizide 1–2 beyaz kedi olur. Tutorial ve normal WeightedCatBag oranları korunur. Kuyruk, mevcut/sonraki önizleme ve fırlatılan gerçek projectile aynı CatData kullanır. Sertifikalı bütün başlangıç atışları korunur.

Mevcut 6 dile eklenen 40 dil:
Français (fr), Português (pt), Русский (ru), العربية (ar), हिन्दी (hi), বাংলা (bn), 한국어 (ko), Italiano (it), Bahasa Indonesia (id), Tiếng Việt (vi), ไทย (th), فارسی (fa), اردو (ur), Українська (uk), Polski (pl), Nederlands (nl), Română (ro), Ελληνικά (el), Čeština (cs), Magyar (hu), Svenska (sv), Dansk (da), Suomi (fi), Norsk (no), עברית (he), Bahasa Melayu (ms), Filipino (fil), Kiswahili (sw), தமிழ் (ta), తెలుగు (te), मराठी (mr), ગુજરાતી (gu), ಕನ್ನಡ (kn), മലയാളം (ml), ਪੰਜਾਬੀ (pa), नेपाली (ne), සිංහල (si), မြန်မာ (my), አማርኛ (am), O‘zbekcha (uz).

40 dilde 85 kaynak metnin tam çevirileri dosyada bulunur. Yeni çeviriler otomatik çeviri tabanlıdır; atış, nişan, değişim, kapat ve bazı durum terimleri oyun bağlamında düzeltildi. Yayın öncesi anadil editörü incelemesi önerilir. Dil listesi kaydırılabilir; seçim anında uygulanır ve PlayerPrefs ile korunur. Çeviri servisi yalnızca hazırlık sırasında kullanıldı; oyun çalışırken internet veya çeviri servisine ihtiyaç duymaz.

Noto fontları SIL OFL lisanslarıyla Resources/Fonts içinde gömülüdür. UI Toolkit modülü etkinleştirildi. Karmaşık/RTL yazılar Unity Advanced Text Generator ile, mevcut uGUI yerleşim kutuları üzerinden gösterilir. Panel maskeleri, modal katmanları ve CanvasGroup saydamlığı izlenir. Fiyatlar ve sayılar RTL içinde de doğru yönde gösterilir. Kombo başlıkları da aynı şekillendirme yolunu kullanır. Latin/CJK metinleri mevcut UI yolunu kullanır.

Çeviri şablonları artık sayısal parametreleri eşler; genel Bölüm {0} kalıbının çok satırlı rekor/target satırını yutması düzeltildi.

Doğrulama: Global46Visuals.Run (46 dil/düğme/kayıt, parametre bütünlüğü, glif kapsamı, dokunarak kaydırma, 400 bölüm kuyruğu, gerçek L31 önizlemesi, kompleks alfabelerde pause ekranları), CozyHubTests.Run ve Global46ComboCheck.Run (gerçek beyaz projectile ve şekillenen kombo).
Gerçek ilerleme ve kullanıcının dil tercihi testlerden sonra korunur. Android/iOS cihaz build testi bu masaüstü doğrulamasının kapsamına dahil değildir.

Kaynaklar:
- https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/uie-advanced-text-generator/enable-and-use-atg
- https://github.com/notofonts/noto-fonts
- https://github.com/notofonts/noto-cjk
