# Yeşil Adım – Sınıf Geri Dönüşüm ve Ödül Sistemi

Öğrenciler üyelik oluşturur; kağıt, plastik, cam veya metal miktarını kilogramla kaydeder. Çevre Elçisi kayıtları kontrol edip onaylayınca puan öğrenciye eklenir. Öğrenci puanıyla 100 puanlık bez çanta, 200 puanlık matara, 300 puanlık mini saksı ve tohum seti ya da 400 puanlık doğa kitapları setini talep eder. Yönetici ödülü onaylayınca onaylanan ödüller öğrencinin panelinde görünür ve puan düşülür.

## Puanlama
Kağıt 10, plastik 20, cam 15, metal 30 puan/kg. Örnek: 5 kg kağıt 50; 5 kg metal 150 puan.

## Roller ve girişler
- **Öğrenci:** Kayıt, puan ve ödül geçmişini görür; dönüşüm kaydı ve ödül talebi oluşturur.
- **Çevre Elçisi:** Bekleyen dönüşüm kayıtlarını onaylar. Giriş: `elci` / `5678`.
- **Yönetici:** Ödül taleplerini onaylar. Giriş: `admin` / `1234`.

“Hakkında” sekmesinde örnek kurum tanıtımı vardır. Formdaki kontroller Visual Studio Tasarım görünümünden düzenlenebilir.

## Projeyi açma
`YesilAdim.slnx` dosyasını Visual Studio'da açın. `YesilAdim.WinForms` başlangıç projesidir; sınıflar `YesilAdim.Core` Class Library içindedir. Projeler .NET 8 hedefler. Üyeler, puanlar, kayıtlar, ödül talepleri ve stoklar uygulama klasöründeki yesiladim_veri.json dosyasında saklanır.


## Nesne yönelimli programlama örnekleri
- **Kapsülleme:** Özellikler `private set` ile korunur; öğrenci puanı `PuanEkle` ve `PuanHarca` metotlarıyla değiştirilir.
- **Kurucu metot:** `Ogrenci`, `Odul` ve `SinifProjesi` oluşturulurken başlangıç bilgileri kurucu metotlarda atanır.
- **Abstract sınıf ve kalıtım:** `Kullanici` soyut sınıftır; `Ogrenci`, `CevreElcisi` ve `Yonetici` sınıfları ondan türetilir.
- **Sanal fonksiyon:** `Kullanici.RolAdiniGetir()` sanal metottur. Alt sınıflar `override` ile kendi rol adını döndürür; giriş ekranındaki başlık bunu kullanır.
- **Arayüz ve polimorfizm:** `GeriDonusumKaydi`, `IPuanKazandirabilir` arayüzünü uygular. Onay sırasında kayıt bu arayüz türünde kullanılır ve puan kazandırma işlemi arayüz metodu üzerinden çağrılır.

## Ek özellikler
- Çevre Elçisi, geri dönüşüm kaydını onaylayabilir veya gerekçe yazarak reddedebilir. Öğrenci red nedenini kendi geçmişinde görür.
- Öğrenci panelinden e-posta ve telefon güncellenebilir; öğrenciler puanlarına göre sıralanır.
- Yönetici ödül stok miktarlarını düzenler. Stokta olmayan ödül talep edilemez; onaylanan taleple stok bir azalır.
- Üyeler, puanlar, kayıtlar, talepler ve stok bilgileri `yesiladim_veri.json` dosyasına kaydedilir. Dosya uygulamanın çalıştırıldığı klasörde oluşturulur.
- Uygulama içi veriler örnek eğitim verileridir; bu basit projede parola güvenliği ve çok kullanıcılı eş zamanlı kullanım hedeflenmemiştir.

## Öğrenci ve kayıt yenilikleri
- Atık türü özeti, onaylı kağıt, plastik, cam ve metal miktarlarını metin tabanlı basit çubuklarla gösterir.
- Öğrenci aylık kilogram hedefi belirler ve mevcut ayın onaylı miktarını takip eder.
- 5, 20 ve 50 kg eşiklerinde başarı rozetleri kazanılır.
- Öğrenci panelinde sınıfın onaylı toplam kilosu görünür.
- Çevre Elçisi bekleyen kayıtları öğrenci adına ve atık türüne göre filtreleyebilir.
- Ödül seçiminde kısa açıklama ve stok bilgisi de listelenir.

Atık puanları `AtikTuru` sınıfında; rozet eşikleri `BasariRozeti` sınıfında tutulur. Kullanıcı rolleri `Kullanici` soyut sınıfından türer ve `RolAdiniGetir` sanal metodunu ezerek kendi rol adlarını verir.


WinForms tasarım denetimleri Visual Studio varsayılan adlandırma düzenini kullanır (ör. comboBox1, label1, button1). Projeyi farklı bir bilgisayarda açınca denetim adları makineye bağlı olmadığı için kod ve tasarım dosyaları birlikte çalışır.


