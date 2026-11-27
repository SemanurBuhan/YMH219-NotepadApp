# Renkli Not Defteri 📝

Nesne Tabanlı Programlama dersi için yaptığım bir not defteri uygulaması. Klasik bir not defterinden biraz farklı olsun diye notları **yapışkan not (post-it) renkleriyle** gösteriyor. Notlar bilgisayara kaydediliyor, program kapatılıp açılınca hepsi geri geliyor.

## Ekran Görüntüleri

**Ana ekran**

<img src="screenshots/01-ana-ekran.png" width="700">

**Kategoriye göre filtreleme**

<img src="screenshots/02-kategori-filtresi.png" width="700">

**TXT olarak dışa aktarılan not**

<img src="screenshots/03-txt-disa-aktarma.png" width="600">

## Kullanılan Teknolojiler

- C# ve .NET 10
- Windows Forms
- Visual Studio 2026
- Notları kaydetmek için .NET'in kendi içinde gelen **System.Text.Json** kütüphanesini kullandım. Ek bir NuGet paketi kurmadım.

## Nasıl Çalıştırılır?

1. Projeyi klonlayın:
   ```
   git clone https://github.com/SemanurBuhan/YMH219-NotepadApp.git
   ```
2. `NotDefteri.sln` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

## Özellikler

- **Not ekleme, düzenleme ve silme:** "+ Yeni Not" ile not ekleniyor. Başlık ve içerik doğrudan değiştirilebiliyor. Silmeden önce onay soruluyor.
- **Otomatik kaydetme:** Yazmayı bıraktıktan birkaç saniye sonra not kendiliğinden kaydediliyor. İstenirse Kaydet butonu ya da Ctrl+S de kullanılabiliyor.
- **Kalıcı kayıt:** Tüm notlar JSON dosyasına kaydediliyor ve program açılınca otomatik olarak geri yükleniyor.
- **Tarih bilgisi:** Her notun oluşturulma ve son düzenlenme tarihi tutuluyor.
- **TXT olarak dışa aktarma:** Seçilen not başlığı, kategorisi ve tarihleriyle birlikte .txt dosyası olarak kaydedilebiliyor.
- **Renkler:** Her nota sarı, pembe, mavi, yeşil ya da mor renk verilebiliyor. Not hem listede hem yazma alanında o renkte görünüyor.
- **Sabitleme:** ★ Sabitle ile önemli notlar listenin en üstünde kalıyor.
- **Kategoriler:** Genel, Okul, Kişisel, İş ve Fikir. Soldan kategori seçince sadece o kategorideki notlar görünüyor.
- **Arama:** Başlığında ya da içeriğinde aranan kelime geçen notlar listeleniyor.
- **Kelime ve karakter sayısı** alt kısımda görünüyor.
- **Hata kontrolleri:** Not dosyası yoksa (ilk açılış) program boş açılıp bir hoş geldin notu oluşturuyor. Dosya bozulmuşsa program kapanmıyor; uyarı verip bozuk dosyayı yedekliyor. Dosya kaydedilemezse hata mesajı gösteriliyor.

## Kısayollar

| Kısayol | Ne yapar? |
|---|---|
| Ctrl + N | Yeni not |
| Ctrl + S | Kaydet |
| Ctrl + E | Seçili notu TXT olarak dışa aktar |

## Kodun Yapısı

- **Modeller/Not:** Bir notun bilgileri: başlık, içerik, kategori, renk, sabitlenme durumu ve tarihler.
- **Modeller/NotRengi:** Not renkleri.
- **Servisler/NotDeposu:** Notları bir listede (`List<Not>`) tutuyor; ekleme, silme, listeleme, JSON'a kaydetme ve JSON'dan yükleme işlerini yapıyor.
- **Servisler/DisaAktarici:** Notu .txt dosyasına yazıyor.
- **Yardimcilar/RenkPaleti:** Renklerin karşılığı olan açık ve koyu tonlar.
- **AnaForm:** Arayüz ve butonların yaptığı işler.

Derste gördüğümüz sınıf ve liste kullanımı, dosya işlemleri, serileştirme (JSON) ve hata yakalama (try-catch) konularını bu projede kullandım.

## Eksikler ve Geliştirilebilecekler

- Sadece Windows'ta çalışıyor.
- Yazılar düz metin, kalın veya italik yazma gibi biçimlendirme yok.
- Kategoriler sabit, kullanıcı yeni kategori ekleyemiyor.
- İleride eklemek istediklerim: yazı biçimlendirme, kendi kategorilerini oluşturma ve notlara hatırlatıcı ekleme.

## Hazırlayan

- **Ad Soyad:** Semanur Buhan
- **Öğrenci No:** 250541007
- **Ders:** YMH219 Nesne Tabanlı Programlama
