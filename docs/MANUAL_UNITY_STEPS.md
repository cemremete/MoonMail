# Moonmail Manual Unity Steps

Bu belge her aşamadan sonra Unity Editor içinde yapılacak manuel kontrolleri listeler.

## Her Aşamadan Sonra

1. Unity Hub üzerinden Moonmail projesini C:\Users\cemre\MoonMail yolundan aç.
2. Unity sürümünün 6000.5.6f1 olduğunu kontrol et; sürüm yükseltme istemi çıkarsa otomatik yükseltme yapma.
3. Window > General > Console menüsünü aç ve error olmadığını kontrol et.
4. Window > General > Test Runner menüsünü aç.
5. Test Runner > EditMode sekmesinde Run All düğmesine bas.
6. Aşama PlayMode davranışı eklediyse Test Runner > PlayMode sekmesinde Run All düğmesine bas.
7. File > Save Project ile proje ayarlarının kaydedildiğini doğrula.
8. Aşama sonucu docs/BUILD_PROGRESS.md içinde kayıtlı mı kontrol et.

## Aşama 0 - Güvenli Proje İncelemesi

1. Edit > Project Settings > Graphics menüsünü aç.
2. Scriptable Render Pipeline Settings alanında URP asset atamasını kontrol et.
3. Edit > Project Settings > Quality menüsünü aç.
4. Aktif kalite seviyelerinde URP render pipeline asset atamasını kontrol et.
5. Edit > Project Settings > Player menüsünü aç.
6. Other Settings altında Active Input Handling ayarının Input System kullanımına uygun olduğunu kontrol et.
7. Window > Package Manager menüsünü aç.
8. Unity Registry veya In Project görünümünde Universal RP, Input System, TextMeshPro/UGUI ve Test Framework paketlerinin bulunduğunu kontrol et.

## Gelecek Sahne Kurulum Aşamaları

1. Moonmail menüsü altında eklenecek setup aracını çalıştır.
2. Setup aracını ikinci kez çalıştır ve duplicate GameObject, component veya asset üretmediğini kontrol et.
3. Assets/Moonmail klasör yapısının Runtime, Editor, Tests ve Content ayrımına uyduğunu kontrol et.
4. Sahne değişikliklerinden sonra File > Save ile kaydet.
5. Test Runner üzerinden EditMode testlerini çalıştır.
6. PlayMode davranışı varsa PlayMode testlerini de çalıştır.

## Aşama 1 - Tekrar Çalıştırılabilir Prototype Setup

1. Unity Editor açıldıktan sonra Tools > Moonmail > Project Setup menüsünü aç.
2. Project Setup penceresinde Setup Complete Prototype butonuna bas.
3. Paket kurulumu veya doğrulaması tamamlanana kadar Console çıktısını izle.
4. İşlem bittikten sonra aynı pencerede Run Validation butonuna bas.
5. Console'da kırmızı hata olmadığını doğrula.
6. Project penceresinde Assets/Moonmail/Scenes/MoonmailPrototype.unity sahnesini aç.
7. Hierarchy içinde PLACEHOLDER_GameSystems_Root, PLACEHOLDER_Environment_Root, PLACEHOLDER_PlayerSpawn, PLACEHOLDER_Main Camera ve PLACEHOLDER_EventSystem nesnelerinin bulunduğunu kontrol et.
8. Setup Complete Prototype butonuna ikinci kez bas ve duplicate sahne nesnesi, prefab veya asset oluşmadığını kontrol et.
9. Window > General > Test Runner menüsünde EditMode sekmesine geç ve Run All düğmesine bas.

## Aşama 2 - Player, Kamera ve Interaction Kurulumu

1. Unity Editor açıldıktan sonra Tools > Moonmail > Project Setup menüsünü aç.
2. Project Setup penceresinde Create or Update Player and Camera butonuna bas.
3. İşlem bittikten sonra Run Validation butonuna bas.
4. Console'da kırmızı hata olmadığını doğrula.
5. Assets/Moonmail/Scenes/MoonmailPrototype.unity sahnesini aç.
6. Hierarchy içinde PLACEHOLDER_Player, PLACEHOLDER_Cinemachine_IsometricCamera ve PLACEHOLDER_InteractionPrompt_UI nesnelerinin bulunduğunu kontrol et.
7. Play düğmesine bas.
8. WASD ile hareketi dene.
9. Bir gamepad bağlıysa sol stick ile hareketi dene.
10. PLACEHOLDER_DeliveryMailbox_01 posta kutusuna yaklaş ve interaction prompt'unun tek bir küçük UI olarak göründüğünü kontrol et.
11. E veya gamepad güney tuşu ile interaction çağrısının Console'da duplicate üretmeden çalıştığını kontrol et.
12. Window > General > Test Runner menüsünde EditMode ve PlayMode sekmelerinde Run All düğmesine bas.
