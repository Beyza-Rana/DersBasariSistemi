using DersBasari.Entities;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("--- Not kuralı ---");
KabulEdilmeli("0 puan", () => new NotKaydi(1, 1, 0));
KabulEdilmeli("100 puan", () => new NotKaydi(1, 1, 100));
Reddedilmeli("-1 puan", () => new NotKaydi(1, 1, -1));
Reddedilmeli("110 puan", () => new NotKaydi(1, 1, 110));

Console.WriteLine("--- Ağırlık kuralı ---");
Reddedilmeli("%0 ağırlık", () => new DegerlendirmeBileseni("Vize", 0));
Reddedilmeli("%-5 ağırlık", () => new DegerlendirmeBileseni("Vize", -5));
Reddedilmeli("%101 ağırlık", () => new DegerlendirmeBileseni("Vize", 101));

var ders = new Ders("DRS101", "Örnek Ders");
KabulEdilmeli("%40 vize ekleme", () => ders.BilesenEkle(new DegerlendirmeBileseni("Vize", 40, 1)));
Reddedilmeli("Toplam %40 iken kesinleştirme", () => ders.Kesinlestir());
Reddedilmeli("%70 final ekleme (toplam %110)", () => ders.BilesenEkle(new DegerlendirmeBileseni("Final", 70, 2)));
KabulEdilmeli("%60 final ekleme (toplam %100)", () => ders.BilesenEkle(new DegerlendirmeBileseni("Final", 60, 2)));

void KabulEdilmeli(string ad, Action islem)
{
    try
    {
        islem();
        Console.WriteLine($"GEÇTİ  {ad} kabul edildi");
    }
    catch (IsKuraliHatasi hata)
    {
        Console.WriteLine($"KALDI  {ad} reddedildi: {hata.Message}");
    }
}

void Reddedilmeli(string ad, Action islem)
{
    try
    {
        islem();
        Console.WriteLine($"KALDI  {ad} kabul edildi");
    }
    catch (IsKuraliHatasi hata)
    {
        Console.WriteLine($"GEÇTİ  {ad} reddedildi: {hata.Message}");
    }
}