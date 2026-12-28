namespace DersBasari.Entities;

// Hangi öğrencinin hangi derse kayıtlı olduğunu tutar.
public class DersKaydi
{
    public int Id { get; private set; }
    public int DersId { get; private set; }
    public int OgrenciId { get; private set; }

    public DersKaydi(int dersId, int ogrenciId, int id = 0)
    {
        Id = id;
        DersId = dersId;
        OgrenciId = ogrenciId;
    }
}