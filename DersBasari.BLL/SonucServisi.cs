using DersBasari.DAL;
using DersBasari.Entities;

namespace DersBasari.BLL;

// Başarı listesindeki bir satır.
public class OgrenciSonucu
{
    public Ogrenci Ogrenci { get; }
    public decimal? Ortalama { get; }
    public string EksikNotlar { get; }
    public string OgrenciNo => Ogrenci.OgrenciNo;
    public string AdSoyad => Ogrenci.AdSoyad;

    public OgrenciSonucu(Ogrenci ogrenci, decimal? ortalama, string eksikNotlar)
    {
        Ogrenci = ogrenci;
        Ortalama = ortalama;
        EksikNotlar = eksikNotlar;
    }
}

public class SonucServisi
{
    private readonly IDersDeposu _dersDeposu = new DersDeposu();
    private readonly DersServisi _dersServisi = new();
    private readonly OgrenciServisi _ogrenciServisi = new();
    private readonly NotServisi _notServisi = new();
    private readonly OrtalamaHesaplayici _hesaplayici = new();

    public List<OgrenciSonucu> BasariListesi(int dersId)
    {
        var ders = _dersServisi.Getir(dersId);
        var notlar = _notServisi.DersinNotlari(dersId);
        var sonuclar = new List<OgrenciSonucu>();

        foreach (var ogrenci in _ogrenciServisi.DersinOgrencileri(dersId))
        {
            var ogrenciNotlari = notlar.Where(n => n.OgrenciId == ogrenci.Id).ToList();
            var eksikler = _hesaplayici.EksikBilesenler(ders, ogrenciNotlari).Select(b => b.Ad);

            sonuclar.Add(new OgrenciSonucu(
                ogrenci,
                _hesaplayici.Hesapla(ders, ogrenciNotlari),
                string.Join(", ", eksikler)));
        }

        return sonuclar;
    }

    // Bütün kurallar sağlanmadan veri tabanına hiçbir şey yazılmaz.
    public void Kesinlestir(int dersId)
    {
        var ders = _dersServisi.Getir(dersId);
        ders.Kesinlestir();

        var sonuclar = BasariListesi(dersId);

        if (sonuclar.Count == 0)
        {
            throw new IsKuraliHatasi("Derse kayıtlı öğrenci yok.");
        }

        var eksik = sonuclar.FirstOrDefault(s => s.EksikNotlar != "");

        if (eksik != null)
        {
            throw new IsKuraliHatasi($"{eksik.Ogrenci.AdSoyad} için eksik not var: {eksik.EksikNotlar}.");
        }

        _dersDeposu.Guncelle(ders);
    }
}