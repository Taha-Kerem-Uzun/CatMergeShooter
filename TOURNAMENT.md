# Haftalık turnuva (asenkron rekabet)

Herkes hafta boyunca aynı bölümü oynar. Kedi sırası bölümün seed'inden geldiği için her oyuncuya aynı kediler gelir. Haftanın sonunda yalnızca oyuncunun en iyi skoru sayılır. Canlı eşleştirme ya da cihazlar arası fizik senkronu gerekmez; sunucu yalnızca skorları saklar ve sıralar.

## Kurallar
- Hafta pazartesi 00:00 UTC'de başlar.
- Haftanın bölümü 6–26 arasından seçilir (`CozyTournament.PoolFirst/PoolLast`). Oyuncu o bölüme henüz ulaşmamış olsa da oynayabilir.
- Turnuva, oyuncu 8. bölüme ulaşınca açılır (`tournamentUnlockLevel`).
- Her gün 3 bedava hak verilir (`tournamentFreeAttemptsPerDay`). Haklar bitince reklam izleyerek günde en fazla 2 ek hak alınabilir (`tournamentAdAttemptsPerDay`, yerleşim `tournament_ticket`).
- Turnuvada güçlendiriciler, devam etme ve +3 atış videosu kapalıdır. Böylece satın alımla sıralama yükseltilemez.
- Turnuva oyunları kampanya ilerlemesine, bölüm rekorlarına ve altın ödüllerine etki etmez. Günlük görev ilerlemesi sayılır.
- Sonuç ekranında "SIRALAMA" butonu sıralama panelini açar. "Tekrar oyna" yeni bir hak harcar; hak yoksa menüye döner.

## Ödüller (geçen haftanın son sırasına göre)
| Dilim | Ad | Altın | Her güçlendiriciden |
|---|---|---|---|
| İlk %1 | Elmas Pati | 1500 | 3 |
| İlk %10 | Altın Pati | 800 | 2 |
| İlk %25 | Gümüş Pati | 400 | 1 |
| İlk %50 | Bronz Pati | 200 | 0 |
| Diğer (skoru olan herkes) | Katılım | 80 | 0 |

Ödül, oyuncu yeni haftada turnuva panelini açtığında "ÖDÜLÜ AL" butonuyla bir kez alınır.

## Dosyalar
| Dosya | Görev |
|---|---|
| `Scripts/Social/CozyTournament.cs` | Hafta, bölüm seçimi, haklar, skor gönderme, ödüller, sonuç ekranı yönlendirmesi. |
| `Scripts/Social/LeaderboardService.cs` | `ILeaderboardService` arayüzü, `MockLeaderboardService` (çevrimdışı rakipler) ve `HttpLeaderboardService` iskeleti. |
| `Scripts/UI/CozyTournamentHub.cs` | Kedi yolundaki turnuva butonu, sıralama paneli ve oyun içi turnuva şeridi. |
| `Editor/TournamentChecks.cs` | 33 otomatik kontrol; ekran görüntüleri `Documentation/Tournament/` klasörüne kaydedilir. |

Ayarlar `Resources/Commerce/MonetizationConfig.json` içinde, `tournament*` alanlarındadır.

## Analytics olayları
`tournament_start` (hafta, bölüm, deneme), `tournament_submit` (skor, en iyi), `tournament_reward` (sıra, toplam, dilim). Hak için izlenen reklam `ad_rewarded_*` olaylarında `tournament_ticket` yerleşimiyle görünür.

## Test
```
Unity.exe -projectPath . -executeMethod TournamentChecks.Run
```
Unity kapalıyken çalıştırılmalı. Editörde Play'e basıp 8. bölüme ulaşmış bir kayıtla kedi yolundaki "TURNUVA" butonuna da basabilirsin.

## Gerçek sunucuya geçiş
Şu an sıralama sahte (`MockLeaderboardService`). Her hafta için 350–500 arası, kedi isimli rakip üretilir ve skorları bölümün par skoruna göre ölçeklenir. Bu yüzden sıralar yalnızca örnek amaçlıdır.

Gerçek sunucu için iki yol var:
1. **Kendi HTTPS sunucun:** `tournamentServerUrl` alanını doldur. `HttpLeaderboardService` şu uç noktaları bekler:
   - `POST {url}/submit` gövde: `{"week","level","playerId","name","score"}`
   - `GET {url}/leaderboard?week=..&level=..&player=..` yanıt: `LeaderboardSnapshot` JSON'u (`weekId,total,playerRank,playerScore,top[],around[]`)
2. **Firebase / PlayFab / Unity Gaming Services:** `ILeaderboardService` arayüzünü uygulayan bir sınıf yaz ve `CozyTournament.Service` alanına ata.

Sunucuda mutlaka yapılması gerekenler:
- **Skor doğrulama:** İstemciden gelen skor sahte olabilir. Bölüm başına makul bir üst sınır koy, gönderim sıklığını sınırla, şüpheli skorları işaretle.
- **Hafta kapanışı:** Son sıralamayı haftanın bitişinde dondur; ödül bu sıralamaya göre verilir.
- **Oyuncu adı:** Şu an otomatik "Kedisever1234" adı veriliyor. Oyuncunun ad seçmesine izin verilecekse küfür filtresi gerekir.

## Sonraki adımlar
- Arkadaşa meydan okuma bağlantısı (aynı seed'li bölüm, "geç beni").
- Hayalet rakip: sıralamada hemen üstündeki oyuncunun skorunu oyun sırasında göstermek.
- Mevcut "SIRALAMA" sekmesindeki Dünya/Arkadaşlar listesiyle turnuva sıralamasını birleştirmek.
