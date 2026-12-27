# Proje Kapsamı

## Problem ve kullanıcı
Farklı ağırlıklara sahip vize, ödev ve final notlarını elle hesaplamak hataya açıktır.
Uygulamayı, dersinin notlarını girip dönem sonucunu kesinleştirmek isteyen
öğretim elemanı kullanır.

## Ekranlar
1. **Ders ve değerlendirme planı:** Ders, bileşenler ve yüzde ağırlıkları tanımlanır. Ağırlık toplamı gösterilir.
2. **Öğrenciler:** Öğrenci eklenir, aranır, güncellenir, pasife alınır ve derse kaydedilir.
3. **Not girişi:** Öğrenci ve bileşen seçilerek not girilir veya düzeltilir.
4. **Başarı listesi:** Ortalamalar ve eksik notlar listelenir, sonuç kesinleştirilir.

## İş kuralları
1. Not 0-100 aralığında olmalıdır. Örnek: 110 reddedilir.
2. Ağırlık toplamı %100 değilse sonuç kesinleşmez. Örnek: vize %40 ve final %50 ise işlem engellenir.
3. Girilmemiş not ile 0 puan farklıdır. 0 hesaba katılır, girilmemiş not eksik görünür.
4. Eksik notu olan ders kesinleştirilemez.
5. Bir öğrencinin aynı bileşen için tek not kaydı olur. Yeni değer mevcut kaydı günceller.
6. Bir öğrenci aynı derse iki kez kaydedilemez.
7. Kesinleşen dersin notları ve ağırlıkları değiştirilemez.

## Başlıca sınıflar
Ders, DegerlendirmeBileseni, Ogrenci, DersKaydi, NotKaydi, OrtalamaHesaplayici

## Veri tabloları
Dersler, DegerlendirmeBilesenleri, Ogrenciler, DersKayitlari, NotKayitlari

## Kapsam dışı
- Kullanıcı girişi ve yetkilendirme
- Harf notu hesaplama
- Üniversitenin öğrenci bilgi sistemine bağlanma
- Gerçek öğrenci verisi kullanma
