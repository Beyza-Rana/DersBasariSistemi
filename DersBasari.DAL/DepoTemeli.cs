using DersBasari.Entities;
using MySqlConnector;

namespace DersBasari.DAL;

// Bütün depoların ortak kullandığı veri tabanı işlemleri.
public abstract class DepoTemeli
{
    private readonly string _baglantiMetni = BaglantiAyari.BaglantiMetni();

    protected MySqlConnection BaglantiAc()
    {
        var baglanti = new MySqlConnection(_baglantiMetni);
        baglanti.Open();
        return baglanti;
    }

    // INSERT, UPDATE ve DELETE çalıştırır. Eklenen kaydın numarasını döndürür.
    protected int Calistir(string sql, params (string Ad, object Deger)[] parametreler)
    {
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(sql, baglanti);

        foreach (var (ad, deger) in parametreler)
        {
            komut.Parameters.AddWithValue(ad, deger);
        }

        try
        {
            komut.ExecuteNonQuery();
            return (int)komut.LastInsertedId;
        }
        catch (MySqlException hata) when (hata.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            throw new IsKuraliHatasi("Bu kayıt zaten var.");
        }
        catch (MySqlException hata) when (hata.ErrorCode == MySqlErrorCode.RowIsReferenced2)
        {
            throw new IsKuraliHatasi("Bu kayda bağlı başka kayıtlar olduğu için silinemez.");
        }
    }
}