namespace YMH219_Translator;

public class Dil
{
    public string Ad { get; set; }
    public string Kod { get; set; }

    public Dil(string ad, string kod)
    {
        this.Ad = ad;
        this.Kod = kod;
    }

    // ComboBox'ta görünen metin
    public override string ToString()
    {
        return Ad + " (" + Kod + ")";
    }
}
