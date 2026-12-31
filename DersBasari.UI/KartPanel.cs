using System.Drawing.Drawing2D;

namespace DersBasari.UI;

// Köşeleri yuvarlak beyaz kutu. Ekranlardaki bölümleri ayırır.
public class KartPanel : Panel
{
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? BackColor);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using var firca = new SolidBrush(BackColor);
        using var sekil = YuvarlakSekil(ClientRectangle, 18);
        e.Graphics.FillPath(firca, sekil);
    }

    public static GraphicsPath YuvarlakSekil(Rectangle alan, int yaricap)
    {
        int cap = yaricap * 2;
        int sag = alan.Right - cap - 1;
        int alt = alan.Bottom - cap - 1;

        var sekil = new GraphicsPath();
        sekil.AddArc(alan.Left, alan.Top, cap, cap, 180, 90);
        sekil.AddArc(sag, alan.Top, cap, cap, 270, 90);
        sekil.AddArc(sag, alt, cap, cap, 0, 90);
        sekil.AddArc(alan.Left, alt, cap, cap, 90, 90);
        sekil.CloseFigure();
        return sekil;
    }
}