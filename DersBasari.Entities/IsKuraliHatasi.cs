namespace DersBasari.Entities;

// Bir iş kuralı bozulduğunda fırlatılan hata.
public class IsKuraliHatasi : Exception
{
    public IsKuraliHatasi(string mesaj) : base(mesaj)
    {
    }
}