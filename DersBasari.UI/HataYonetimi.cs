using System.Data.Common;
using DersBasari.Entities;

namespace DersBasari.UI;

// İşlemi çalıştırır. Hata çıkarsa programı kapatmadan uyarı gösterir.
public static class HataYonetimi
{
    public static void Calistir(Action islem)
    {
        try
        {
            islem();
        }
        catch (IsKuraliHatasi hata)
        {
            MessageBox.Show(hata.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (DbException)
        {
            MessageBox.Show("Veri tabanı işlemi tamamlanamadı. VPN bağlantınızı kontrol edip tekrar deneyin.",
                "Bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (FileNotFoundException hata)
        {
            MessageBox.Show(hata.Message, "Ayar dosyası eksik", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}