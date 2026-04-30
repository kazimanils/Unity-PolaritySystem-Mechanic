# Polarity System Guide

Bu doküman, Polarity System’in (Manyetik Kutuplaşma Mekaniği) nasıl kurulduğunu, oyun dinamiklerinin nasıl ayarlandığını ve arkasında çalışan fizik mantığını açıklar. 

## Mimarinin Özeti
- **Single Responsibility:**
  - `MagneticObject` (MonoBehaviour): Sahnede bulunan objelerin birbirlerini algılamasını, mesafe ölçümünü ve itme/çekme fiziklerini (Rigidbody kullanarak) yönetir. Dışarıdan merkezi bir yöneticiye ihtiyaç duymaz.
  - `PolarityGun` (MonoBehaviour): Sadece oyuncunun girdilerini okur ve Raycast yollayarak hedef objenin kutbunu (Polarity) değiştirir. Görsel (LineRenderer) ve işitsel (AudioSource) geri bildirimleri sağlar.

## Kurulum Adımları
1. **Bileşenleri ekle**
   - Sahnede manyetik olmasını istediğin 3D objelere `MagneticObject` scriptini ekle.
   - `Rigidbody` bileşeni otomatik eklenecektir.
   - Oyuncunun ana kamerasına `PolarityGun` scriptini ekle.
2. **Materyal ve Silah Bağlantılarını Yap**
   - `MagneticObject` bileşenindeki boşluklara sırasıyla Nötr (Gri), Pozitif (Kırmızı) ve Negatif (Mavi) materyallerini sürükle.
   - `PolarityGun` bileşenindeki `Player Camera` boşluğuna kamerayı, `Fire Point` boşluğuna namlu ucu objesini bağla. Lazer çizimi (`LineRenderer`) ve ses (`AudioSource`) kısımlarına ilgili bileşenleri sürükle.

## Önerilen Başlangıç Ayarları
Aşağıdakiler sadece başlangıç değerleridir; sahneye ve objelerin boyutlarına göre ince ayar yapabilirsin.

### Standart Küpler (Hafif Objeler)
- `magneticForce`: 500
- `effectRadius`: 15
- `Rigidbody mass`: 1
- `Rigidbody drag`: 1

### Büyük/Ağır Objeler (Ölçeklenebilirlik Örneği)
- `magneticForce`: 2000
- `effectRadius`: 30
- `Rigidbody mass`: 10
- `Rigidbody drag`: 3

## Kendi Ayarlarını Yapmak
- **Manyetik şiddet:** `magneticForce` artır → daha hızlı itme/çekme. Çok yüksekse cisimler haritadan dışarı fırlayabilir.
- **Etkileşim mesafesi:** `effectRadius` artır → cisimler birbirini daha uzaktan hisseder. Kapı açma/kapama bulmacaları için artırılabilir.
- **Uzayda kayma hissi:** Rigidbody `drag` artır → cisimler daha tok hareket eder, objeler birbirine yapıştığında titreme ve sekmeler azalır.

## Kodun Kısa Özeti
- `MagneticObject` ana akış:
  - `FixedUpdate`: `Physics.OverlapSphere` ile etraftaki objeleri bul → Kutupları karşılaştır → `Rigidbody.AddForce` ile güç uygula.
  - Zıt kutuplar çeker, aynı kutuplar iter mantığıyla çalışır.
  - Çekim gücü `(Manyetik Güç / Mesafe)` formülüyle hesaplanır; sıfıra bölünmeyi önlemek için `Mathf.Max` kullanılır. Objeler yaklaştıkça çekim katlanarak artar.
- `PolarityGun` oyuncu girdilerini anlık okur; Sol tık (Pozitif), Sağ tık (Negatif), Orta tık (Nötr).

## Test İpuçları
- Aynı sahnede farklı ağırlık (mass) ve sürtünme (drag) değerlerine sahip prefablar oluşturarak manyetik kuvvetin etkilerini karşılaştır.
- Işının objelere çarpıp çarpmadığını (menzilini) görmek için `PolarityGun` üzerindeki `Range` değerini Inspector üzerinden artırarak test et.

## Sık Sorulanlar
- **Objeler çok hızlı çarpışıyor/haritadan uçuyor:** Rigidbody `drag` (Hava Sürtünmesi) değerini artır (Örn: 2 veya 3) veya `magneticForce` değerini biraz düşür.
- **Kutbu değiştiriyorum ama hareket etmiyor:** Rigidbody'deki `Is Kinematic` kutucuğunun İŞARETSİZ olduğundan emin ol. Objelerin birbirine `effectRadius` mesafesinden daha yakın olduğunu kontrol et.
- **Silah boşa sıkıyor / Ses gelmiyor:** Kameranın (veya silahın) `Range` değerini artır. Hâlâ ses yoksa `Audio Source` boşluğuna kameranın eklendiğinden emin ol.

Hazır ayarları kullanabilir veya yukarıdaki parametreleri değiştirerek kendi bulmaca dinamiklerini oluşturabilirsin. İyi tasarımlar!