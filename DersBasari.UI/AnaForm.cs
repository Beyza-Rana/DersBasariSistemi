namespace DersBasari.UI;

public partial class AnaForm : Form
{
    private Form? _acikSayfa;

    public AnaForm()
    {
        InitializeComponent();
        Tema.Uygula(this);
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        btnDersler_Click(sender, e);
    }

    // Seçilen ekranı sağdaki alanda gösterir, öncekini kapatır.
    private void SayfaAc(YuvarlakDugme secilen, Func<Form> sayfaOlustur)
    {
        HataYonetimi.Calistir(() =>
        {
            var sayfa = sayfaOlustur();
            sayfa.TopLevel = false;
            sayfa.Dock = DockStyle.Fill;

            _acikSayfa?.Close();
            _acikSayfa = sayfa;
            pnlIcerik.Controls.Add(sayfa);
            MenuyuIsaretle(secilen);
            sayfa.Show();
        });
    }

    private void MenuyuIsaretle(YuvarlakDugme secilen)
    {
        foreach (var dugme in pnlMenu.Controls.OfType<YuvarlakDugme>())
        {
            dugme.BackColor = dugme == secilen ? Tema.Pembe : Tema.Mor;
            dugme.ForeColor = dugme == secilen ? Tema.Mor : Color.White;
        }
    }

    private void btnDersler_Click(object? sender, EventArgs e)
    {
        SayfaAc(btnDersler, () => new DersForm());
    }

    private void btnOgrenciler_Click(object? sender, EventArgs e)
    {
        SayfaAc(btnOgrenciler, () => new OgrenciForm());
    }

    private void btnNotlar_Click(object? sender, EventArgs e)
    {
        SayfaAc(btnNotlar, () => new NotForm());
    }

    private void btnSonuclar_Click(object? sender, EventArgs e)
    {
        SayfaAc(btnSonuclar, () => new SonucForm());
    }
}