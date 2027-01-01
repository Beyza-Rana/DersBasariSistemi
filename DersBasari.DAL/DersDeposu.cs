using DersBasari.Entities;
using MySqlConnector;

namespace DersBasari.DAL;

public interface IDersDeposu
{
    List<Ders> Listele();
    Ders? Getir(int id);
    int Ekle(Ders ders);
    void Guncelle(Ders ders);
    void Sil(int id);
}

public class DersDeposu : DepoTemeli, IDersDeposu
{
    private readonly IBilesenDeposu _bilesenDeposu = new BilesenDeposu();

    public List<Ders> Listele()
    {
        var dersler = new List<Ders>();

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand("SELECT id, kod, ad, kesinlesti FROM Dersler ORDER BY kod", baglanti);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            int id = okuyucu.GetInt32("id");

            dersler.Add(new Ders(
                okuyucu.GetString("kod"),
                okuyucu.GetString("ad"),
                id,
                okuyucu.GetBoolean("kesinlesti"),
                _bilesenDeposu.DerseGoreListele(id)));
        }

        return dersler;
    }

    public Ders? Getir(int id)
    {
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand("SELECT kod, ad, kesinlesti FROM Dersler WHERE id = @id", baglanti);
        komut.Parameters.AddWithValue("@id", id);
        using var okuyucu = komut.ExecuteReader();

        if (!okuyucu.Read())
        {
            return null;
        }

        return new Ders(
            okuyucu.GetString("kod"),
            okuyucu.GetString("ad"),
            id,
            okuyucu.GetBoolean("kesinlesti"),
            _bilesenDeposu.DerseGoreListele(id));
    }

    public int Ekle(Ders ders)
    {
        return Calistir(
            "INSERT INTO Dersler (kod, ad) VALUES (@kod, @ad)",
            ("@kod", ders.Kod), ("@ad", ders.Ad));
    }

    public void Guncelle(Ders ders)
    {
        Calistir(
            "UPDATE Dersler SET kod = @kod, ad = @ad, kesinlesti = @kesinlesti WHERE id = @id",
            ("@kod", ders.Kod), ("@ad", ders.Ad), ("@kesinlesti", ders.Kesinlesti), ("@id", ders.Id));
    }

    public void Sil(int id)
    {
        Calistir("DELETE FROM Dersler WHERE id = @id", ("@id", id));
    }
}