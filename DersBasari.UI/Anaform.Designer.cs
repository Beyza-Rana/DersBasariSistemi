namespace DersBasari.UI;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlMenu = new Panel();
        lblBaslik = new Label();
        btnDersler = new YuvarlakDugme();
        btnOgrenciler = new YuvarlakDugme();
        btnNotlar = new YuvarlakDugme();
        btnSonuclar = new YuvarlakDugme();
        pnlIcerik = new Panel();
        pnlMenu.SuspendLayout();
        pnlIcerik.SuspendLayout();
        SuspendLayout();
        // 
        // pnlMenu
        // 
        pnlMenu.Controls.Add(btnSonuclar);
        pnlMenu.Controls.Add(btnNotlar);
        pnlMenu.Controls.Add(btnOgrenciler);
        pnlMenu.Controls.Add(btnDersler);
        pnlMenu.Controls.Add(lblBaslik);
        pnlMenu.Location = new Point(0, 0);
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Size = new Size(232, 680);
        pnlMenu.TabIndex = 0;
        pnlMenu.BackColor = Color.FromArgb(91, 62, 143);
        // 
        // lblBaslik
        // 
        lblBaslik.AutoSize = true;
        lblBaslik.Location = new Point(20, 28);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(140, 60);
        lblBaslik.TabIndex = 1;
        lblBaslik.Text = "Ders Başarı\r\nSistemi";
        lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.White;
        // 
        // btnDersler
        // 
        btnDersler.Location = new Point(14, 125);
        btnDersler.Name = "btnDersler";
        btnDersler.Size = new Size(204, 50);
        btnDersler.TabIndex = 2;
        btnDersler.Simge = "\uE8F1";
        btnDersler.Text = "Dersler";
        btnDersler.Click += btnDersler_Click;
        // 
        // btnOgrenciler
        // 
        btnOgrenciler.Location = new Point(14, 185);
        btnOgrenciler.Name = "btnOgrenciler";
        btnOgrenciler.Size = new Size(204, 50);
        btnOgrenciler.TabIndex = 3;
        btnOgrenciler.Simge = "\uE716";
        btnOgrenciler.Enabled = false;
        btnOgrenciler.Text = "Öğrenciler";
        btnOgrenciler.Click += btnOgrenciler_Click;
        // 
        // btnNotlar
        // 
        btnNotlar.Location = new Point(14, 245);
        btnNotlar.Name = "btnNotlar";
        btnNotlar.Size = new Size(204, 50);
        btnNotlar.TabIndex = 4;
        btnNotlar.Simge = "\uE70F";
        btnNotlar.Enabled = false;
        btnNotlar.Text = "Not Girişi";
        btnNotlar.Click += btnNotlar_Click;
        // 
        // btnSonuclar
        // 
        btnSonuclar.Location = new Point(14, 305);
        btnSonuclar.Name = "btnSonuclar";
        btnSonuclar.Size = new Size(204, 50);
        btnSonuclar.TabIndex = 5;
        btnSonuclar.Simge = "\uE9D2";
        btnSonuclar.Enabled = false;
        btnSonuclar.Text = "Başarı Listesi";
        btnSonuclar.Click += btnSonuclar_Click;
        // 
        // pnlIcerik
        // 
        pnlIcerik.Location = new Point(232, 0);
        pnlIcerik.Name = "pnlIcerik";
        pnlIcerik.Size = new Size(1068, 680);
        pnlIcerik.TabIndex = 6;
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1300, 680);
        Controls.Add(pnlIcerik);
        Controls.Add(pnlMenu);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ders Başarı ve Not Hesaplama Sistemi";
        Load += AnaForm_Load;
        pnlMenu.ResumeLayout(false);
        pnlMenu.PerformLayout();
        pnlIcerik.ResumeLayout(false);
        pnlIcerik.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlMenu;
    private Label lblBaslik;
    private YuvarlakDugme btnDersler;
    private YuvarlakDugme btnOgrenciler;
    private YuvarlakDugme btnNotlar;
    private YuvarlakDugme btnSonuclar;
    private Panel pnlIcerik;
}
