-- Ders Başarı ve Not Hesaplama Sistemi: tablolar
-- Boş bir MySQL 8.0 veri tabanında çalıştırılır.

CREATE TABLE Dersler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kod VARCHAR(20) NOT NULL UNIQUE,
    ad VARCHAR(100) NOT NULL,
    kesinlesti BOOLEAN NOT NULL DEFAULT FALSE
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE DegerlendirmeBilesenleri (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ders_id INT NOT NULL,
    ad VARCHAR(50) NOT NULL,
    agirlik DECIMAL(5,2) NOT NULL,
    UNIQUE (ders_id, ad),
    CHECK (agirlik > 0 AND agirlik <= 100),
    FOREIGN KEY (ders_id) REFERENCES Dersler(id)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE Ogrenciler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ogrenci_no VARCHAR(20) NOT NULL UNIQUE,
    ad VARCHAR(50) NOT NULL,
    soyad VARCHAR(50) NOT NULL,
    aktif BOOLEAN NOT NULL DEFAULT TRUE
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE DersKayitlari (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ders_id INT NOT NULL,
    ogrenci_id INT NOT NULL,
    UNIQUE (ders_id, ogrenci_id),
    FOREIGN KEY (ders_id) REFERENCES Dersler(id),
    FOREIGN KEY (ogrenci_id) REFERENCES Ogrenciler(id)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE NotKayitlari (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ogrenci_id INT NOT NULL,
    bilesen_id INT NOT NULL,
    puan DECIMAL(5,2) NOT NULL,
    UNIQUE (ogrenci_id, bilesen_id),
    CHECK (puan >= 0 AND puan <= 100),
    FOREIGN KEY (ogrenci_id) REFERENCES Ogrenciler(id),
    FOREIGN KEY (bilesen_id) REFERENCES DegerlendirmeBilesenleri(id)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;