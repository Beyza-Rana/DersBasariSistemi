# Veri Modeli

```mermaid
erDiagram
    Dersler ||--o{ DegerlendirmeBilesenleri : icerir
    Dersler ||--o{ DersKayitlari : sahiptir
    Ogrenciler ||--o{ DersKayitlari : kaydolur
    Ogrenciler ||--o{ NotKayitlari : alir
    DegerlendirmeBilesenleri ||--o{ NotKayitlari : notlanir

    Dersler {
        int id PK
        varchar kod UK
        varchar ad
        boolean kesinlesti
    }
    DegerlendirmeBilesenleri {
        int id PK
        int ders_id FK
        varchar ad
        decimal agirlik
    }
    Ogrenciler {
        int id PK
        varchar ogrenci_no UK
        varchar ad
        varchar soyad
        boolean aktif
    }
    DersKayitlari {
        int id PK
        int ders_id FK
        int ogrenci_id FK
    }
    NotKayitlari {
        int id PK
        int ogrenci_id FK
        int bilesen_id FK
        decimal puan
    }
```

- Bir öğrenci aynı derse bir kez kaydedilir.
- Bir öğrencinin aynı bileşen için tek notu olur.
- Girilmemiş not için kayıt bulunmaz, 0 puan ise kayıt olarak saklanır.