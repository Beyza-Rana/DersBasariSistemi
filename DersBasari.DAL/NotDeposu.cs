using DersBasari.Entities;
using MySqlConnector;

namespace DersBasari.DAL;

public interface INotDeposu
{
    List<NotKaydi> DerseGoreListele(int dersId);
    int Ekle(NotKaydi not);
    void Guncelle(NotKaydi not);
}

public class NotDeposu : DepoTemeli, INotDeposu
{
    public List<NotKaydi> DerseGoreListele(int dersId)
    {
        var notlar = new List<NotKaydi>();

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(
            "SELECT n.id, n.ogrenci_id, n.bilesen_id, n.puan FROM NotKayitlari n " +
            "JOIN DegerlendirmeBilesenleri b ON b.id = n.bilesen_id " +
            "WHERE b.ders_id = @dersId", baglanti);
        komut.Parameters.AddWithValue("@dersId", dersId);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            notlar.Add(new NotKaydi(
                okuyucu.GetInt32("ogrenci_id"),
                okuyucu.GetInt32("bilesen_id"),
                okuyucu.GetDecimal("puan"),
                okuyucu.GetInt32("id")));
        }

        return notlar;
    }

    public int Ekle(NotKaydi not)
    {
        return Calistir(
            "INSERT INTO NotKayitlari (ogrenci_id, bilesen_id, puan) VALUES (@ogrenciId, @bilesenId, @puan)",
            ("@ogrenciId", not.OgrenciId), ("@bilesenId", not.BilesenId), ("@puan", not.Puan));
    }

    public void Guncelle(NotKaydi not)
    {
        Calistir(
            "UPDATE NotKayitlari SET puan = @puan WHERE id = @id",
            ("@puan", not.Puan), ("@id", not.Id));
    }
}