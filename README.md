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

## Özellikler

Geliştirme devam ediyor. Föydeki asgari gereksinimler:

- [x] Kaynak ve hedef dil seçilip metin girilebilecek
- [x] API'ye asenkron istek atılacak, çeviri arayüzde görünecek; istek sürerken arayüz donmayacak
- [x] Ağ ya da servis hatasında anlaşılır bir mesaj gösterilecek, uygulama kapanmayacak
- [x] Çeviri işlemi ayrı bir servis sınıfında (`CeviriServisi`) olacak

Şu an çalışanlar:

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

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
