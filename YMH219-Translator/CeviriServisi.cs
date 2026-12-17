using System.Text.Json;

namespace YMH219_Translator;

public class CeviriServisi
{
    private HttpClient istemci;

    public CeviriServisi()
    {
        istemci = new HttpClient();
        istemci.BaseAddress = new Uri("https://api.mymemory.translated.net/");
    }

    public async Task<string> CevirAsync(string metin, string kaynakKod, string hedefKod)
    {
        // Örnek: get?q=Merhaba&langpair=tr|en
        string adres = "get?q=" + Uri.EscapeDataString(metin) + "&langpair=" + kaynakKod + "|" + hedefKod;

        string json = await istemci.GetStringAsync(adres);
        MyMemoryCevap? cevap = JsonSerializer.Deserialize<MyMemoryCevap>(json);

        if (cevap == null || cevap.Veri == null || cevap.Veri.CevrilenMetin == null)
        {
            throw new Exception("Servisten beklenmeyen bir cevap geldi.");
        }

        // Satır sonları \n olarak geliyor, TextBox'ta alt satıra geçmesi için \r\n yapılıyor
        string ceviri = cevap.Veri.CevrilenMetin.Replace("\r\n", "\n");
        return ceviri.Replace("\n", Environment.NewLine);
    }
}
