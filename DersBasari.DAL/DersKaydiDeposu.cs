using DersBasari.Entities;
using MySqlConnector;

namespace DersBasari.DAL;

public interface IDersKaydiDeposu
{
    List<Ogrenci> DersinOgrencileri(int dersId);
    int Ekle(DersKaydi kayit);
}

public class DersKaydiDeposu : DepoTemeli, IDersKaydiDeposu
{
    public List<Ogrenci> DersinOgrencileri(int dersId)
    {
        var ogrenciler = new List<Ogrenci>();

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(
            "SELECT o.id, o.ogrenci_no, o.ad, o.soyad, o.aktif FROM Ogrenciler o " +
            "JOIN DersKayitlari k ON k.ogrenci_id = o.id " +
            "WHERE k.ders_id = @dersId ORDER BY o.ogrenci_no", baglanti);
        komut.Parameters.AddWithValue("@dersId", dersId);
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

    public int Ekle(DersKaydi kayit)
    {
        return Calistir(
            "INSERT INTO DersKayitlari (ders_id, ogrenci_id) VALUES (@dersId, @ogrenciId)",
            ("@dersId", kayit.DersId), ("@ogrenciId", kayit.OgrenciId));
    }
}