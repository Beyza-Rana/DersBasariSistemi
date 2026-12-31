using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace DersBasari.UI;

// Köşeleri yuvarlak, istenirse solunda simge olan düğme.
public class YuvarlakDugme : Button
{
    private bool _fareUzerinde;

    [DefaultValue("")]
    public string Simge { get; set; } = "";

    protected override void OnMouseEnter(EventArgs e)
    {
        _fareUzerinde = true;
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _fareUzerinde = false;
        base.OnMouseLeave(e);
    }

    // Button sınıfının çizimi yerine kendi çizimimizi yapar.
    protected override void OnPaint(PaintEventArgs e)
    {
        var zemin = _fareUzerinde && Enabled ? ControlPaint.Light(BackColor, 0.3F) : BackColor;
        var yazi = Enabled ? ForeColor : Color.FromArgb(120, ForeColor);

        e.Graphics.Clear(Parent?.BackColor ?? BackColor);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using var firca = new SolidBrush(zemin);
        using var sekil = KartPanel.YuvarlakSekil(ClientRectangle, 12);
        e.Graphics.FillPath(firca, sekil);

        using var yaziFircasi = new SolidBrush(yazi);
        using var bicim = new StringFormat { LineAlignment = StringAlignment.Center };

        if (Simge == "")
        {
            bicim.Alignment = StringAlignment.Center;
            e.Graphics.DrawString(Text, Font, yaziFircasi, ClientRectangle, bicim);
            return;
        }

        using var simgeFontu = new Font("Segoe MDL2 Assets", 13F);
        e.Graphics.DrawString(Simge, simgeFontu, yaziFircasi, new RectangleF(12, 0, 36, Height), bicim);
        e.Graphics.DrawString(Text, Font, yaziFircasi, new RectangleF(50, 0, Width - 50, Height), bicim);
    }
}