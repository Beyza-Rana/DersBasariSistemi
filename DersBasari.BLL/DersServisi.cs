using DersBasari.DAL;
using DersBasari.Entities;

namespace DersBasari.BLL;

public class DersServisi
{
    private readonly IDersDeposu _dersDeposu = new DersDeposu();
    private readonly IBilesenDeposu _bilesenDeposu = new BilesenDeposu();

    public List<Ders> Listele()
    {
        return _dersDeposu.Listele();
    }

    public Ders Getir(int dersId)
    {
        return _dersDeposu.Getir(dersId) ?? throw new IsKuraliHatasi("Ders bulunamadı.");
    }

    public int Ekle(string kod, string ad)
    {
        return _dersDeposu.Ekle(new Ders(kod, ad));
    }

    public void Guncelle(int dersId, string kod, string ad)
    {
        var ders = Getir(dersId);
        ders.Guncelle(kod, ad);
        _dersDeposu.Guncelle(ders);
    }

    public void Sil(int dersId)
    {
        _dersDeposu.Sil(dersId);
    }

    public void BilesenEkle(int dersId, string ad, decimal agirlik)
    {
        var ders = Getir(dersId);
        var bilesen = new DegerlendirmeBileseni(ad, agirlik);
        ders.BilesenEkle(bilesen);
        _bilesenDeposu.Ekle(dersId, bilesen);
    }

    public void BilesenGuncelle(int dersId, int bilesenId, string ad, decimal agirlik)
    {
        var ders = Getir(dersId);
        ders.BilesenGuncelle(bilesenId, ad, agirlik);
        _bilesenDeposu.Guncelle(ders.BilesenBul(bilesenId));
    }

    public void BilesenSil(int dersId, int bilesenId)
    {
        Getir(dersId).AcikOlmali();
        _bilesenDeposu.Sil(bilesenId);
    }
}