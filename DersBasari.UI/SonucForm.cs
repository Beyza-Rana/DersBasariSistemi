using DersBasari.BLL;
using DersBasari.Entities;

namespace DersBasari.UI;

public partial class SonucForm : Form
{
    private readonly DersServisi _dersServisi = new();
    private readonly SonucServisi _sonucServisi = new();
    private List<OgrenciSonucu> _sonuclar = new();

    public SonucForm()
    {
        InitializeComponent();
        Tema.Uygula(this);
    }

    private Ders? SeciliDers => cmbDersler.SelectedItem as Ders;

    private void SonucForm_Load(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() => DersleriYukle());
    }

    // Ders listesini yeniler ve verilen dersi yeniden seçer.
    private void DersleriYukle(int seciliId = 0)
    {
        var dersler = _dersServisi.Listele();
        cmbDersler.DataSource = dersler;

        if (dersler.Any(d => d.Id == seciliId))
        {
            cmbDersler.SelectedItem = dersler.First(d => d.Id == seciliId);
        }
    }

    private void cmbDersler_SelectedIndexChanged(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(SonuclariYukle);
    }

    private void SonuclariYukle()
    {
        if (SeciliDers is not Ders ders)
        {
            return;
        }

        _sonuclar = _sonucServisi.BasariListesi(ders.Id);

        // Average, ortalaması null olan öğrencileri hesaba katmaz.
        decimal? sinifOrtalamasi = _sonuclar.Average(s => s.Ortalama);

        lblOgrenciSayisi.Text = _sonuclar.Count.ToString();
        lblSinifOrtalamasi.Text = sinifOrtalamasi?.ToString("0.##") ?? "-";
        lblEksikSayisi.Text = _sonuclar.Count(s => s.EksikNotlar != "").ToString();
        lblDurum.Text = DurumYazisi(ders);
        ListeyiGoster();
    }

    private static string DurumYazisi(Ders ders)
    {
        if (ders.Kesinlesti)
        {
            return "Ders kesinleşti. Notlar ve ağırlıklar değiştirilemez.";
        }

        if (ders.AgirlikToplami != 100)
        {
            return $"Ağırlık toplamı %{ders.AgirlikToplami:0.##}. Ortalama için %100 olmalıdır.";
        }

        return "Ders açık. Bütün notlar girilince kesinleştirilebilir.";
    }

    private void ListeyiGoster()
    {
        dgvSonuclar.DataSource = chkEksikler.Checked
            ? _sonuclar.Where(s => s.EksikNotlar != "").ToList()
            : _sonuclar;
    }

    private void chkEksikler_CheckedChanged(object? sender, EventArgs e)
    {
        ListeyiGoster();
    }

    private void btnKesinlestir_Click(object? sender, EventArgs e)
    {
        HataYonetimi.Calistir(() =>
        {
            if (SeciliDers is not Ders ders)
            {
                throw new IsKuraliHatasi("Önce bir ders seçin.");
            }

            var cevap = MessageBox.Show($"{ders.Ad} kesinleştirilsin mi? Bu işlem geri alınamaz.", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                _sonucServisi.Kesinlestir(ders.Id);
                DersleriYukle(ders.Id);
                MessageBox.Show($"{ders.Ad} kesinleşti. Notlar ve ağırlıklar artık değiştirilemez.", "Ders kesinleşti",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        });
    }
}