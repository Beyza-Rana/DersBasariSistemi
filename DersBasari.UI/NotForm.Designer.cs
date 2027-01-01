namespace DersBasari.UI;

partial class NotForm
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
        lblDers = new Label();
        cmbDersler = new ComboBox();
        dgvOgrenciler = new DataGridView();
        colNo = new DataGridViewTextBoxColumn();
        colAdSoyad = new DataGridViewTextBoxColumn();
        colOrtalama = new DataGridViewTextBoxColumn();
        lblDurum = new Label();
        pnlNotlar = new KartPanel();
        lblOgrenci = new Label();
        dgvNotlar = new DataGridView();
        colBilesen = new DataGridViewTextBoxColumn();
        colAgirlik = new DataGridViewTextBoxColumn();
        colNot = new DataGridViewTextBoxColumn();
        lblNot = new Label();
        txtNot = new TextBox();
        btnKaydet = new YuvarlakDugme();
        ((System.ComponentModel.ISupportInitialize)dgvOgrenciler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvNotlar).BeginInit();
        pnlOgrenciler.SuspendLayout();
        pnlNotlar.SuspendLayout();
        SuspendLayout();
        // 
        // lblSayfa
        // 
        lblSayfa.AutoSize = true;
        lblSayfa.Location = new Point(24, 20);
        lblSayfa.Name = "lblSayfa";
        lblSayfa.Size = new Size(420, 38);
        lblSayfa.TabIndex = 0;
        lblSayfa.Text = "Not Girişi";
        lblSayfa.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        // 
        // pnlOgrenciler
        // 
        pnlOgrenciler.Controls.Add(lblDurum);
        pnlOgrenciler.Controls.Add(dgvOgrenciler);
        pnlOgrenciler.Controls.Add(cmbDersler);
        pnlOgrenciler.Controls.Add(lblDers);
        pnlOgrenciler.Location = new Point(24, 76);
        pnlOgrenciler.Name = "pnlOgrenciler";
        pnlOgrenciler.Size = new Size(500, 580);
        pnlOgrenciler.TabIndex = 1;
        pnlOgrenciler.BackColor = Color.White;
        // 
        // lblDers
        // 
        lblDers.AutoSize = true;
        lblDers.Location = new Point(20, 23);
        lblDers.Name = "lblDers";
        lblDers.Size = new Size(80, 20);
        lblDers.TabIndex = 2;
        lblDers.Text = "Ders";
        // 
        // cmbDersler
        // 
        cmbDersler.Location = new Point(80, 20);
        cmbDersler.Name = "cmbDersler";
        cmbDersler.Size = new Size(400, 28);
        cmbDersler.TabIndex = 3;
        cmbDersler.DisplayMember = "Ad";
        cmbDersler.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDersler.SelectedIndexChanged += cmbDersler_SelectedIndexChanged;
        // 
        // dgvOgrenciler
        // 
        dgvOgrenciler.AllowUserToAddRows = false;
        dgvOgrenciler.AllowUserToDeleteRows = false;
        dgvOgrenciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOgrenciler.BackgroundColor = SystemColors.Window;
        dgvOgrenciler.ColumnHeadersHeight = 32;
        dgvOgrenciler.Columns.AddRange(new DataGridViewColumn[] { colNo, colAdSoyad, colOrtalama });
        dgvOgrenciler.Location = new Point(20, 66);
        dgvOgrenciler.MultiSelect = false;
        dgvOgrenciler.Name = "dgvOgrenciler";
        dgvOgrenciler.ReadOnly = true;
        dgvOgrenciler.RowHeadersVisible = false;
        dgvOgrenciler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOgrenciler.Size = new Size(460, 440);
        dgvOgrenciler.TabIndex = 4;
        dgvOgrenciler.SelectionChanged += dgvOgrenciler_SelectionChanged;
        // 
        // lblDurum
        // 
        lblDurum.AutoSize = true;
        lblDurum.Location = new Point(20, 528);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(300, 20);
        lblDurum.TabIndex = 5;
        lblDurum.Text = "Ders açık, not girilebilir.";
        // 
        // pnlNotlar
        // 
        pnlNotlar.Controls.Add(btnKaydet);
        pnlNotlar.Controls.Add(txtNot);
        pnlNotlar.Controls.Add(lblNot);
        pnlNotlar.Controls.Add(dgvNotlar);
        pnlNotlar.Controls.Add(lblOgrenci);
        pnlNotlar.Location = new Point(544, 76);
        pnlNotlar.Name = "pnlNotlar";
        pnlNotlar.Size = new Size(500, 580);
        pnlNotlar.TabIndex = 6;
        pnlNotlar.BackColor = Color.White;
        // 
        // lblOgrenci
        // 
        lblOgrenci.AutoSize = true;
        lblOgrenci.Location = new Point(20, 20);
        lblOgrenci.Name = "lblOgrenci";
        lblOgrenci.Size = new Size(200, 28);
        lblOgrenci.TabIndex = 7;
        lblOgrenci.Text = "Notlar";
        lblOgrenci.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        // 
        // dgvNotlar
        // 
        dgvNotlar.AllowUserToAddRows = false;
        dgvNotlar.AllowUserToDeleteRows = false;
        dgvNotlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvNotlar.BackgroundColor = SystemColors.Window;
        dgvNotlar.ColumnHeadersHeight = 32;
        dgvNotlar.Columns.AddRange(new DataGridViewColumn[] { colBilesen, colAgirlik, colNot });
        dgvNotlar.Location = new Point(20, 66);
        dgvNotlar.MultiSelect = false;
        dgvNotlar.Name = "dgvNotlar";
        dgvNotlar.ReadOnly = true;
        dgvNotlar.RowHeadersVisible = false;
        dgvNotlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvNotlar.Size = new Size(460, 290);
        dgvNotlar.TabIndex = 8;
        dgvNotlar.SelectionChanged += dgvNotlar_SelectionChanged;
        // 
        // lblNot
        // 
        lblNot.AutoSize = true;
        lblNot.Location = new Point(20, 387);
        lblNot.Name = "lblNot";
        lblNot.Size = new Size(80, 20);
        lblNot.TabIndex = 9;
        lblNot.Text = "Not (0-100)";
        // 
        // txtNot
        // 
        txtNot.Location = new Point(130, 384);
        txtNot.Name = "txtNot";
        txtNot.Size = new Size(350, 27);
        txtNot.TabIndex = 10;
        txtNot.BorderStyle = BorderStyle.FixedSingle;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new Point(130, 436);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(170, 40);
        btnKaydet.TabIndex = 11;
        btnKaydet.Text = "Notu kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // colNo
        // 
        colNo.DataPropertyName = "OgrenciNo";
        colNo.FillWeight = 70F;
        colNo.HeaderText = "Numara";
        colNo.ReadOnly = true;
        colNo.Name = "colNo";
        // 
        // colAdSoyad
        // 
        colAdSoyad.DataPropertyName = "AdSoyad";
        colAdSoyad.FillWeight = 140F;
        colAdSoyad.HeaderText = "Ad soyad";
        colAdSoyad.ReadOnly = true;
        colAdSoyad.Name = "colAdSoyad";
        // 
        // colOrtalama
        // 
        colOrtalama.DataPropertyName = "Ortalama";
        colOrtalama.DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##", NullValue = "-" };
        colOrtalama.FillWeight = 75F;
        colOrtalama.HeaderText = "Ortalama";
        colOrtalama.ReadOnly = true;
        colOrtalama.Name = "colOrtalama";
        // 
        // colBilesen
        // 
        colBilesen.DataPropertyName = "Bilesen";
        colBilesen.FillWeight = 120F;
        colBilesen.HeaderText = "Bileşen";
        colBilesen.ReadOnly = true;
        colBilesen.Name = "colBilesen";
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
        // colNot
        // 
        colNot.DataPropertyName = "Not";
        colNot.FillWeight = 80F;
        colNot.HeaderText = "Not";
        colNot.ReadOnly = true;
        colNot.Name = "colNot";
        // 
        // NotForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1068, 680);
        Controls.Add(pnlNotlar);
        Controls.Add(pnlOgrenciler);
        Controls.Add(lblSayfa);
        FormBorderStyle = FormBorderStyle.None;
        Name = "NotForm";
        Text = "Not Girişi";
        Load += NotForm_Load;
        pnlOgrenciler.ResumeLayout(false);
        pnlOgrenciler.PerformLayout();
        pnlNotlar.ResumeLayout(false);
        pnlNotlar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOgrenciler).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvNotlar).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblSayfa;
    private KartPanel pnlOgrenciler;
    private Label lblDers;
    private ComboBox cmbDersler;
    private DataGridView dgvOgrenciler;
    private DataGridViewTextBoxColumn colNo;
    private DataGridViewTextBoxColumn colAdSoyad;
    private DataGridViewTextBoxColumn colOrtalama;
    private Label lblDurum;
    private KartPanel pnlNotlar;
    private Label lblOgrenci;
    private DataGridView dgvNotlar;
    private DataGridViewTextBoxColumn colBilesen;
    private DataGridViewTextBoxColumn colAgirlik;
    private DataGridViewTextBoxColumn colNot;
    private Label lblNot;
    private TextBox txtNot;
    private YuvarlakDugme btnKaydet;
}
