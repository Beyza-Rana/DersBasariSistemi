using System.Text.Json;
using MySqlConnector;

namespace DersBasari.DAL;

// Bağlantı bilgilerini koddan ayrı duran baglanti.json dosyasından okur.
public class BaglantiAyari
{
    public string Sunucu { get; set; } = "";
    public uint Port { get; set; }
    public string VeriTabani { get; set; } = "";
    public string Kullanici { get; set; } = "";
    public string Sifre { get; set; } = "";

    public static string BaglantiMetni()
    {
        string yol = Path.Combine(AppContext.BaseDirectory, "baglanti.json");

        if (!File.Exists(yol))
        {
            throw new FileNotFoundException("baglanti.json bulunamadı. baglanti.ornek.json dosyasını kopyalayıp doldurun.");
        }

        var ayar = JsonSerializer.Deserialize<BaglantiAyari>(File.ReadAllText(yol))!;

        // ConnectionReset = false: açık bağlantı yeniden kullanılırken sunucuya fazladan gidilmez.
        return new MySqlConnectionStringBuilder
        {
            Server = ayar.Sunucu,
            Port = ayar.Port,
            Database = ayar.VeriTabani,
            UserID = ayar.Kullanici,
            Password = ayar.Sifre,
            CharacterSet = "utf8mb4",
            ConnectionReset = false
        }.ConnectionString;
    }
}