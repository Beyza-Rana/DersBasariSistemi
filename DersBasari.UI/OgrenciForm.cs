using DersBasari.BLL;
using DersBasari.Entities;

namespace DersBasari.UI;

public partial class OgrenciForm : Form
{
    private readonly OgrenciServisi _ogrenciServisi = new();
    private readonly DersServisi _dersServisi = new();

    public OgrenciForm()
    {
        InitializeComponent();
        Tema.Uygula(this);
    }

    private Ogrenci? SeciliOgrenci => dgvOgrenciler.SelectedRows.Count > 0 ? dgvOgrenciler.SelectedRows[0].DataBoundItem as Ogrenci : null;

    private void OgrenciForm_Load(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            OgrencileriYukle();
            cmbDersler.DataSource = _dersServisi.Listele();
        });
    }

    // Aramaya uyan öğrencileri getirir ve verilen öğrenciyi yeniden seçer.
    private void OgrencileriYukle(int seciliId = 0)
    {
        dgvOgrenciler.DataSource = _ogrenciServisi.Listele(txtArama.Text.Trim());

        foreach (DataGridViewRow satir in dgvOgrenciler.Rows)
        {
            if (satir.DataBoundItem is Ogrenci ogrenci && ogrenci.Id == seciliId)
            {
                dgvOgrenciler.CurrentCell = satir.Cells[0];
            }
        }
    }

    private void KayitlilariYukle()
    {
        if (cmbDersler.SelectedItem is Ders ders)
        {
            dgvKayitlilar.DataSource = _ogrenciServisi.DersinOgrencileri(ders.Id);
        }
    }

    private void txtArama_TextChanged(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() => OgrencileriYukle());
    }

    private void cmbDersler_SelectedIndexChanged(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(KayitlilariYukle);
    }

    private void dgvOgrenciler_SelectionChanged(object? sender, EventArgs e)
    {
        var ogrenci = SeciliOgrenci;

        txtNo.Text = ogrenci?.OgrenciNo ?? "";
        txtAd.Text = ogrenci?.Ad ?? "";
        txtSoyad.Text = ogrenci?.Soyad ?? "";
        btnDurum.Text = ogrenci?.Aktif == false ? "Aktif yap" : "Pasife al";
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            int yeniId = _ogrenciServisi.Ekle(txtNo.Text, txtAd.Text, txtSoyad.Text);
            txtArama.Text = "";
            OgrencileriYukle(yeniId);
        });
    }

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            var ogrenci = SecimZorunlu();
            _ogrenciServisi.Guncelle(ogrenci, txtNo.Text, txtAd.Text, txtSoyad.Text);
            OgrencileriYukle(ogrenci.Id);
            KayitlilariYukle();
        });
    }

    private void btnDurum_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            var ogrenci = SecimZorunlu();
            _ogrenciServisi.DurumDegistir(ogrenci);
            OgrencileriYukle(ogrenci.Id);
        });
    }

    private void btnDerseKaydet_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            var ogrenci = SecimZorunlu();

            if (cmbDersler.SelectedItem is not Ders ders)
            {
                throw new IsKuraliHatasi("Önce bir ders seçin.");
            }

            _ogrenciServisi.DerseKaydet(ders.Id, ogrenci);
            KayitlilariYukle();
        });
    }

    private Ogrenci SecimZorunlu()
    {
        return SeciliOgrenci ?? throw new IsKuraliHatasi("Önce listeden bir öğrenci seçin.");
    }
}