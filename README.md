# YMH219 - Translator (Çok Dilli Çeviri Uygulaması)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Kullanıcının girdiği metni, bir çeviri web servisine (API) istek göndererek seçilen dile çeviren bir Windows Forms uygulaması geliştirilecek.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms (`net10.0-windows`)
- `HttpClient` ve `System.Text.Json` (.NET ile birlikte gelir, ek NuGet paketi yok)
- MyMemory çeviri API'si: https://mymemory.translated.net/doc/spec.php

API olarak MyMemory seçildi: ücretsiz, kayıt ve API anahtarı gerektirmiyor. Bu yüzden depoda saklanması gereken bir anahtar da yok.

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-Translator.git
   ```
2. `YMH219-Translator.slnx` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli).
3. F5 ile çalıştırın. Komut satırından çalıştırmak için `dotnet run --project YMH219-Translator` yazmanız yeterli.

Çeviri için internet bağlantısı gerekir.

## Proje Yapısı

- `CeviriServisi.cs`: MyMemory'ye istek atan ve cevabı okuyan sınıf (`CevirAsync`)
- `MyMemoryCevap.cs`: API'den gelen JSON'un C# karşılığı
- `CeviriHatasi.cs`: kullanıcıya gösterilecek hata mesajını taşıyan istisna sınıfı
- `CeviriKaydi.cs`: geçmişteki bir çeviri (saat, diller, metin, çeviri)
- `Dil.cs`: dil adı ve kodu
- `Form1.cs`: form olayları (çevir, dil değiştir, kopyala, geçmiş)

## Özellikler

Föydeki asgari gereksinimler:

- [x] Kaynak ve hedef dil seçilip metin girilebilecek
- [x] API'ye asenkron istek atılacak, çeviri arayüzde görünecek; istek sürerken arayüz donmayacak
- [x] Ağ ya da servis hatasında anlaşılır bir mesaj gösterilecek, uygulama kapanmayacak
- [x] Çeviri işlemi ayrı bir servis sınıfında (`CeviriServisi`) olacak

İsteğe bağlı geliştirmelerden çeviri geçmişi, geçmişi dosyaya kaydetme ve hazır dil listesi yapıldı. Sesli okutma yapılmadı.

Ayrıntılar:

- 9 dil arasında çeviri (Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca)
- `↔` düğmesi kaynak ve hedef dili yer değiştirir; çeviri yapılmışsa çeviriyi kaynak kutusuna alır
- Karakter sayacı (MyMemory tek istekte en çok 500 karakter kabul ediyor)
- `CeviriServisi.CevirAsync` MyMemory'ye `HttpClient` ile GET isteği atar, gelen JSON'u `System.Text.Json` ile `MyMemoryCevap` sınıfına çevirir
- İstek sürerken Çevir düğmesi kapanır, alt çubukta "Çevriliyor..." yazar
- Kopyala düğmesi çeviriyi panoya alır
- Hatalar `CeviriHatasi` sınıfıyla forma taşınır ve mesaj kutusunda gösterilir, uygulama kapanmaz:
  - internet yoksa: "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin."
  - servis 15 saniyede cevap vermezse zaman aşımı mesajı
  - MyMemory isteği reddederse (HTTP kodu yine 200 geliyor, hata `responseStatus` alanında) servisin açıklaması
  - günlük ücretsiz kota bittiyse (`quotaFinished`) ayrı mesaj
- İstek atmadan önce kontrol: boş metin, kaynak ve hedef dilin aynı olması, 500 karakterden uzun metin
- Çeviri geçmişi (`CeviriKaydi` sınıfı): başarılı her çeviri saat, diller, metin ve çeviriyle listeye eklenir, en yenisi en üstte
- Geçmişteki bir satıra çift tıklayınca (ya da seçip Enter'a basınca) diller ve metinler forma geri gelir
- "TXT olarak kaydet" geçmişi tarih ve dillerle birlikte bir metin dosyasına yazar; "Geçmişi temizle" onay sorup listeyi boşaltır

## Ekran Görüntüleri

Çeviri ve geçmiş listesi:

![Çeviri](ekran-goruntuleri/ceviri.png)

İnternet yokken Çevir'e basınca (sanal makinenin ağ bağlantısı kesilerek denendi). Uygulama kapanmıyor, bağlantı gelince tekrar çevrilebiliyor:

![Çevrimdışı hata](ekran-goruntuleri/cevrimdisi-hata.png)

İnternet bir çeviriden hemen sonra kesilirse önceki bağlantı açık kaldığı için cevap bekleniyor, mesaj 15 saniyelik zaman aşımından sonra geliyor:

![Zaman aşımı](ekran-goruntuleri/zaman-asimi.png)

## Bilinen Sınırlamalar

- MyMemory'nin anahtarsız kullanımında günlük bir çeviri sınırı var. Sınır dolunca uygulama bunu mesajla söylüyor, ertesi gün tekrar çalışıyor.
- Tek seferde en çok 500 karakter çevrilebiliyor.
- Geçmiş yalnız uygulama açıkken tutuluyor; kapatmadan önce TXT olarak kaydetmek gerekiyor.

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
