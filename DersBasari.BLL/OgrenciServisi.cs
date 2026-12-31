using DersBasari.DAL;
using DersBasari.Entities;

namespace DersBasari.BLL;

public class OgrenciServisi
{
    private readonly IOgrenciDeposu _ogrenciDeposu = new OgrenciDeposu();
    private readonly IDersKaydiDeposu _kayitDeposu = new DersKaydiDeposu();
    private readonly DersServisi _dersServisi = new();

    public List<Ogrenci> Listele(string arama = "")
    {
        return _ogrenciDeposu.Listele(arama);
    }

    public List<Ogrenci> DersinOgrencileri(int dersId)
    {
        return _kayitDeposu.DersinOgrencileri(dersId);
    }

    public int Ekle(string ogrenciNo, string ad, string soyad)
    {
        return _ogrenciDeposu.Ekle(new Ogrenci(ogrenciNo, ad, soyad));
    }

    public void Guncelle(Ogrenci ogrenci, string ogrenciNo, string ad, string soyad)
    {
        var guncel = new Ogrenci(ogrenciNo, ad, soyad, ogrenci.Id, ogrenci.Aktif);
        _ogrenciDeposu.Guncelle(guncel);
    }

    // Aktif öğrenciyi pasife alır, pasif öğrenciyi yeniden aktif yapar.
    public void DurumDegistir(Ogrenci ogrenci)
    {
        if (ogrenci.Aktif)
        {
            ogrenci.PasifeAl();
        }
        else
        {
            ogrenci.AktifYap();
        }

        _ogrenciDeposu.Guncelle(ogrenci);
    }

    public void DerseKaydet(int dersId, Ogrenci ogrenci)
    {
        if (!ogrenci.Aktif)
        {
            throw new IsKuraliHatasi("Pasif öğrenci derse kaydedilemez.");
        }

        _dersServisi.Getir(dersId).AcikOlmali();
        _kayitDeposu.Ekle(new DersKaydi(dersId, ogrenci.Id));
    }
}