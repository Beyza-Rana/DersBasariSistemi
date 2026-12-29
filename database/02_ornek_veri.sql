-- Kurgusal örnek veriler. 01_tablolar.sql çalıştırıldıktan sonra kullanılır.

INSERT INTO Dersler (id, kod, ad) VALUES
    (1, 'DRS101', 'Örnek Ders'),
    (2, 'DRS102', 'Ağırlığı Eksik Ders');

INSERT INTO DegerlendirmeBilesenleri (id, ders_id, ad, agirlik) VALUES
    (1, 1, 'Vize', 40),
    (2, 1, 'Final', 60),
    (3, 2, 'Vize', 40),
    (4, 2, 'Final', 50);

INSERT INTO Ogrenciler (id, ogrenci_no, ad, soyad) VALUES
    (1, '1001', 'Ayşe', 'Örnek'),
    (2, '1002', 'Mehmet', 'Deneme'),
    (3, '1003', 'Zeynep', 'Kurgu');

INSERT INTO DersKayitlari (ders_id, ogrenci_id) VALUES
    (1, 1), (1, 2), (1, 3), (2, 1);

-- 1001: ortalama 72, 1002: vize 0 puan, 1003: final notu eksik
INSERT INTO NotKayitlari (ogrenci_id, bilesen_id, puan) VALUES
    (1, 1, 60), (1, 2, 80),
    (2, 1, 0), (2, 2, 80),
    (3, 1, 70);