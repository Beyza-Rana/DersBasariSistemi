namespace DersBasari.Entities;

// Bir öğrencinin bir bileşenden aldığı not.
public class NotKaydi
{
    public int Id { get; private set; }
    public int OgrenciId { get; private set; }
    public int BilesenId { get; private set; }
    public decimal Puan { get; private set; }

    public NotKaydi(int ogrenciId, int bilesenId, decimal puan, int id = 0)
    {
        Id = id;
        OgrenciId = ogrenciId;
        BilesenId = bilesenId;
        PuanDegistir(puan);
    }

    public void PuanDegistir(decimal yeniPuan)
    {
        if (yeniPuan < 0 || yeniPuan > 100)
        {
            throw new IsKuraliHatasi("Not 0 ile 100 arasında olmalıdır.");
        }

        Puan = yeniPuan;
    }
}