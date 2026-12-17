namespace YMH219_Translator;

// Çeviri yapılamadığında kullanıcıya gösterilecek mesajı taşır
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj) : base(mesaj)
    {
    }
}
