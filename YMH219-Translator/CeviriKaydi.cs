namespace YMH219_Translator;

// Geçmiş listesindeki bir çeviri
public class CeviriKaydi
{
    public DateTime Zaman { get; set; }
    public Dil Kaynak { get; set; }
    public Dil Hedef { get; set; }
    public string Metin { get; set; }
    public string Ceviri { get; set; }

    public CeviriKaydi(DateTime zaman, Dil kaynak, Dil hedef, string metin, string ceviri)
    {
        this.Zaman = zaman;
        this.Kaynak = kaynak;
        this.Hedef = hedef;
        this.Metin = metin;
        this.Ceviri = ceviri;
    }

    // TXT dosyasına yazılan hali
    public string DosyaMetni()
    {
        string metin = "[" + Zaman.ToString("dd.MM.yyyy HH:mm:ss") + "] " + Kaynak.Ad + " -> " + Hedef.Ad + Environment.NewLine;
        metin += Metin + Environment.NewLine;
        metin += "Çeviri: " + Ceviri + Environment.NewLine;
        return metin;
    }
}
