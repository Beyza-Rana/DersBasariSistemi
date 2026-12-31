namespace DersBasari.UI;

partial class DersForm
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
        lblSayfa = new Label();
        pnlDersler = new KartPanel();
        lblDersler = new Label();
        dgvDersler = new DataGridView();
        colKod = new DataGridViewTextBoxColumn();
        colAd = new DataGridViewTextBoxColumn();
        colKesinlesti = new DataGridViewCheckBoxColumn();
        lblKod = new Label();
        txtKod = new TextBox();
        lblAd = new Label();
        txtAd = new TextBox();
        btnDersEkle = new YuvarlakDugme();
        btnDersGuncelle = new YuvarlakDugme();
        btnDersSil = new YuvarlakDugme();
        pnlBilesenler = new KartPanel();
        lblBilesenler = new Label();
        dgvBilesenler = new DataGridView();
        colBilesenAd = new DataGridViewTextBoxColumn();
        colAgirlik = new DataGridViewTextBoxColumn();
        lblToplam = new Label();
        lblBilesenAd = new Label();
        txtBilesenAd = new TextBox();
        lblAgirlik = new Label();
        nudAgirlik = new NumericUpDown();
        btnBilesenEkle = new YuvarlakDugme();
        btnBilesenGuncelle = new YuvarlakDugme();
        btnBilesenSil = new YuvarlakDugme();
        ((System.ComponentModel.ISupportInitialize)dgvDersler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvBilesenler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudAgirlik).BeginInit();
        pnlDersler.SuspendLayout();
        pnlBilesenler.SuspendLayout();
        SuspendLayout();
        // 
        // lblSayfa
        // 
        lblSayfa.AutoSize = true;
        lblSayfa.Location = new Point(24, 20);
        lblSayfa.Name = "lblSayfa";
        lblSayfa.Size = new Size(420, 38);
        lblSayfa.TabIndex = 0;
        lblSayfa.Text = "Dersler ve Değerlendirme Planı";
        lblSayfa.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        // 
        // pnlDersler
        // 
        pnlDersler.Controls.Add(btnDersSil);
        pnlDersler.Controls.Add(btnDersGuncelle);
        pnlDersler.Controls.Add(btnDersEkle);
        pnlDersler.Controls.Add(txtAd);
        pnlDersler.Controls.Add(lblAd);
        pnlDersler.Controls.Add(txtKod);
        pnlDersler.Controls.Add(lblKod);
        pnlDersler.Controls.Add(dgvDersler);
        pnlDersler.Controls.Add(lblDersler);
        pnlDersler.Location = new Point(24, 76);
        pnlDersler.Name = "pnlDersler";
        pnlDersler.Size = new Size(520, 580);
        pnlDersler.TabIndex = 1;
        pnlDersler.BackColor = Color.White;
        // 
        // lblDersler
        // 
        lblDersler.AutoSize = true;
        lblDersler.Location = new Point(20, 16);
        lblDersler.Name = "lblDersler";
        lblDersler.Size = new Size(200, 28);
        lblDersler.TabIndex = 2;
        lblDersler.Text = "Dersler";
        lblDersler.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        // 
        // dgvDersler
        // 
        dgvDersler.AllowUserToAddRows = false;
        dgvDersler.AllowUserToDeleteRows = false;
        dgvDersler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDersler.BackgroundColor = SystemColors.Window;
        dgvDersler.ColumnHeadersHeight = 32;
        dgvDersler.Columns.AddRange(new DataGridViewColumn[] { colKod, colAd, colKesinlesti });
        dgvDersler.Location = new Point(20, 52);
        dgvDersler.MultiSelect = false;
        dgvDersler.Name = "dgvDersler";
        dgvDersler.ReadOnly = true;
        dgvDersler.RowHeadersVisible = false;
        dgvDersler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDersler.Size = new Size(480, 340);
        dgvDersler.TabIndex = 3;
        dgvDersler.SelectionChanged += dgvDersler_SelectionChanged;
        // 
        // lblKod
        // 
        lblKod.AutoSize = true;
        lblKod.Location = new Point(20, 417);
        lblKod.Name = "lblKod";
        lblKod.Size = new Size(80, 20);
        lblKod.TabIndex = 4;
        lblKod.Text = "Ders kodu";
        // 
        // txtKod
        // 
        txtKod.Location = new Point(130, 414);
        txtKod.Name = "txtKod";
        txtKod.Size = new Size(370, 27);
        txtKod.TabIndex = 5;
        txtKod.BorderStyle = BorderStyle.FixedSingle;
        // 
        // lblAd
        // 
        lblAd.AutoSize = true;
        lblAd.Location = new Point(20, 459);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(80, 20);
        lblAd.TabIndex = 6;
        lblAd.Text = "Ders adı";
        // 
        // txtAd
        // 
        txtAd.Location = new Point(130, 456);
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(370, 27);
        txtAd.TabIndex = 7;
        txtAd.BorderStyle = BorderStyle.FixedSingle;
        // 
        // btnDersEkle
        // 
        btnDersEkle.Location = new Point(130, 512);
        btnDersEkle.Name = "btnDersEkle";
        btnDersEkle.Size = new Size(114, 40);
        btnDersEkle.TabIndex = 8;
        btnDersEkle.Text = "Ekle";
        btnDersEkle.Click += btnDersEkle_Click;
        // 
        // btnDersGuncelle
        // 
        btnDersGuncelle.Location = new Point(258, 512);
        btnDersGuncelle.Name = "btnDersGuncelle";
        btnDersGuncelle.Size = new Size(114, 40);
        btnDersGuncelle.TabIndex = 9;
        btnDersGuncelle.Text = "Güncelle";
        btnDersGuncelle.Click += btnDersGuncelle_Click;
        // 
        // btnDersSil
        // 
        btnDersSil.Location = new Point(386, 512);
        btnDersSil.Name = "btnDersSil";
        btnDersSil.Size = new Size(114, 40);
        btnDersSil.TabIndex = 10;
        btnDersSil.Text = "Sil";
        btnDersSil.Click += btnDersSil_Click;
        // 
        // pnlBilesenler
        // 
        pnlBilesenler.Controls.Add(btnBilesenSil);
        pnlBilesenler.Controls.Add(btnBilesenGuncelle);
        pnlBilesenler.Controls.Add(btnBilesenEkle);
        pnlBilesenler.Controls.Add(nudAgirlik);
        pnlBilesenler.Controls.Add(lblAgirlik);
        pnlBilesenler.Controls.Add(txtBilesenAd);
        pnlBilesenler.Controls.Add(lblBilesenAd);
        pnlBilesenler.Controls.Add(lblToplam);
        pnlBilesenler.Controls.Add(dgvBilesenler);
        pnlBilesenler.Controls.Add(lblBilesenler);
        pnlBilesenler.Location = new Point(564, 76);
        pnlBilesenler.Name = "pnlBilesenler";
        pnlBilesenler.Size = new Size(480, 580);
        pnlBilesenler.TabIndex = 11;
        pnlBilesenler.BackColor = Color.White;
        // 
        // lblBilesenler
        // 
        lblBilesenler.AutoSize = true;
        lblBilesenler.Location = new Point(20, 16);
        lblBilesenler.Name = "lblBilesenler";
        lblBilesenler.Size = new Size(200, 28);
        lblBilesenler.TabIndex = 12;
        lblBilesenler.Text = "Değerlendirme planı";
        lblBilesenler.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        // 
        // dgvBilesenler
        // 
        dgvBilesenler.AllowUserToAddRows = false;
        dgvBilesenler.AllowUserToDeleteRows = false;
        dgvBilesenler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBilesenler.BackgroundColor = SystemColors.Window;
        dgvBilesenler.ColumnHeadersHeight = 32;
        dgvBilesenler.Columns.AddRange(new DataGridViewColumn[] { colBilesenAd, colAgirlik });
        dgvBilesenler.Location = new Point(20, 52);
        dgvBilesenler.MultiSelect = false;
        dgvBilesenler.Name = "dgvBilesenler";
        dgvBilesenler.ReadOnly = true;
        dgvBilesenler.RowHeadersVisible = false;
        dgvBilesenler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBilesenler.Size = new Size(440, 290);
        dgvBilesenler.TabIndex = 13;
        dgvBilesenler.SelectionChanged += dgvBilesenler_SelectionChanged;
        // 
        // lblToplam
        // 
        lblToplam.AutoSize = true;
        lblToplam.Location = new Point(20, 358);
        lblToplam.Name = "lblToplam";
        lblToplam.Size = new Size(170, 25);
        lblToplam.TabIndex = 14;
        lblToplam.Text = "Ağırlık toplamı: %0";
        lblToplam.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        // 
        // lblBilesenAd
        // 
        lblBilesenAd.AutoSize = true;
        lblBilesenAd.Location = new Point(20, 417);
        lblBilesenAd.Name = "lblBilesenAd";
        lblBilesenAd.Size = new Size(80, 20);
        lblBilesenAd.TabIndex = 15;
        lblBilesenAd.Text = "Bileşen adı";
        // 
        // txtBilesenAd
        // 
        txtBilesenAd.Location = new Point(130, 414);
        txtBilesenAd.Name = "txtBilesenAd";
        txtBilesenAd.Size = new Size(330, 27);
        txtBilesenAd.TabIndex = 16;
        txtBilesenAd.BorderStyle = BorderStyle.FixedSingle;
        // 
        // lblAgirlik
        // 
        lblAgirlik.AutoSize = true;
        lblAgirlik.Location = new Point(20, 459);
        lblAgirlik.Name = "lblAgirlik";
        lblAgirlik.Size = new Size(80, 20);
        lblAgirlik.TabIndex = 17;
        lblAgirlik.Text = "Ağırlık (%)";
        // 
        // nudAgirlik
        // 
        nudAgirlik.Location = new Point(130, 456);
        nudAgirlik.Name = "nudAgirlik";
        nudAgirlik.Size = new Size(120, 27);
        nudAgirlik.TabIndex = 18;
        nudAgirlik.DecimalPlaces = 2;
        // 
        // btnBilesenEkle
        // 
        btnBilesenEkle.Location = new Point(130, 512);
        btnBilesenEkle.Name = "btnBilesenEkle";
        btnBilesenEkle.Size = new Size(102, 40);
        btnBilesenEkle.TabIndex = 19;
        btnBilesenEkle.Text = "Ekle";
        btnBilesenEkle.Click += btnBilesenEkle_Click;
        // 
        // btnBilesenGuncelle
        // 
        btnBilesenGuncelle.Location = new Point(244, 512);
        btnBilesenGuncelle.Name = "btnBilesenGuncelle";
        btnBilesenGuncelle.Size = new Size(102, 40);
        btnBilesenGuncelle.TabIndex = 20;
        btnBilesenGuncelle.Text = "Güncelle";
        btnBilesenGuncelle.Click += btnBilesenGuncelle_Click;
        // 
        // btnBilesenSil
        // 
        btnBilesenSil.Location = new Point(358, 512);
        btnBilesenSil.Name = "btnBilesenSil";
        btnBilesenSil.Size = new Size(102, 40);
        btnBilesenSil.TabIndex = 21;
        btnBilesenSil.Text = "Sil";
        btnBilesenSil.Click += btnBilesenSil_Click;
        // 
        // colKod
        // 
        colKod.DataPropertyName = "Kod";
        colKod.FillWeight = 60F;
        colKod.HeaderText = "Kod";
        colKod.ReadOnly = true;
        colKod.Name = "colKod";
        // 
        // colAd
        // 
        colAd.DataPropertyName = "Ad";
        colAd.FillWeight = 140F;
        colAd.HeaderText = "Ders adı";
        colAd.ReadOnly = true;
        colAd.Name = "colAd";
        // 
        // colKesinlesti
        // 
        colKesinlesti.DataPropertyName = "Kesinlesti";
        colKesinlesti.FillWeight = 65F;
        colKesinlesti.HeaderText = "Kesinleşti";
        colKesinlesti.ReadOnly = true;
        colKesinlesti.Name = "colKesinlesti";
        // 
        // colBilesenAd
        // 
        colBilesenAd.DataPropertyName = "Ad";
        colBilesenAd.FillWeight = 140F;
        colBilesenAd.HeaderText = "Bileşen";
        colBilesenAd.ReadOnly = true;
        colBilesenAd.Name = "colBilesenAd";
        // 
        // colAgirlik
        // 
        colAgirlik.DataPropertyName = "Agirlik";
        colAgirlik.DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" };
        colAgirlik.FillWeight = 80F;
        colAgirlik.HeaderText = "Ağırlık (%)";
        colAgirlik.ReadOnly = true;
        colAgirlik.Name = "colAgirlik";
        // 
        // DersForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1068, 680);
        Controls.Add(pnlBilesenler);
        Controls.Add(pnlDersler);
        Controls.Add(lblSayfa);
        FormBorderStyle = FormBorderStyle.None;
        Name = "DersForm";
        Text = "Dersler";
        Load += DersForm_Load;
        pnlDersler.ResumeLayout(false);
        pnlDersler.PerformLayout();
        pnlBilesenler.ResumeLayout(false);
        pnlBilesenler.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDersler).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvBilesenler).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudAgirlik).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblSayfa;
    private KartPanel pnlDersler;
    private Label lblDersler;
    private DataGridView dgvDersler;
    private DataGridViewTextBoxColumn colKod;
    private DataGridViewTextBoxColumn colAd;
    private DataGridViewCheckBoxColumn colKesinlesti;
    private Label lblKod;
    private TextBox txtKod;
    private Label lblAd;
    private TextBox txtAd;
    private YuvarlakDugme btnDersEkle;
    private YuvarlakDugme btnDersGuncelle;
    private YuvarlakDugme btnDersSil;
    private KartPanel pnlBilesenler;
    private Label lblBilesenler;
    private DataGridView dgvBilesenler;
    private DataGridViewTextBoxColumn colBilesenAd;
    private DataGridViewTextBoxColumn colAgirlik;
    private Label lblToplam;
    private Label lblBilesenAd;
    private TextBox txtBilesenAd;
    private Label lblAgirlik;
    private NumericUpDown nudAgirlik;
    private YuvarlakDugme btnBilesenEkle;
    private YuvarlakDugme btnBilesenGuncelle;
    private YuvarlakDugme btnBilesenSil;
}
