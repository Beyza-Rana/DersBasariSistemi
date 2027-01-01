using System.Globalization;
using DersBasari.BLL;
using DersBasari.Entities;

namespace DersBasari.UI;

public partial class NotForm : Form
{
    private readonly DersServisi _dersServisi = new();
    private readonly NotServisi _notServisi = new();
    private readonly SonucServisi _sonucServisi = new();
    private List<NotKaydi> _notlar = new();

    public NotForm()
    {
        InitializeComponent();
        Tema.Uygula(this);
    }

    private Ders? SeciliDers => cmbDersler.SelectedItem as Ders;
    private OgrenciSonucu? SeciliOgrenci => dgvOgrenciler.SelectedRows.Count > 0 ? dgvOgrenciler.SelectedRows[0].DataBoundItem as OgrenciSonucu : null;
    private NotSatiri? SeciliSatir => dgvNotlar.SelectedRows.Count > 0 ? dgvNotlar.SelectedRows[0].DataBoundItem as NotSatiri : null;

    private void NotForm_Load(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() => cmbDersler.DataSource = _dersServisi.Listele());
    }

    private void cmbDersler_SelectedIndexChanged(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() => VerileriYukle());
    }

    // Seçilen dersin öğrencilerini ve notlarını getirir, verilen öğrenciyi yeniden seçer.
    private void VerileriYukle(int ogrenciId = 0, int bilesenId = 0)
    {
        if (SeciliDers is not Ders ders)
        {
            return;
        }

        _notlar = _notServisi.DersinNotlari(ders.Id);
        dgvOgrenciler.DataSource = _sonucServisi.BasariListesi(ders.Id);
        lblDurum.Text = ders.Kesinlesti ? "Ders kesinleşti, notlar değiştirilemez." : "Ders açık, not girilebilir.";

        foreach (DataGridViewRow satir in dgvOgrenciler.Rows)
        {
            if (satir.DataBoundItem is OgrenciSonucu sonuc && sonuc.Ogrenci.Id == ogrenciId)
            {
                dgvOgrenciler.CurrentCell = satir.Cells[0];
            }
        }

        NotlariGoster(bilesenId);
    }

    // Seçili öğrencinin her bileşenini, notu olmasa da bir satırda gösterir.
    private void NotlariGoster(int bilesenId = 0)
    {
        var satirlar = new List<NotSatiri>();

        if (SeciliDers is Ders ders && SeciliOgrenci is OgrenciSonucu sonuc)
        {
            foreach (var bilesen in ders.Bilesenler)
            {
                var not = _notlar.FirstOrDefault(n => n.OgrenciId == sonuc.Ogrenci.Id && n.BilesenId == bilesen.Id);
                satirlar.Add(new NotSatiri(bilesen, not));
            }
        }

        lblOgrenci.Text = SeciliOgrenci?.AdSoyad ?? "Notlar";
        dgvNotlar.DataSource = satirlar;

        foreach (DataGridViewRow satir in dgvNotlar.Rows)
        {
            if (satir.DataBoundItem is NotSatiri notSatiri && notSatiri.BilesenId == bilesenId)
            {
                dgvNotlar.CurrentCell = satir.Cells[0];
            }
        }
    }

    private void dgvOgrenciler_SelectionChanged(object? sender, EventArgs e)
    {
        NotlariGoster();
    }

    private void dgvNotlar_SelectionChanged(object? sender, EventArgs e)
    {
        txtNot.Text = SeciliSatir?.Puan?.ToString("0.##") ?? "";
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            if (SeciliDers is not Ders ders || SeciliOgrenci is not OgrenciSonucu sonuc || SeciliSatir is not NotSatiri satir)
            {
                throw new IsKuraliHatasi("Önce ders, öğrenci ve bileşen seçin.");
            }

            if (!decimal.TryParse(txtNot.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out decimal puan))
            {
                throw new IsKuraliHatasi("Not sayı olmalıdır. Örnek: 75 veya 75,5");
            }

            _notServisi.Kaydet(ders.Id, sonuc.Ogrenci.Id, satir.BilesenId, puan);
            VerileriYukle(sonuc.Ogrenci.Id, satir.BilesenId);
        });
    }
}

// Not tablosundaki bir satır. Not girilmemişse Puan null olur.
public class NotSatiri
{
    public int BilesenId { get; }
    public string Bilesen { get; }
    public decimal Agirlik { get; }
    public decimal? Puan { get; }
    public string Not => Puan?.ToString("0.##") ?? "Girilmedi";

    public NotSatiri(DegerlendirmeBileseni bilesen, NotKaydi? not)
    {
        BilesenId = bilesen.Id;
        Bilesen = bilesen.Ad;
        Agirlik = bilesen.Agirlik;
        Puan = not?.Puan;
    }
}