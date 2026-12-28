using DersBasari.Entities;

namespace DersBasari.BLL;

// Ağırlıklı ortalama yalnızca bu sınıfta hesaplanır.
public class OrtalamaHesaplayici
{
    public List<DegerlendirmeBileseni> EksikBilesenler(Ders ders, IEnumerable<NotKaydi> notlar)
    {
        return ders.Bilesenler
            .Where(b => !notlar.Any(n => n.BilesenId == b.Id))
            .ToList();
    }

    // Eksik not varsa ortalama hesaplanamaz, null döner.
    public decimal? Hesapla(Ders ders, IEnumerable<NotKaydi> notlar)
    {
        if (ders.AgirlikToplami != 100 || EksikBilesenler(ders, notlar).Count > 0)
        {
            return null;
        }

        decimal toplam = 0;

        foreach (var bilesen in ders.Bilesenler)
        {
            var not = notlar.First(n => n.BilesenId == bilesen.Id);
            toplam += not.Puan * bilesen.Agirlik / 100;
        }

        return toplam;
    }
}