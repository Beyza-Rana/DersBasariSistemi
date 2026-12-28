namespace DersBasari.Entities;

// Vize, ödev veya final gibi, nota etki eden bir parça.
public class DegerlendirmeBileseni
{
    public int Id { get; private set; }
    public string Ad { get; private set; } = "";
    public decimal Agirlik { get; private set; }

    public DegerlendirmeBileseni(string ad, decimal agirlik, int id = 0)
    {
        Id = id;
        Guncelle(ad, agirlik);
    }

    public void Guncelle(string ad, decimal agirlik)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new IsKuraliHatasi("Bileşen adı boş olamaz.");
        }

        if (agirlik <= 0 || agirlik > 100)
        {
            throw new IsKuraliHatasi("Ağırlık 0'dan büyük, en fazla 100 olmalıdır.");
        }

        Ad = ad.Trim();
        Agirlik = agirlik;
    }
}