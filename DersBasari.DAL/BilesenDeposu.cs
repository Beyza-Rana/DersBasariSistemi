using DersBasari.Entities;
using MySqlConnector;

namespace DersBasari.DAL;

public interface IBilesenDeposu
{
    List<DegerlendirmeBileseni> DerseGoreListele(int dersId);
    int Ekle(int dersId, DegerlendirmeBileseni bilesen);
    void Guncelle(DegerlendirmeBileseni bilesen);
    void Sil(int id);
}

public class BilesenDeposu : DepoTemeli, IBilesenDeposu
{
    public List<DegerlendirmeBileseni> DerseGoreListele(int dersId)
    {
        var bilesenler = new List<DegerlendirmeBileseni>();

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(
            "SELECT id, ad, agirlik FROM DegerlendirmeBilesenleri WHERE ders_id = @dersId ORDER BY id", baglanti);
        komut.Parameters.AddWithValue("@dersId", dersId);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            bilesenler.Add(new DegerlendirmeBileseni(
                okuyucu.GetString("ad"),
                okuyucu.GetDecimal("agirlik"),
                okuyucu.GetInt32("id")));
        }

        return bilesenler;
    }

    public int Ekle(int dersId, DegerlendirmeBileseni bilesen)
    {
        return Calistir(
            "INSERT INTO DegerlendirmeBilesenleri (ders_id, ad, agirlik) VALUES (@dersId, @ad, @agirlik)",
            ("@dersId", dersId), ("@ad", bilesen.Ad), ("@agirlik", bilesen.Agirlik));
    }

    public void Guncelle(DegerlendirmeBileseni bilesen)
    {
        Calistir(
            "UPDATE DegerlendirmeBilesenleri SET ad = @ad, agirlik = @agirlik WHERE id = @id",
            ("@ad", bilesen.Ad), ("@agirlik", bilesen.Agirlik), ("@id", bilesen.Id));
    }

    public void Sil(int id)
    {
        Calistir("DELETE FROM DegerlendirmeBilesenleri WHERE id = @id", ("@id", id));
    }
}