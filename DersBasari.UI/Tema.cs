namespace DersBasari.UI;

// Bütün ekranların renklerini tek yerden belirler.
public static class Tema
{
    public static readonly Color Mor = Color.FromArgb(91, 62, 143);
    public static readonly Color AcikMor = Color.FromArgb(232, 222, 247);
    public static readonly Color Zemin = Color.FromArgb(246, 242, 252);
    public static readonly Color Pembe = Color.FromArgb(255, 214, 231);
    public static readonly Color KoyuPembe = Color.FromArgb(184, 50, 116);
    public static readonly Color Yazi = Color.FromArgb(46, 35, 66);

    public static void Uygula(Form form)
    {
        form.BackColor = Zemin;
        form.ForeColor = Yazi;
        Renklendir(form);
    }

    // Kartların içindeki parçalara da ulaşmak için kendini yeniden çağırır.
    private static void Renklendir(Control ust)
    {
        foreach (Control parca in ust.Controls)
        {
            if (parca is YuvarlakDugme dugme)
            {
                bool silme = dugme.Text == "Sil";
                dugme.BackColor = silme ? Pembe : Mor;
                dugme.ForeColor = silme ? KoyuPembe : Color.White;
            }
            else if (parca is DataGridView tablo)
            {
                TabloyuBoya(tablo);
            }

            Renklendir(parca);
        }
    }

    private static void TabloyuBoya(DataGridView tablo)
    {
        tablo.AutoGenerateColumns = false;
        tablo.BorderStyle = BorderStyle.None;
        tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tablo.GridColor = AcikMor;
        tablo.RowTemplate.Height = 36;
        tablo.EnableHeadersVisualStyles = false;
        tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        tablo.ColumnHeadersDefaultCellStyle.BackColor = AcikMor;
        tablo.ColumnHeadersDefaultCellStyle.ForeColor = Yazi;
        tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = AcikMor;
        tablo.DefaultCellStyle.SelectionBackColor = Pembe;
        tablo.DefaultCellStyle.SelectionForeColor = Yazi;
    }
}