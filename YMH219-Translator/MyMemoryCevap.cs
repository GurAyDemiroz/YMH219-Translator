using System.Text.Json.Serialization;

namespace YMH219_Translator;

// MyMemory'nin döndürdüğü JSON'un kullandığımız kısmı
public class MyMemoryCevap
{
    [JsonPropertyName("responseData")]
    public CevapVerisi? Veri { get; set; }

    // Başarılıysa 200. Hata olduğunda HTTP kodu yine 200 geliyor, hata buraya "403" gibi metin olarak yazılıyor
    [JsonPropertyName("responseStatus")]
    public int Durum { get; set; }

    [JsonPropertyName("responseDetails")]
    public string? Aciklama { get; set; }

    [JsonPropertyName("quotaFinished")]
    public bool? KotaBitti { get; set; }
}

public class CevapVerisi
{
    [JsonPropertyName("translatedText")]
    public string? CevrilenMetin { get; set; }
}
