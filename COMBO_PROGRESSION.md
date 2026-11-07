# Kombo yerleşimleri ve yan efektler

İlk on bölümün öğretici düzeni korunur. 11–60 arasında bir ana küme, 61–180 arasında iki ana küme, 181–300 arasında üç ana ve üç üst küme ardışık birleşmeye hazırlanır. Eşleşmeler üçlü olarak hazır bırakılmaz: atılan kedi alt çifti birleştirir; ortaya çıkan kedi, yanında bekleyen üst seviye çiftle bir sonraki birleşmeyi kurar.

301–400 arasında alt kümeler biraz aşağı, üst kümeler biraz yukarı taşınır. Araya gevşek bir üçgen yerleştirilir; fiziksel itmeyle birleşip üst kümeye bağlandığında daha uzun zincirler oluşturabilir. Başlangıçta kendi kendine birleşme olmaması ayrıca kontrol edilir. İleri bölüm düzeni 27 kediyle 40 kedi sınırının altında kalır. Mevcut hedefler, atış bütçeleri, kayıtlar, kedi yarıçapı/kütlesi ve temas kuralları korunur.

Fırlatma dizileri ana kümelere uygun olacak şekilde düzenlenir. Seyrek beyaz kedi kuralı sürer; doğrulanan çözümün başlangıç atışları korunur. Her değişen bölüm için gerçek Physics2D çözüm rotası üretilip tekrar oynatılır. Tüm adaylar doğrulanmadan kampanya dosyalarına yazılmaz.

Kombo 2'den itibaren iki kenardan mevcut pastel pati ve yıldız sprite'ları çıkar. Kombo yükseldikçe sayı (16 → 28 → 44 → 60 → 72), boyut, süre ve dikey yayılım büyür. Efektler orta nişan alanını kapatmaz. 96 Image nesnesi tekrar kullanılır; parçalar UI raycast almaz. Görsel rastgelelik ayrı bir System.Random kullanır ve oynanış rastgeleliğine dokunmaz. Duraklatmada efektler durur, skor ve fizik değerleri değiştirilmez. Yerel küçük birleşme efektleri korunur.

Kaynaklar: Assets/Scripts/Physics/CozyComboLayout.cs, Assets/Scripts/UI/CozyComboSides.cs; ComboFeedback ve PuzzlePacing entegrasyonları.

Doğrulama raporları ComboReports altında; izole test kayıtları kullanılır. Gerçek progression.json hash'i yedekle aynı kalmalıdır. Yayınlanan rotalar, görsel/pool kontrolleri ve yeni seviyelerin gerçek Game sahnesi testleri ayrı raporlanır.

Son doğrulama: ComboCampaignFinalSetup 390 değişen bölümü tekrar kazandıran gerçek fizik rotalarıyla doğrulayıp kaydetti; 7 yerleşim ailesinde 8 saniyelik atışsız simülasyonda otomatik birleşme olmadı. İlk 10 bölümün dosya hashleri yedekle aynı. ComboPolishVisuals: 24 kontrol geçti; L20/L90/L210/L360 gerçek Game sahnesinde kazanıldı. CozyHubTests: 30 regresyon kontrolü geçti. Gerçek progression.json SHA256: 26672E4FE92403B24941B4B7702C8BDCC86EACDFFD914DA71BCFD61DD3E87069 (yedekle aynı).

Ekranlar: ComboReports/ComboLateLayout.png, ComboSides-2.png, ComboSides-3.png ve ComboSides-5.png. Efekt görüntüleri görsel yoğunluğu karşılaştırmak için kontrollü kombo tetiklemeleri kullanır; kazanma kontrolleri gerçek atışlarla yapılmıştır. Campaign.tsv yayımlanan fizik rotalarını, Visuals.PASS.txt görsel/oynanış kontrollerini içerir. Probe/LateProbe dosyaları ayar denemeleridir; yayımlanmış kampanyanın nihai doğrulaması Campaign.tsv dosyasıdır.
