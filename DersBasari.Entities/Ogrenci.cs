namespace DersBasari.Entities;

public class Ogrenci
{
    public int Id { get; private set; }
    public string OgrenciNo { get; private set; } = "";
    public string Ad { get; private set; } = "";
    public string Soyad { get; private set; } = "";
    public bool Aktif { get; private set; }

    public string AdSoyad => $"{Ad} {Soyad}";

    public Ogrenci(string ogrenciNo, string ad, string soyad, int id = 0, bool aktif = true)
    {
        Id = id;
        Aktif = aktif;
        Guncelle(ogrenciNo, ad, soyad);
    }

    public void Guncelle(string ogrenciNo, string ad, string soyad)
    {
        if (string.IsNullOrWhiteSpace(ogrenciNo) ||
            string.IsNullOrWhiteSpace(ad) ||
            string.IsNullOrWhiteSpace(soyad))
        {
            throw new IsKuraliHatasi("Öğrenci numarası, adı ve soyadı boş olamaz.");
        }

        OgrenciNo = ogrenciNo.Trim();
        Ad = ad.Trim();
        Soyad = soyad.Trim();
    }

    public void PasifeAl()
    {
        Aktif = false;
    }

    public void AktifYap()
    {
        Aktif = true;
    }
}