using DersBasari.BLL;
using DersBasari.Entities;

namespace DersBasari.UI;

public partial class DersForm : Form
{
    private readonly DersServisi _dersServisi = new();

    public DersForm()
    {
        InitializeComponent();
        Tema.Uygula(this);
    }

    private Ders? SeciliDers => dgvDersler.SelectedRows.Count > 0 ? dgvDersler.SelectedRows[0].DataBoundItem as Ders : null;
    private DegerlendirmeBileseni? SeciliBilesen => dgvBilesenler.SelectedRows.Count > 0 ? dgvBilesenler.SelectedRows[0].DataBoundItem as DegerlendirmeBileseni : null;

    private void DersForm_Load(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() => DersleriYukle());
    }

    // Listeyi yeniler ve verilen dersi yeniden seçer.
    private void DersleriYukle(int seciliId = 0)
    {
        dgvDersler.DataSource = _dersServisi.Listele();

        foreach (DataGridViewRow satir in dgvDersler.Rows)
        {
            if (satir.DataBoundItem is Ders ders && ders.Id == seciliId)
            {
                dgvDersler.CurrentCell = satir.Cells[0];
            }
        }
    }

    private void dgvDersler_SelectionChanged(object? sender, EventArgs e)
    {
        var ders = SeciliDers;

        txtKod.Text = ders?.Kod ?? "";
        txtAd.Text = ders?.Ad ?? "";
        dgvBilesenler.DataSource = ders?.Bilesenler.ToList();

        decimal toplam = ders?.AgirlikToplami ?? 0;
        lblToplam.Text = $"Ağırlık toplamı: %{toplam:0.##}";
        lblToplam.ForeColor = toplam == 100 ? Color.SeaGreen : Tema.KoyuPembe;
    }

    private void dgvBilesenler_SelectionChanged(object? sender, EventArgs e)
    {
        txtBilesenAd.Text = SeciliBilesen?.Ad ?? "";
        nudAgirlik.Value = SeciliBilesen?.Agirlik ?? 0;
    }

    private void btnDersEkle_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            int yeniId = _dersServisi.Ekle(txtKod.Text, txtAd.Text);
            DersleriYukle(yeniId);
        });
    }

    private void btnDersGuncelle_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            var ders = SecimZorunlu(SeciliDers, "ders");
            _dersServisi.Guncelle(ders.Id, txtKod.Text, txtAd.Text);
            DersleriYukle(ders.Id);
        });
    }

    private void btnDersSil_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            var ders = SecimZorunlu(SeciliDers, "ders");

            if (Onayla($"{ders.Ad} silinsin mi?"))
            {
                _dersServisi.Sil(ders.Id);
                DersleriYukle();
            }
        });
    }

    private void btnBilesenEkle_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            var ders = SecimZorunlu(SeciliDers, "ders");
            _dersServisi.BilesenEkle(ders.Id, txtBilesenAd.Text, nudAgirlik.Value);
            DersleriYukle(ders.Id);
        });
    }

    private void btnBilesenGuncelle_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            var ders = SecimZorunlu(SeciliDers, "ders");
            var bilesen = SecimZorunlu(SeciliBilesen, "bileşen");
            _dersServisi.BilesenGuncelle(ders.Id, bilesen.Id, txtBilesenAd.Text, nudAgirlik.Value);
            DersleriYukle(ders.Id);
        });
    }

    private void btnBilesenSil_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            var ders = SecimZorunlu(SeciliDers, "ders");
            var bilesen = SecimZorunlu(SeciliBilesen, "bileşen");

            if (Onayla($"{bilesen.Ad} silinsin mi?"))
            {
                _dersServisi.BilesenSil(ders.Id, bilesen.Id);
                DersleriYukle(ders.Id);
            }
        });
    }

    private static T SecimZorunlu<T>(T? secim, string ad) where T : class
    {
        return secim ?? throw new IsKuraliHatasi($"Önce listeden bir {ad} seçin.");
    }

    private static bool Onayla(string soru)
    {
        return MessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}