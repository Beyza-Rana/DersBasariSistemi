# Sınıf Şeması

```mermaid
classDiagram
    class Ders {
        +int Id
        +string Kod
        +string Ad
        +bool Kesinlesti
        +decimal AgirlikToplami
        +BilesenEkle(bilesen)
        +Kesinlestir()
    }
    class DegerlendirmeBileseni {
        +int Id
        +string Ad
        +decimal Agirlik
        +Guncelle(ad, agirlik)
    }
    class Ogrenci {
        +int Id
        +string OgrenciNo
        +string AdSoyad
        +bool Aktif
        +Guncelle(ogrenciNo, ad, soyad)
        +PasifeAl()
    }
    class DersKaydi {
        +int Id
        +int DersId
        +int OgrenciId
    }
    class NotKaydi {
        +int Id
        +int OgrenciId
        +int BilesenId
        +decimal Puan
        +PuanDegistir(yeniPuan)
    }
    class IsKuraliHatasi

    Ders "1" *-- "0..*" DegerlendirmeBileseni
    Ders "1" --> "0..*" DersKaydi
    Ogrenci "1" --> "0..*" DersKaydi
    Ogrenci "1" --> "0..*" NotKaydi
    DegerlendirmeBileseni "1" --> "0..*" NotKaydi
    Exception <|-- IsKuraliHatasi
```

- Bir dersin birden çok bileşeni olabilir.
- DersKaydi, öğrenci ile dersi bağlar.
- NotKaydi, öğrenci ile bileşeni bağlar.
- IsKuraliHatasi, Exception sınıfından türer.