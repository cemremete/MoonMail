# Moonmail Technical Architecture

## Proje Temeli

- Unity sürümü ProjectSettings/ProjectVersion.txt içinde sabit tutulur.
- Unity sürümü otomatik yükseltilmez.
- Render pipeline olarak URP kullanılır.
- Input için Unity Input System kullanılır.
- UI metinleri için TextMeshPro kullanılır.

## Klasör Düzeni

- Runtime kodları: Assets/Moonmail/Runtime
- Editor araçları: Assets/Moonmail/Editor
- Testler: Assets/Moonmail/Tests
- ScriptableObject içerikleri: Assets/Moonmail/Content

## Kod Kuralları

- Tüm oyun kodları Moonmail namespace'i altında yazılır.
- Sistemler arası iletişimde interface ve event yaklaşımı tercih edilir.
- Temel mimaride GameObject.Find ve string tabanlı scene aramaları kullanılmaz.
- Null reference hataları sessizce yutulmaz; açık hata, guard veya doğrulama kullanılır.
- ScriptableObject asset'leri runtime state depolamak için doğrudan değiştirilmez.

## Sahne ve İçerik Kurulumu

- Scene ve prefab kurulumu için tekrar çalıştırılabilir Editor araçları yazılır.
- Editor setup araçları ikinci kez çalıştırıldığında duplicate üretmemelidir.
- .unity, .prefab ve .asset YAML dosyaları gelişigüzel elle değiştirilmez.
- Placeholder görseller açıkça Placeholder olarak adlandırılır.
- Kaynağı olmayan üçüncü taraf asset eklenmez.

## Doğrulama

- Her aşamadan sonra EditMode testleri çalıştırılır.
- Uygun olduğunda PlayMode testleri çalıştırılır.
- Her aşama docs/BUILD_PROGRESS.md içine kaydedilir.
- Bir aşama çalışmadan sonraki aşamaya geçilmez.
