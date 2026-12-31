namespace DersBasari.UI;

partial class OgrenciForm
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
        pnlOgrenciler = new KartPanel();
        lblArama = new Label();
        txtArama = new TextBox();
        dgvOgrenciler = new DataGridView();
        colNo = new DataGridViewTextBoxColumn();
        colAd = new DataGridViewTextBoxColumn();
        colSoyad = new DataGridViewTextBoxColumn();
        colAktif = new DataGridViewCheckBoxColumn();
        lblNo = new Label();
        txtNo = new TextBox();
        lblAd = new Label();
        txtAd = new TextBox();
        lblSoyad = new Label();
        txtSoyad = new TextBox();
        btnEkle = new YuvarlakDugme();
        btnGuncelle = new YuvarlakDugme();
        btnDurum = new YuvarlakDugme();
        pnlKayit = new KartPanel();
        lblKayit = new Label();
        lblDers = new Label();
        cmbDersler = new ComboBox();
        btnDerseKaydet = new YuvarlakDugme();
        lblKayitli = new Label();
        dgvKayitlilar = new DataGridView();
        colKayitliNo = new DataGridViewTextBoxColumn();
        colKayitliAd = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dgvOgrenciler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvKayitlilar).BeginInit();
        pnlOgrenciler.SuspendLayout();
        pnlKayit.SuspendLayout();
        SuspendLayout();
        // 
        // lblSayfa
        // 
        lblSayfa.AutoSize = true;
        lblSayfa.Location = new Point(24, 20);
        lblSayfa.Name = "lblSayfa";
        lblSayfa.Size = new Size(420, 38);
        lblSayfa.TabIndex = 0;
        lblSayfa.Text = "Öğrenciler";
        lblSayfa.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        // 
        // pnlOgrenciler
        // 
        pnlOgrenciler.Controls.Add(btnDurum);
        pnlOgrenciler.Controls.Add(btnGuncelle);
        pnlOgrenciler.Controls.Add(btnEkle);
        pnlOgrenciler.Controls.Add(txtSoyad);
        pnlOgrenciler.Controls.Add(lblSoyad);
        pnlOgrenciler.Controls.Add(txtAd);
        pnlOgrenciler.Controls.Add(lblAd);
        pnlOgrenciler.Controls.Add(txtNo);
        pnlOgrenciler.Controls.Add(lblNo);
        pnlOgrenciler.Controls.Add(dgvOgrenciler);
        pnlOgrenciler.Controls.Add(txtArama);
        pnlOgrenciler.Controls.Add(lblArama);
        pnlOgrenciler.Location = new Point(24, 76);
        pnlOgrenciler.Name = "pnlOgrenciler";
        pnlOgrenciler.Size = new Size(600, 580);
        pnlOgrenciler.TabIndex = 1;
        pnlOgrenciler.BackColor = Color.White;
        // 
        // lblArama
        // 
        lblArama.AutoSize = true;
        lblArama.Location = new Point(20, 23);
        lblArama.Name = "lblArama";
        lblArama.Size = new Size(155, 20);
        lblArama.TabIndex = 2;
        lblArama.Text = "Ara (numara veya ad)";
        // 
        // txtArama
        // 
        txtArama.Location = new Point(190, 20);
        txtArama.Name = "txtArama";
        txtArama.Size = new Size(390, 27);
        txtArama.TabIndex = 3;
        txtArama.BorderStyle = BorderStyle.FixedSingle;
        txtArama.TextChanged += txtArama_TextChanged;
        // 
        // dgvOgrenciler
        // 
        dgvOgrenciler.AllowUserToAddRows = false;
        dgvOgrenciler.AllowUserToDeleteRows = false;
        dgvOgrenciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOgrenciler.BackgroundColor = SystemColors.Window;
        dgvOgrenciler.ColumnHeadersHeight = 32;
        dgvOgrenciler.Columns.AddRange(new DataGridViewColumn[] { colNo, colAd, colSoyad, colAktif });
        dgvOgrenciler.Location = new Point(20, 62);
        dgvOgrenciler.MultiSelect = false;
        dgvOgrenciler.Name = "dgvOgrenciler";
        dgvOgrenciler.ReadOnly = true;
        dgvOgrenciler.RowHeadersVisible = false;
        dgvOgrenciler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOgrenciler.Size = new Size(560, 290);
        dgvOgrenciler.TabIndex = 4;
        dgvOgrenciler.SelectionChanged += dgvOgrenciler_SelectionChanged;
        // 
        // lblNo
        // 
        lblNo.AutoSize = true;
        lblNo.Location = new Point(20, 377);
        lblNo.Name = "lblNo";
        lblNo.Size = new Size(80, 20);
        lblNo.TabIndex = 5;
        lblNo.Text = "Numara";
        // 
        // txtNo
        // 
        txtNo.Location = new Point(130, 374);
        txtNo.Name = "txtNo";
        txtNo.Size = new Size(450, 27);
        txtNo.TabIndex = 6;
        txtNo.BorderStyle = BorderStyle.FixedSingle;
        // 
        // lblAd
        // 
        lblAd.AutoSize = true;
        lblAd.Location = new Point(20, 417);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(80, 20);
        lblAd.TabIndex = 7;
        lblAd.Text = "Ad";
        // 
        // txtAd
        // 
        txtAd.Location = new Point(130, 414);
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(450, 27);
        txtAd.TabIndex = 8;
        txtAd.BorderStyle = BorderStyle.FixedSingle;
        // 
        // lblSoyad
        // 
        lblSoyad.AutoSize = true;
        lblSoyad.Location = new Point(20, 457);
        lblSoyad.Name = "lblSoyad";
        lblSoyad.Size = new Size(80, 20);
        lblSoyad.TabIndex = 9;
        lblSoyad.Text = "Soyad";
        // 
        // txtSoyad
        // 
        txtSoyad.Location = new Point(130, 454);
        txtSoyad.Name = "txtSoyad";
        txtSoyad.Size = new Size(450, 27);
        txtSoyad.TabIndex = 10;
        txtSoyad.BorderStyle = BorderStyle.FixedSingle;
        // 
        // btnEkle
        // 
        btnEkle.Location = new Point(130, 512);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(136, 40);
        btnEkle.TabIndex = 11;
        btnEkle.Text = "Ekle";
        btnEkle.Click += btnEkle_Click;
        // 
        // btnGuncelle
        // 
        btnGuncelle.Location = new Point(280, 512);
        btnGuncelle.Name = "btnGuncelle";
        btnGuncelle.Size = new Size(136, 40);
        btnGuncelle.TabIndex = 12;
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.Click += btnGuncelle_Click;
        // 
        // btnDurum
        // 
        btnDurum.Location = new Point(430, 512);
        btnDurum.Name = "btnDurum";
        btnDurum.Size = new Size(150, 40);
        btnDurum.TabIndex = 13;
        btnDurum.Text = "Pasife al";
        btnDurum.Click += btnDurum_Click;
        // 
        // pnlKayit
        // 
        pnlKayit.Controls.Add(dgvKayitlilar);
        pnlKayit.Controls.Add(lblKayitli);
        pnlKayit.Controls.Add(btnDerseKaydet);
        pnlKayit.Controls.Add(cmbDersler);
        pnlKayit.Controls.Add(lblDers);
        pnlKayit.Controls.Add(lblKayit);
        pnlKayit.Location = new Point(644, 76);
        pnlKayit.Name = "pnlKayit";
        pnlKayit.Size = new Size(400, 580);
        pnlKayit.TabIndex = 14;
        pnlKayit.BackColor = Color.White;
        // 
        // lblKayit
        // 
        lblKayit.AutoSize = true;
        lblKayit.Location = new Point(20, 16);
        lblKayit.Name = "lblKayit";
        lblKayit.Size = new Size(200, 28);
        lblKayit.TabIndex = 15;
        lblKayit.Text = "Derse kayıt";
        lblKayit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        // 
        // lblDers
        // 
        lblDers.AutoSize = true;
        lblDers.Location = new Point(20, 59);
        lblDers.Name = "lblDers";
        lblDers.Size = new Size(80, 20);
        lblDers.TabIndex = 16;
        lblDers.Text = "Ders";
        // 
        // cmbDersler
        // 
        cmbDersler.Location = new Point(80, 56);
        cmbDersler.Name = "cmbDersler";
        cmbDersler.Size = new Size(300, 28);
        cmbDersler.TabIndex = 17;
        cmbDersler.DisplayMember = "Ad";
        cmbDersler.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDersler.SelectedIndexChanged += cmbDersler_SelectedIndexChanged;
        // 
        // btnDerseKaydet
        // 
        btnDerseKaydet.Location = new Point(20, 102);
        btnDerseKaydet.Name = "btnDerseKaydet";
        btnDerseKaydet.Size = new Size(360, 40);
        btnDerseKaydet.TabIndex = 18;
        btnDerseKaydet.Text = "Seçili öğrenciyi derse kaydet";
        btnDerseKaydet.Click += btnDerseKaydet_Click;
        // 
        // lblKayitli
        // 
        lblKayitli.AutoSize = true;
        lblKayitli.Location = new Point(20, 162);
        lblKayitli.Name = "lblKayitli";
        lblKayitli.Size = new Size(180, 20);
        lblKayitli.TabIndex = 19;
        lblKayitli.Text = "Derse kayıtlı öğrenciler";
        // 
        // dgvKayitlilar
        // 
        dgvKayitlilar.AllowUserToAddRows = false;
        dgvKayitlilar.AllowUserToDeleteRows = false;
        dgvKayitlilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvKayitlilar.BackgroundColor = SystemColors.Window;
        dgvKayitlilar.ColumnHeadersHeight = 32;
        dgvKayitlilar.Columns.AddRange(new DataGridViewColumn[] { colKayitliNo, colKayitliAd });
        dgvKayitlilar.Location = new Point(20, 192);
        dgvKayitlilar.MultiSelect = false;
        dgvKayitlilar.Name = "dgvKayitlilar";
        dgvKayitlilar.ReadOnly = true;
        dgvKayitlilar.RowHeadersVisible = false;
        dgvKayitlilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvKayitlilar.Size = new Size(360, 368);
        dgvKayitlilar.TabIndex = 20;
        // 
        // colNo
        // 
        colNo.DataPropertyName = "OgrenciNo";
        colNo.FillWeight = 80F;
        colNo.HeaderText = "Numara";
        colNo.ReadOnly = true;
        colNo.Name = "colNo";
        // 
        // colAd
        // 
        colAd.DataPropertyName = "Ad";
        colAd.FillWeight = 100F;
        colAd.HeaderText = "Ad";
        colAd.ReadOnly = true;
        colAd.Name = "colAd";
        // 
        // colSoyad
        // 
        colSoyad.DataPropertyName = "Soyad";
        colSoyad.FillWeight = 100F;
        colSoyad.HeaderText = "Soyad";
        colSoyad.ReadOnly = true;
        colSoyad.Name = "colSoyad";
        // 
        // colAktif
        // 
        colAktif.DataPropertyName = "Aktif";
        colAktif.FillWeight = 45F;
        colAktif.HeaderText = "Aktif";
        colAktif.ReadOnly = true;
        colAktif.Name = "colAktif";
        // 
        // colKayitliNo
        // 
        colKayitliNo.DataPropertyName = "OgrenciNo";
        colKayitliNo.FillWeight = 70F;
        colKayitliNo.HeaderText = "Numara";
        colKayitliNo.ReadOnly = true;
        colKayitliNo.Name = "colKayitliNo";
        // 
        // colKayitliAd
        // 
        colKayitliAd.DataPropertyName = "AdSoyad";
        colKayitliAd.FillWeight = 130F;
        colKayitliAd.HeaderText = "Ad soyad";
        colKayitliAd.ReadOnly = true;
        colKayitliAd.Name = "colKayitliAd";
        // 
        // OgrenciForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1068, 680);
        Controls.Add(pnlKayit);
        Controls.Add(pnlOgrenciler);
        Controls.Add(lblSayfa);
        FormBorderStyle = FormBorderStyle.None;
        Name = "OgrenciForm";
        Text = "Öğrenciler";
        Load += OgrenciForm_Load;
        pnlOgrenciler.ResumeLayout(false);
        pnlOgrenciler.PerformLayout();
        pnlKayit.ResumeLayout(false);
        pnlKayit.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOgrenciler).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvKayitlilar).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblSayfa;
    private KartPanel pnlOgrenciler;
    private Label lblArama;
    private TextBox txtArama;
    private DataGridView dgvOgrenciler;
    private DataGridViewTextBoxColumn colNo;
    private DataGridViewTextBoxColumn colAd;
    private DataGridViewTextBoxColumn colSoyad;
    private DataGridViewCheckBoxColumn colAktif;
    private Label lblNo;
    private TextBox txtNo;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblSoyad;
    private TextBox txtSoyad;
    private YuvarlakDugme btnEkle;
    private YuvarlakDugme btnGuncelle;
    private YuvarlakDugme btnDurum;
    private KartPanel pnlKayit;
    private Label lblKayit;
    private Label lblDers;
    private ComboBox cmbDersler;
    private YuvarlakDugme btnDerseKaydet;
    private Label lblKayitli;
    private DataGridView dgvKayitlilar;
    private DataGridViewTextBoxColumn colKayitliNo;
    private DataGridViewTextBoxColumn colKayitliAd;
}
