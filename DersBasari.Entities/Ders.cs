namespace DersBasari.Entities;

public class Ders
{
    private readonly List<DegerlendirmeBileseni> _bilesenler = new();

    public int Id { get; private set; }
    public string Kod { get; private set; } = "";
    public string Ad { get; private set; } = "";
    public bool Kesinlesti { get; private set; }

    public IReadOnlyList<DegerlendirmeBileseni> Bilesenler => _bilesenler;
    public decimal AgirlikToplami => _bilesenler.Sum(b => b.Agirlik);

    public Ders(string kod, string ad, int id = 0, bool kesinlesti = false,
        IEnumerable<DegerlendirmeBileseni>? bilesenler = null)
    {
        if (string.IsNullOrWhiteSpace(kod) || string.IsNullOrWhiteSpace(ad))
        {
            throw new IsKuraliHatasi("Ders kodu ve adı boş olamaz.");
        }

        Id = id;
        Kod = kod.Trim();
        Ad = ad.Trim();
        Kesinlesti = kesinlesti;

        if (bilesenler != null)
        {
            _bilesenler.AddRange(bilesenler);
        }
    }

    public void BilesenEkle(DegerlendirmeBileseni bilesen)
    {
        if (Kesinlesti)
        {
            throw new IsKuraliHatasi("Kesinleşmiş dersin bileşenleri değiştirilemez.");
        }

        if (AgirlikToplami + bilesen.Agirlik > 100)
        {
            throw new IsKuraliHatasi("Ağırlıkların toplamı %100'ü aşamaz.");
        }

        _bilesenler.Add(bilesen);
    }

    public void Kesinlestir()
    {
        if (Kesinlesti)
        {
            throw new IsKuraliHatasi("Ders zaten kesinleşmiş.");
        }

        if (AgirlikToplami != 100)
        {
            throw new IsKuraliHatasi($"Ağırlık toplamı %{AgirlikToplami}. Kesinleştirmek için %100 olmalıdır.");
        }

        Kesinlesti = true;
    }
}