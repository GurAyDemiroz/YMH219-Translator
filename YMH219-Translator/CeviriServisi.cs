using System.Text.Json;
using System.Text.Json.Serialization;

namespace YMH219_Translator;

public class CeviriServisi
{
    private HttpClient istemci;
    private JsonSerializerOptions jsonAyarlari;

    public CeviriServisi()
    {
        istemci = new HttpClient();
        istemci.BaseAddress = new Uri("https://api.mymemory.translated.net/");
        istemci.Timeout = TimeSpan.FromSeconds(15);

        // responseStatus bazen sayı (200) bazen metin ("403") geliyor, ikisini de okuyabilsin
        jsonAyarlari = new JsonSerializerOptions();
        jsonAyarlari.NumberHandling = JsonNumberHandling.AllowReadingFromString;
    }

    public async Task<string> CevirAsync(string metin, string kaynakKod, string hedefKod)
    {
        // Örnek: get?q=Merhaba&langpair=tr|en
        string adres = "get?q=" + Uri.EscapeDataString(metin) + "&langpair=" + kaynakKod + "|" + hedefKod;

        string json;
        try
        {
            json = await istemci.GetStringAsync(adres);
        }
        catch (HttpRequestException ex)
        {
            if (ex.StatusCode != null)
            {
                throw new CeviriHatasi("Çeviri servisi hata döndürdü (HTTP " + (int)ex.StatusCode + "). Biraz sonra tekrar deneyin.");
            }
            throw new CeviriHatasi("Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.");
        }
        catch (TaskCanceledException)
        {
            throw new CeviriHatasi("Çeviri servisi 15 saniye içinde cevap vermedi. Biraz sonra tekrar deneyin.");
        }

        MyMemoryCevap? cevap;
        try
        {
            cevap = JsonSerializer.Deserialize<MyMemoryCevap>(json, jsonAyarlari);
        }
        catch (JsonException)
        {
            throw new CeviriHatasi("Servisten gelen cevap okunamadı.");
        }

        if (cevap == null || cevap.Veri == null || cevap.Veri.CevrilenMetin == null)
        {
            throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.");
        }
        if (cevap.KotaBitti == true)
        {
            throw new CeviriHatasi("MyMemory'nin günlük ücretsiz çeviri sınırı doldu. Yarın tekrar deneyin.");
        }
        if (cevap.Durum != 200)
        {
            throw new CeviriHatasi("Çeviri servisi isteği kabul etmedi: " + cevap.Aciklama);
        }

        // Satır sonları \n olarak geliyor, TextBox'ta alt satıra geçmesi için \r\n yapılıyor
        string ceviri = cevap.Veri.CevrilenMetin.Replace("\r\n", "\n");
        return ceviri.Replace("\n", Environment.NewLine);
    }
}
