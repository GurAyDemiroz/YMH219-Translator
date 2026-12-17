using System.Text.Json.Serialization;

namespace YMH219_Translator;

// MyMemory'nin döndürdüğü JSON'un kullandığımız kısmı
public class MyMemoryCevap
{
    [JsonPropertyName("responseData")]
    public CevapVerisi? Veri { get; set; }
}

public class CevapVerisi
{
    [JsonPropertyName("translatedText")]
    public string? CevrilenMetin { get; set; }
}
