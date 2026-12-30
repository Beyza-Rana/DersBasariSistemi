using DersBasari.DAL;
using DersBasari.Entities;

namespace DersBasari.BLL;

public class NotServisi
{
    private readonly INotDeposu _notDeposu = new NotDeposu();
    private readonly DersServisi _dersServisi = new();
    private readonly OgrenciServisi _ogrenciServisi = new();

    public List<NotKaydi> DersinNotlari(int dersId)
    {
        return _notDeposu.DerseGoreListele(dersId);
    }

    // Not yoksa ekler, varsa aynı kaydı günceller.
    public void Kaydet(int dersId, int ogrenciId, int bilesenId, decimal puan)
    {
        var ders = _dersServisi.Getir(dersId);
        ders.AcikOlmali();
        ders.BilesenBul(bilesenId);

        if (!_ogrenciServisi.DersinOgrencileri(dersId).Any(o => o.Id == ogrenciId))
        {
            throw new IsKuraliHatasi("Öğrenci bu derse kayıtlı değil.");
        }

        var mevcut = DersinNotlari(dersId)
            .FirstOrDefault(n => n.OgrenciId == ogrenciId && n.BilesenId == bilesenId);

        if (mevcut == null)
        {
            _notDeposu.Ekle(new NotKaydi(ogrenciId, bilesenId, puan));
        }
        else
        {
            mevcut.PuanDegistir(puan);
            _notDeposu.Guncelle(mevcut);
        }
    }
}