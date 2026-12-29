using DersBasari.Entities;
using MySqlConnector;

namespace DersBasari.DAL;

public interface IOgrenciDeposu
{
    List<Ogrenci> Listele(string arama = "");
    int Ekle(Ogrenci ogrenci);
    void Guncelle(Ogrenci ogrenci);
}

public class OgrenciDeposu : DepoTemeli, IOgrenciDeposu
{
    public List<Ogrenci> Listele(string arama = "")
    {
        var ogrenciler = new List<Ogrenci>();

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(
            "SELECT id, ogrenci_no, ad, soyad, aktif FROM Ogrenciler " +
            "WHERE ogrenci_no LIKE @arama OR CONCAT(ad, ' ', soyad) LIKE @arama " +
            "ORDER BY ogrenci_no", baglanti);
        komut.Parameters.AddWithValue("@arama", $"%{arama}%");
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            ogrenciler.Add(new Ogrenci(
                okuyucu.GetString("ogrenci_no"),
                okuyucu.GetString("ad"),
                okuyucu.GetString("soyad"),
                okuyucu.GetInt32("id"),
                okuyucu.GetBoolean("aktif")));
        }

        return ogrenciler;
    }

    public int Ekle(Ogrenci ogrenci)
    {
        return Calistir(
            "INSERT INTO Ogrenciler (ogrenci_no, ad, soyad) VALUES (@no, @ad, @soyad)",
            ("@no", ogrenci.OgrenciNo), ("@ad", ogrenci.Ad), ("@soyad", ogrenci.Soyad));
    }

    public void Guncelle(Ogrenci ogrenci)
    {
        Calistir(
            "UPDATE Ogrenciler SET ogrenci_no = @no, ad = @ad, soyad = @soyad, aktif = @aktif WHERE id = @id",
            ("@no", ogrenci.OgrenciNo), ("@ad", ogrenci.Ad), ("@soyad", ogrenci.Soyad),
            ("@aktif", ogrenci.Aktif), ("@id", ogrenci.Id));
    }
}