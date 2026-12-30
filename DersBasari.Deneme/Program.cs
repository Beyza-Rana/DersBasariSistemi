using DersBasari.BLL;
using DersBasari.DAL;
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

Console.WriteLine("--- Ağırlıklı ortalama ---");
var hesaplayici = new OrtalamaHesaplayici();
var vizeNotu = new NotKaydi(1, 1, 60);
var finalNotu = new NotKaydi(1, 2, 80);
var sifirVize = new NotKaydi(1, 1, 0);

EsitOlmali("Vize 60, final 80 ortalaması", 72, hesaplayici.Hesapla(ders, [vizeNotu, finalNotu]));
EsitOlmali("Vize 0, final 80 ortalaması", 48, hesaplayici.Hesapla(ders, [sifirVize, finalNotu]));
EsitOlmali("Final girilmemişken ortalama", null, hesaplayici.Hesapla(ders, [vizeNotu]));

var eksikler = hesaplayici.EksikBilesenler(ders, [vizeNotu]);
Console.WriteLine($"Eksik notlar: {string.Join(", ", eksikler.Select(b => b.Ad))}");
Console.WriteLine("--- Veri tabanı ---");
var dersDeposu = new DersDeposu();
var ogrenciDeposu = new OgrenciDeposu();

foreach (var kayitliDers in dersDeposu.Listele())
{
    Console.WriteLine($"{kayitliDers.Kod}  {kayitliDers.Ad}  ağırlık toplamı: %{kayitliDers.AgirlikToplami:0.##}");
}

foreach (var ogrenci in ogrenciDeposu.Listele("ze"))
{
    Console.WriteLine($"'ze' araması: {ogrenci.OgrenciNo}  {ogrenci.AdSoyad}");
}

Reddedilmeli("Var olan ders kodunu tekrar ekleme", () => dersDeposu.Ekle(new Ders("DRS101", "Tekrar")));
Reddedilmeli("Bileşeni olan dersi silme", () => dersDeposu.Sil(1));

int yeniId = dersDeposu.Ekle(new Ders("GECICI", "Geçici Ders"));
EsitOlmali("Eklenen geçici ders bulundu", 1, dersDeposu.Listele().Count(d => d.Id == yeniId));
dersDeposu.Sil(yeniId);
EsitOlmali("Silinen geçici ders kalmadı", 0, dersDeposu.Listele().Count(d => d.Id == yeniId));

Console.WriteLine("--- Servisler ---");
var dersServisi = new DersServisi();
var notServisi = new NotServisi();
var ogrenciServisi = new OgrenciServisi();
var ayse = ogrenciServisi.Listele("1001").First();

Reddedilmeli("Servisten 110 puan girme", () => notServisi.Kaydet(1, 1, 1, 110));
Reddedilmeli("Derse kayıtlı olmayan öğrenciye not girme", () => notServisi.Kaydet(2, 2, 3, 50));
Reddedilmeli("Pasif öğrenciyi derse kaydetme", () => ogrenciServisi.DerseKaydet(2, new Ogrenci("1002", "Mehmet", "Deneme", 2, aktif: false)));
Reddedilmeli("Aynı öğrenciyi derse tekrar kaydetme", () => ogrenciServisi.DerseKaydet(1, ayse));
Reddedilmeli("Ağırlığı %40'tan %50'ye çıkarma (toplam %110)", () => dersServisi.BilesenGuncelle(1, 1, "Vize", 50));

int oncekiSayi = notServisi.DersinNotlari(1).Count;
notServisi.Kaydet(1, 1, 1, 65);
EsitOlmali("Düzeltilen not", 65, notServisi.DersinNotlari(1).First(n => n.OgrenciId == 1 && n.BilesenId == 1).Puan);
notServisi.Kaydet(1, 1, 1, 60);
EsitOlmali("Düzeltmeden sonra not sayısı değişmedi", oncekiSayi, notServisi.DersinNotlari(1).Count);


Console.WriteLine("--- Sonuç ---");
var sonucServisi = new SonucServisi();

foreach (var sonuc in sonucServisi.BasariListesi(1))
{
    string ortalama = sonuc.Ortalama.HasValue ? sonuc.Ortalama.Value.ToString("0.##") : $"Eksik: {sonuc.EksikNotlar}";
    Console.WriteLine($"{sonuc.Ogrenci.AdSoyad}  {ortalama}");
}

Reddedilmeli("Eksik not varken kesinleştirme", () => sonucServisi.Kesinlestir(1));
Reddedilmeli("Ağırlık %90 iken kesinleştirme", () => sonucServisi.Kesinlestir(2));

ders.Kesinlestir();
Reddedilmeli("Kesinleşen derse bileşen ekleme", () => ders.BilesenEkle(new DegerlendirmeBileseni("Ödev", 10)));


void EsitOlmali(string ad, decimal? beklenen, decimal? sonuc)
{
    string durum = beklenen == sonuc ? "GEÇTİ" : "KALDI";
    string yazi = sonuc.HasValue ? sonuc.Value.ToString("0.##") : "hesaplanamaz";
    Console.WriteLine($"{durum}  {ad}: {yazi}");
}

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