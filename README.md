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

- [ ] Kaynak ve hedef dil seçilip metin girilebilecek
- [ ] API'ye asenkron istek atılacak, çeviri arayüzde görünecek; istek sürerken arayüz donmayacak
- [ ] Ağ ya da servis hatasında anlaşılır bir mesaj gösterilecek, uygulama kapanmayacak
- [ ] Çeviri işlemi ayrı bir servis sınıfında (`CeviriServisi`) olacak

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
