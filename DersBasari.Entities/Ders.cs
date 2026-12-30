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
        Id = id;
        Guncelle(kod, ad);
        Kesinlesti = kesinlesti;

        if (bilesenler != null)
        {
            _bilesenler.AddRange(bilesenler);
        }
    }

    public void Guncelle(string kod, string ad)
    {
        if (string.IsNullOrWhiteSpace(kod) || string.IsNullOrWhiteSpace(ad))
        {
            throw new IsKuraliHatasi("Ders kodu ve adı boş olamaz.");
        }

        Kod = kod.Trim();
        Ad = ad.Trim();
    }

    // Kesinleşen dersin notları ve ağırlıkları değiştirilemez.
    public void AcikOlmali()
    {
        if (Kesinlesti)
        {
            throw new IsKuraliHatasi("Ders kesinleştiği için değişiklik yapılamaz.");
        }
    }

    public DegerlendirmeBileseni BilesenBul(int bilesenId)
    {
        return _bilesenler.FirstOrDefault(b => b.Id == bilesenId)
            ?? throw new IsKuraliHatasi("Bu bileşen seçilen derse ait değil.");
    }

    public void BilesenGuncelle(int bilesenId, string ad, decimal agirlik)
    {
        AcikOlmali();
        var bilesen = BilesenBul(bilesenId);

        if (AgirlikToplami - bilesen.Agirlik + agirlik > 100)
        {
            throw new IsKuraliHatasi("Ağırlıkların toplamı %100'ü aşamaz.");
        }

        bilesen.Guncelle(ad, agirlik);
    }

    public void BilesenEkle(DegerlendirmeBileseni bilesen)
    {
        AcikOlmali();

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
            throw new IsKuraliHatasi($"Ağırlık toplamı %{AgirlikToplami:0.##}. Kesinleştirmek için %100 olmalıdır.");
        }

        Kesinlesti = true;
    }
}