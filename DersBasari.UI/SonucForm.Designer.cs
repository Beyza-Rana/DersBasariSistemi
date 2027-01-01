namespace DersBasari.UI;

partial class SonucForm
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
        pnlOgrenciSayisi = new KartPanel();
        lblOgrenciSayisiBaslik = new Label();
        lblOgrenciSayisi = new Label();
        pnlSinifOrtalamasi = new KartPanel();
        lblSinifOrtalamasiBaslik = new Label();
        lblSinifOrtalamasi = new Label();
        pnlEksikSayisi = new KartPanel();
        lblEksikSayisiBaslik = new Label();
        lblEksikSayisi = new Label();
        pnlListe = new KartPanel();
        lblDers = new Label();
        cmbDersler = new ComboBox();
        chkEksikler = new CheckBox();
        btnKesinlestir = new YuvarlakDugme();
        dgvSonuclar = new DataGridView();
        colNo = new DataGridViewTextBoxColumn();
        colAdSoyad = new DataGridViewTextBoxColumn();
        colOrtalama = new DataGridViewTextBoxColumn();
        colEksik = new DataGridViewTextBoxColumn();
        lblDurum = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvSonuclar).BeginInit();
        pnlOgrenciSayisi.SuspendLayout();
        pnlSinifOrtalamasi.SuspendLayout();
        pnlEksikSayisi.SuspendLayout();
        pnlListe.SuspendLayout();
        SuspendLayout();
        // 
        // lblSayfa
        // 
        lblSayfa.AutoSize = true;
        lblSayfa.Location = new Point(24, 20);
        lblSayfa.Name = "lblSayfa";
        lblSayfa.Size = new Size(420, 38);
        lblSayfa.TabIndex = 0;
        lblSayfa.Text = "Başarı Listesi";
        lblSayfa.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        // 
        // pnlOgrenciSayisi
        // 
        pnlOgrenciSayisi.Controls.Add(lblOgrenciSayisi);
        pnlOgrenciSayisi.Controls.Add(lblOgrenciSayisiBaslik);
        pnlOgrenciSayisi.Location = new Point(24, 76);
        pnlOgrenciSayisi.Name = "pnlOgrenciSayisi";
        pnlOgrenciSayisi.Size = new Size(326, 96);
        pnlOgrenciSayisi.TabIndex = 1;
        pnlOgrenciSayisi.BackColor = Color.White;
        // 
        // lblOgrenciSayisiBaslik
        // 
        lblOgrenciSayisiBaslik.AutoSize = true;
        lblOgrenciSayisiBaslik.Location = new Point(20, 14);
        lblOgrenciSayisiBaslik.Name = "lblOgrenciSayisiBaslik";
        lblOgrenciSayisiBaslik.Size = new Size(200, 20);
        lblOgrenciSayisiBaslik.TabIndex = 2;
        lblOgrenciSayisiBaslik.Text = "Kayıtlı öğrenci";
        // 
        // lblOgrenciSayisi
        // 
        lblOgrenciSayisi.AutoSize = true;
        lblOgrenciSayisi.Location = new Point(20, 40);
        lblOgrenciSayisi.Name = "lblOgrenciSayisi";
        lblOgrenciSayisi.Size = new Size(100, 38);
        lblOgrenciSayisi.TabIndex = 3;
        lblOgrenciSayisi.Text = "0";
        lblOgrenciSayisi.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        // 
        // pnlSinifOrtalamasi
        // 
        pnlSinifOrtalamasi.Controls.Add(lblSinifOrtalamasi);
        pnlSinifOrtalamasi.Controls.Add(lblSinifOrtalamasiBaslik);
        pnlSinifOrtalamasi.Location = new Point(371, 76);
        pnlSinifOrtalamasi.Name = "pnlSinifOrtalamasi";
        pnlSinifOrtalamasi.Size = new Size(326, 96);
        pnlSinifOrtalamasi.TabIndex = 4;
        pnlSinifOrtalamasi.BackColor = Color.White;
        // 
        // lblSinifOrtalamasiBaslik
        // 
        lblSinifOrtalamasiBaslik.AutoSize = true;
        lblSinifOrtalamasiBaslik.Location = new Point(20, 14);
        lblSinifOrtalamasiBaslik.Name = "lblSinifOrtalamasiBaslik";
        lblSinifOrtalamasiBaslik.Size = new Size(200, 20);
        lblSinifOrtalamasiBaslik.TabIndex = 5;
        lblSinifOrtalamasiBaslik.Text = "Sınıf ortalaması";
        // 
        // lblSinifOrtalamasi
        // 
        lblSinifOrtalamasi.AutoSize = true;
        lblSinifOrtalamasi.Location = new Point(20, 40);
        lblSinifOrtalamasi.Name = "lblSinifOrtalamasi";
        lblSinifOrtalamasi.Size = new Size(100, 38);
        lblSinifOrtalamasi.TabIndex = 6;
        lblSinifOrtalamasi.Text = "0";
        lblSinifOrtalamasi.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        // 
        // pnlEksikSayisi
        // 
        pnlEksikSayisi.Controls.Add(lblEksikSayisi);
        pnlEksikSayisi.Controls.Add(lblEksikSayisiBaslik);
        pnlEksikSayisi.Location = new Point(718, 76);
        pnlEksikSayisi.Name = "pnlEksikSayisi";
        pnlEksikSayisi.Size = new Size(326, 96);
        pnlEksikSayisi.TabIndex = 7;
        pnlEksikSayisi.BackColor = Color.White;
        // 
        // lblEksikSayisiBaslik
        // 
        lblEksikSayisiBaslik.AutoSize = true;
        lblEksikSayisiBaslik.Location = new Point(20, 14);
        lblEksikSayisiBaslik.Name = "lblEksikSayisiBaslik";
        lblEksikSayisiBaslik.Size = new Size(200, 20);
        lblEksikSayisiBaslik.TabIndex = 8;
        lblEksikSayisiBaslik.Text = "Eksik notu olan";
        // 
        // lblEksikSayisi
        // 
        lblEksikSayisi.AutoSize = true;
        lblEksikSayisi.Location = new Point(20, 40);
        lblEksikSayisi.Name = "lblEksikSayisi";
        lblEksikSayisi.Size = new Size(100, 38);
        lblEksikSayisi.TabIndex = 9;
        lblEksikSayisi.Text = "0";
        lblEksikSayisi.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        // 
        // pnlListe
        // 
        pnlListe.Controls.Add(lblDurum);
        pnlListe.Controls.Add(dgvSonuclar);
        pnlListe.Controls.Add(btnKesinlestir);
        pnlListe.Controls.Add(chkEksikler);
        pnlListe.Controls.Add(cmbDersler);
        pnlListe.Controls.Add(lblDers);
        pnlListe.Location = new Point(24, 192);
        pnlListe.Name = "pnlListe";
        pnlListe.Size = new Size(1020, 464);
        pnlListe.TabIndex = 10;
        pnlListe.BackColor = Color.White;
        // 
        // lblDers
        // 
        lblDers.AutoSize = true;
        lblDers.Location = new Point(20, 26);
        lblDers.Name = "lblDers";
        lblDers.Size = new Size(80, 20);
        lblDers.TabIndex = 11;
        lblDers.Text = "Ders";
        // 
        // cmbDersler
        // 
        cmbDersler.Location = new Point(80, 23);
        cmbDersler.Name = "cmbDersler";
        cmbDersler.Size = new Size(320, 28);
        cmbDersler.TabIndex = 12;
        cmbDersler.DisplayMember = "Ad";
        cmbDersler.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDersler.SelectedIndexChanged += cmbDersler_SelectedIndexChanged;
        // 
        // chkEksikler
        // 
        chkEksikler.Location = new Point(424, 25);
        chkEksikler.Name = "chkEksikler";
        chkEksikler.Size = new Size(260, 24);
        chkEksikler.TabIndex = 13;
        chkEksikler.AutoSize = true;
        chkEksikler.Text = "Yalnızca eksik notu olanlar";
        chkEksikler.CheckedChanged += chkEksikler_CheckedChanged;
        // 
        // btnKesinlestir
        // 
        btnKesinlestir.Location = new Point(800, 16);
        btnKesinlestir.Name = "btnKesinlestir";
        btnKesinlestir.Size = new Size(200, 40);
        btnKesinlestir.TabIndex = 14;
        btnKesinlestir.Text = "Dersi kesinleştir";
        btnKesinlestir.Click += btnKesinlestir_Click;
        // 
        // dgvSonuclar
        // 
        dgvSonuclar.AllowUserToAddRows = false;
        dgvSonuclar.AllowUserToDeleteRows = false;
        dgvSonuclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSonuclar.BackgroundColor = SystemColors.Window;
        dgvSonuclar.ColumnHeadersHeight = 32;
        dgvSonuclar.Columns.AddRange(new DataGridViewColumn[] { colNo, colAdSoyad, colOrtalama, colEksik });
        dgvSonuclar.Location = new Point(20, 72);
        dgvSonuclar.MultiSelect = false;
        dgvSonuclar.Name = "dgvSonuclar";
        dgvSonuclar.ReadOnly = true;
        dgvSonuclar.RowHeadersVisible = false;
        dgvSonuclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSonuclar.Size = new Size(980, 330);
        dgvSonuclar.TabIndex = 15;
        // 
        // lblDurum
        // 
        lblDurum.AutoSize = true;
        lblDurum.Location = new Point(20, 422);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(600, 20);
        lblDurum.TabIndex = 16;
        lblDurum.Text = "Ders açık.";
        // 
        // colNo
        // 
        colNo.DataPropertyName = "OgrenciNo";
        colNo.FillWeight = 60F;
        colNo.HeaderText = "Numara";
        colNo.ReadOnly = true;
        colNo.Name = "colNo";
        // 
        // colAdSoyad
        // 
        colAdSoyad.DataPropertyName = "AdSoyad";
        colAdSoyad.FillWeight = 120F;
        colAdSoyad.HeaderText = "Ad soyad";
        colAdSoyad.ReadOnly = true;
        colAdSoyad.Name = "colAdSoyad";
        // 
        // colOrtalama
        // 
        colOrtalama.DataPropertyName = "Ortalama";
        colOrtalama.DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##", NullValue = "-" };
        colOrtalama.FillWeight = 60F;
        colOrtalama.HeaderText = "Ortalama";
        colOrtalama.ReadOnly = true;
        colOrtalama.Name = "colOrtalama";
        // 
        // colEksik
        // 
        colEksik.DataPropertyName = "EksikNotlar";
        colEksik.FillWeight = 120F;
        colEksik.HeaderText = "Eksik notlar";
        colEksik.ReadOnly = true;
        colEksik.Name = "colEksik";
        // 
        // SonucForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1068, 680);
        Controls.Add(pnlListe);
        Controls.Add(pnlEksikSayisi);
        Controls.Add(pnlSinifOrtalamasi);
        Controls.Add(pnlOgrenciSayisi);
        Controls.Add(lblSayfa);
        FormBorderStyle = FormBorderStyle.None;
        Name = "SonucForm";
        Text = "Başarı Listesi";
        Load += SonucForm_Load;
        pnlOgrenciSayisi.ResumeLayout(false);
        pnlOgrenciSayisi.PerformLayout();
        pnlSinifOrtalamasi.ResumeLayout(false);
        pnlSinifOrtalamasi.PerformLayout();
        pnlEksikSayisi.ResumeLayout(false);
        pnlEksikSayisi.PerformLayout();
        pnlListe.ResumeLayout(false);
        pnlListe.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSonuclar).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblSayfa;
    private KartPanel pnlOgrenciSayisi;
    private Label lblOgrenciSayisiBaslik;
    private Label lblOgrenciSayisi;
    private KartPanel pnlSinifOrtalamasi;
    private Label lblSinifOrtalamasiBaslik;
    private Label lblSinifOrtalamasi;
    private KartPanel pnlEksikSayisi;
    private Label lblEksikSayisiBaslik;
    private Label lblEksikSayisi;
    private KartPanel pnlListe;
    private Label lblDers;
    private ComboBox cmbDersler;
    private CheckBox chkEksikler;
    private YuvarlakDugme btnKesinlestir;
    private DataGridView dgvSonuclar;
    private DataGridViewTextBoxColumn colNo;
    private DataGridViewTextBoxColumn colAdSoyad;
    private DataGridViewTextBoxColumn colOrtalama;
    private DataGridViewTextBoxColumn colEksik;
    private Label lblDurum;
}
