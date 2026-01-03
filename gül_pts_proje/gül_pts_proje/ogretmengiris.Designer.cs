namespace gül_zeh_proje
{
    partial class ogretmengiris
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabProjelerim = new System.Windows.Forms.TabPage();
            this.btnProjeSil = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnProjeGuncelle = new System.Windows.Forms.Button();
            this.dgvProjeler = new System.Windows.Forms.DataGridView();
            this.btnProjeEkle = new System.Windows.Forms.Button();
            this.dtpTeslimTarihi = new System.Windows.Forms.DateTimePicker();
            this.txtYonerge = new System.Windows.Forms.TextBox();
            this.txtProjeAdi = new System.Windows.Forms.TextBox();
            this.cmbDers = new System.Windows.Forms.ComboBox();
            this.cmbSinif = new System.Windows.Forms.ComboBox();
            this.lblTeslim = new System.Windows.Forms.Label();
            this.lnlYonerge = new System.Windows.Forms.Label();
            this.lnlProjeAdi = new System.Windows.Forms.Label();
            this.lnlDers = new System.Windows.Forms.Label();
            this.lblSinif = new System.Windows.Forms.Label();
            this.tabNotlar = new System.Windows.Forms.TabPage();
            this.cmbNotHafta = new System.Windows.Forms.ComboBox();
            this.lblHafta = new System.Windows.Forms.Label();
            this.btnNotKaydet = new System.Windows.Forms.Button();
            this.txtDonut = new System.Windows.Forms.TextBox();
            this.txtNot = new System.Windows.Forms.TextBox();
            this.lblDonut = new System.Windows.Forms.Label();
            this.lblNot = new System.Windows.Forms.Label();
            this.dgvNotlar = new System.Windows.Forms.DataGridView();
            this.cmbNotProje = new System.Windows.Forms.ComboBox();
            this.cmbNotSinif = new System.Windows.Forms.ComboBox();
            this.lblNotProje = new System.Windows.Forms.Label();
            this.lblNotSinif = new System.Windows.Forms.Label();
            this.tabOgrenciler = new System.Windows.Forms.TabPage();
            this.txtExcelYol = new System.Windows.Forms.TextBox();
            this.btnExcelAktar = new System.Windows.Forms.Button();
            this.btnExcelSec = new System.Windows.Forms.Button();
            this.btnOgrenciEkle = new System.Windows.Forms.Button();
            this.dgvOgrenciler = new System.Windows.Forms.DataGridView();
            this.cmbOgrSinif = new System.Windows.Forms.ComboBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.txtOgrNo = new System.Windows.Forms.TextBox();
            this.txtOgrSoyad = new System.Windows.Forms.TextBox();
            this.txtOgrAdi = new System.Windows.Forms.TextBox();
            this.lblsinif_sube = new System.Windows.Forms.Label();
            this.lblSifre = new System.Windows.Forms.Label();
            this.lblNo = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.ımageList2 = new System.Windows.Forms.ImageList(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.tabControl1.SuspendLayout();
            this.tabProjelerim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProjeler)).BeginInit();
            this.tabNotlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotlar)).BeginInit();
            this.tabOgrenciler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabProjelerim);
            this.tabControl1.Controls.Add(this.tabNotlar);
            this.tabControl1.Controls.Add(this.tabOgrenciler);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 460);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 0;
            // 
            // tabProjelerim
            // 
            this.tabProjelerim.BackColor = System.Drawing.Color.White;
            this.tabProjelerim.Controls.Add(this.btnProjeSil);
            this.tabProjelerim.Controls.Add(this.btnListele);
            this.tabProjelerim.Controls.Add(this.btnProjeGuncelle);
            this.tabProjelerim.Controls.Add(this.dgvProjeler);
            this.tabProjelerim.Controls.Add(this.btnProjeEkle);
            this.tabProjelerim.Controls.Add(this.dtpTeslimTarihi);
            this.tabProjelerim.Controls.Add(this.txtYonerge);
            this.tabProjelerim.Controls.Add(this.txtProjeAdi);
            this.tabProjelerim.Controls.Add(this.cmbDers);
            this.tabProjelerim.Controls.Add(this.cmbSinif);
            this.tabProjelerim.Controls.Add(this.lblTeslim);
            this.tabProjelerim.Controls.Add(this.lnlYonerge);
            this.tabProjelerim.Controls.Add(this.lnlProjeAdi);
            this.tabProjelerim.Controls.Add(this.lnlDers);
            this.tabProjelerim.Controls.Add(this.lblSinif);
            this.tabProjelerim.Cursor = System.Windows.Forms.Cursors.Default;
            this.tabProjelerim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabProjelerim.Location = new System.Drawing.Point(4, 22);
            this.tabProjelerim.Name = "tabProjelerim";
            this.tabProjelerim.Padding = new System.Windows.Forms.Padding(3);
            this.tabProjelerim.Size = new System.Drawing.Size(792, 434);
            this.tabProjelerim.TabIndex = 0;
            this.tabProjelerim.Text = "Projelerim";
            // 
            // btnProjeSil
            // 
            this.btnProjeSil.BackColor = System.Drawing.Color.Red;
            this.btnProjeSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnProjeSil.Location = new System.Drawing.Point(631, 190);
            this.btnProjeSil.Name = "btnProjeSil";
            this.btnProjeSil.Size = new System.Drawing.Size(97, 43);
            this.btnProjeSil.TabIndex = 8;
            this.btnProjeSil.Text = "Sil";
            this.btnProjeSil.UseVisualStyleBackColor = false;
            this.btnProjeSil.Click += new System.EventHandler(this.btnProjeSil_Click);
            // 
            // btnListele
            // 
            this.btnListele.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnListele.Location = new System.Drawing.Point(516, 188);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(97, 43);
            this.btnListele.TabIndex = 7;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // btnProjeGuncelle
            // 
            this.btnProjeGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnProjeGuncelle.Location = new System.Drawing.Point(413, 188);
            this.btnProjeGuncelle.Name = "btnProjeGuncelle";
            this.btnProjeGuncelle.Size = new System.Drawing.Size(97, 43);
            this.btnProjeGuncelle.TabIndex = 6;
            this.btnProjeGuncelle.Text = "Güncelle";
            this.btnProjeGuncelle.UseVisualStyleBackColor = false;
            this.btnProjeGuncelle.Click += new System.EventHandler(this.btnProjeGuncelle_Click);
            // 
            // dgvProjeler
            // 
            this.dgvProjeler.AllowUserToAddRows = false;
            this.dgvProjeler.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvProjeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProjeler.Location = new System.Drawing.Point(0, 247);
            this.dgvProjeler.MultiSelect = false;
            this.dgvProjeler.Name = "dgvProjeler";
            this.dgvProjeler.ReadOnly = true;
            this.dgvProjeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProjeler.Size = new System.Drawing.Size(796, 191);
            this.dgvProjeler.TabIndex = 5;
            this.dgvProjeler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProjeler_CellClick);
            // 
            // btnProjeEkle
            // 
            this.btnProjeEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnProjeEkle.Location = new System.Drawing.Point(310, 188);
            this.btnProjeEkle.Name = "btnProjeEkle";
            this.btnProjeEkle.Size = new System.Drawing.Size(97, 43);
            this.btnProjeEkle.TabIndex = 4;
            this.btnProjeEkle.Text = "ProjeEkle";
            this.btnProjeEkle.UseVisualStyleBackColor = false;
            this.btnProjeEkle.UseWaitCursor = true;
            this.btnProjeEkle.Click += new System.EventHandler(this.btnProjeEkle_Click);
            // 
            // dtpTeslimTarihi
            // 
            this.dtpTeslimTarihi.CustomFormat = " dd.MM.yyyy HH:mm";
            this.dtpTeslimTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTeslimTarihi.Location = new System.Drawing.Point(132, 188);
            this.dtpTeslimTarihi.Name = "dtpTeslimTarihi";
            this.dtpTeslimTarihi.ShowUpDown = true;
            this.dtpTeslimTarihi.Size = new System.Drawing.Size(172, 26);
            this.dtpTeslimTarihi.TabIndex = 3;
            // 
            // txtYonerge
            // 
            this.txtYonerge.Location = new System.Drawing.Point(132, 144);
            this.txtYonerge.Name = "txtYonerge";
            this.txtYonerge.Size = new System.Drawing.Size(126, 26);
            this.txtYonerge.TabIndex = 2;
            // 
            // txtProjeAdi
            // 
            this.txtProjeAdi.Location = new System.Drawing.Point(132, 101);
            this.txtProjeAdi.Name = "txtProjeAdi";
            this.txtProjeAdi.Size = new System.Drawing.Size(121, 26);
            this.txtProjeAdi.TabIndex = 2;
            // 
            // cmbDers
            // 
            this.cmbDers.FormattingEnabled = true;
            this.cmbDers.Location = new System.Drawing.Point(132, 51);
            this.cmbDers.Name = "cmbDers";
            this.cmbDers.Size = new System.Drawing.Size(121, 28);
            this.cmbDers.TabIndex = 1;
            this.cmbDers.SelectedIndexChanged += new System.EventHandler(this.cmbDers_SelectedIndexChanged);
            // 
            // cmbSinif
            // 
            this.cmbSinif.FormattingEnabled = true;
            this.cmbSinif.Location = new System.Drawing.Point(132, 8);
            this.cmbSinif.Name = "cmbSinif";
            this.cmbSinif.Size = new System.Drawing.Size(121, 28);
            this.cmbSinif.TabIndex = 1;
            this.cmbSinif.SelectedIndexChanged += new System.EventHandler(this.cmbSinif_SelectedIndexChanged);
            // 
            // lblTeslim
            // 
            this.lblTeslim.AutoSize = true;
            this.lblTeslim.Location = new System.Drawing.Point(8, 188);
            this.lblTeslim.Name = "lblTeslim";
            this.lblTeslim.Size = new System.Drawing.Size(96, 20);
            this.lblTeslim.TabIndex = 0;
            this.lblTeslim.Text = "Teslim Tarihi";
            // 
            // lnlYonerge
            // 
            this.lnlYonerge.AutoSize = true;
            this.lnlYonerge.Location = new System.Drawing.Point(8, 144);
            this.lnlYonerge.Name = "lnlYonerge";
            this.lnlYonerge.Size = new System.Drawing.Size(70, 20);
            this.lnlYonerge.TabIndex = 0;
            this.lnlYonerge.Text = "Yönerge";
            // 
            // lnlProjeAdi
            // 
            this.lnlProjeAdi.AutoSize = true;
            this.lnlProjeAdi.Location = new System.Drawing.Point(8, 104);
            this.lnlProjeAdi.Name = "lnlProjeAdi";
            this.lnlProjeAdi.Size = new System.Drawing.Size(72, 20);
            this.lnlProjeAdi.TabIndex = 0;
            this.lnlProjeAdi.Text = "Proje Adı";
            // 
            // lnlDers
            // 
            this.lnlDers.AutoSize = true;
            this.lnlDers.Location = new System.Drawing.Point(8, 59);
            this.lnlDers.Name = "lnlDers";
            this.lnlDers.Size = new System.Drawing.Size(43, 20);
            this.lnlDers.TabIndex = 0;
            this.lnlDers.Text = "Ders";
            // 
            // lblSinif
            // 
            this.lblSinif.AutoSize = true;
            this.lblSinif.Location = new System.Drawing.Point(8, 8);
            this.lblSinif.Name = "lblSinif";
            this.lblSinif.Size = new System.Drawing.Size(40, 20);
            this.lblSinif.TabIndex = 0;
            this.lblSinif.Text = "Sınıf";
            // 
            // tabNotlar
            // 
            this.tabNotlar.BackColor = System.Drawing.Color.Transparent;
            this.tabNotlar.Controls.Add(this.cmbNotHafta);
            this.tabNotlar.Controls.Add(this.lblHafta);
            this.tabNotlar.Controls.Add(this.btnNotKaydet);
            this.tabNotlar.Controls.Add(this.txtDonut);
            this.tabNotlar.Controls.Add(this.txtNot);
            this.tabNotlar.Controls.Add(this.lblDonut);
            this.tabNotlar.Controls.Add(this.lblNot);
            this.tabNotlar.Controls.Add(this.dgvNotlar);
            this.tabNotlar.Controls.Add(this.cmbNotProje);
            this.tabNotlar.Controls.Add(this.cmbNotSinif);
            this.tabNotlar.Controls.Add(this.lblNotProje);
            this.tabNotlar.Controls.Add(this.lblNotSinif);
            this.tabNotlar.Location = new System.Drawing.Point(4, 22);
            this.tabNotlar.Name = "tabNotlar";
            this.tabNotlar.Padding = new System.Windows.Forms.Padding(3);
            this.tabNotlar.Size = new System.Drawing.Size(792, 434);
            this.tabNotlar.TabIndex = 1;
            this.tabNotlar.Text = "Notlar";
            // 
            // cmbNotHafta
            // 
            this.cmbNotHafta.FormattingEnabled = true;
            this.cmbNotHafta.Location = new System.Drawing.Point(130, 99);
            this.cmbNotHafta.Name = "cmbNotHafta";
            this.cmbNotHafta.Size = new System.Drawing.Size(121, 21);
            this.cmbNotHafta.TabIndex = 7;
            this.cmbNotHafta.SelectedIndexChanged += new System.EventHandler(this.cmbNotHafta_SelectedIndexChanged);
            // 
            // lblHafta
            // 
            this.lblHafta.AutoSize = true;
            this.lblHafta.Location = new System.Drawing.Point(54, 101);
            this.lblHafta.Name = "lblHafta";
            this.lblHafta.Size = new System.Drawing.Size(33, 13);
            this.lblHafta.TabIndex = 6;
            this.lblHafta.Text = "Hafta";
            // 
            // btnNotKaydet
            // 
            this.btnNotKaydet.BackColor = System.Drawing.Color.Salmon;
            this.btnNotKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnNotKaydet.Location = new System.Drawing.Point(287, 149);
            this.btnNotKaydet.Name = "btnNotKaydet";
            this.btnNotKaydet.Size = new System.Drawing.Size(75, 34);
            this.btnNotKaydet.TabIndex = 5;
            this.btnNotKaydet.Text = "Kaydet";
            this.btnNotKaydet.UseVisualStyleBackColor = false;
            this.btnNotKaydet.Click += new System.EventHandler(this.btnNotKaydet_Click);
            // 
            // txtDonut
            // 
            this.txtDonut.Location = new System.Drawing.Point(130, 149);
            this.txtDonut.Name = "txtDonut";
            this.txtDonut.Size = new System.Drawing.Size(100, 20);
            this.txtDonut.TabIndex = 4;
            // 
            // txtNot
            // 
            this.txtNot.Location = new System.Drawing.Point(130, 123);
            this.txtNot.Name = "txtNot";
            this.txtNot.Size = new System.Drawing.Size(100, 20);
            this.txtNot.TabIndex = 4;
            // 
            // lblDonut
            // 
            this.lblDonut.AutoSize = true;
            this.lblDonut.Location = new System.Drawing.Point(53, 154);
            this.lblDonut.Name = "lblDonut";
            this.lblDonut.Size = new System.Drawing.Size(36, 13);
            this.lblDonut.TabIndex = 3;
            this.lblDonut.Text = "Dönüt";
            // 
            // lblNot
            // 
            this.lblNot.AutoSize = true;
            this.lblNot.Location = new System.Drawing.Point(56, 126);
            this.lblNot.Name = "lblNot";
            this.lblNot.Size = new System.Drawing.Size(24, 13);
            this.lblNot.TabIndex = 3;
            this.lblNot.Text = "Not";
            // 
            // dgvNotlar
            // 
            this.dgvNotlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvNotlar.Location = new System.Drawing.Point(3, 189);
            this.dgvNotlar.Name = "dgvNotlar";
            this.dgvNotlar.Size = new System.Drawing.Size(786, 242);
            this.dgvNotlar.TabIndex = 2;
            this.dgvNotlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotlar_CellClick);
            this.dgvNotlar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotlar_CellDoubleClick);
            // 
            // cmbNotProje
            // 
            this.cmbNotProje.FormattingEnabled = true;
            this.cmbNotProje.Location = new System.Drawing.Point(130, 71);
            this.cmbNotProje.Name = "cmbNotProje";
            this.cmbNotProje.Size = new System.Drawing.Size(121, 21);
            this.cmbNotProje.TabIndex = 1;
            this.cmbNotProje.SelectedIndexChanged += new System.EventHandler(this.cmbNotProje_SelectedIndexChanged);
            // 
            // cmbNotSinif
            // 
            this.cmbNotSinif.FormattingEnabled = true;
            this.cmbNotSinif.Location = new System.Drawing.Point(130, 43);
            this.cmbNotSinif.Name = "cmbNotSinif";
            this.cmbNotSinif.Size = new System.Drawing.Size(121, 21);
            this.cmbNotSinif.TabIndex = 1;
            this.cmbNotSinif.SelectedIndexChanged += new System.EventHandler(this.cmbNotSinif_SelectedIndexChanged);
            // 
            // lblNotProje
            // 
            this.lblNotProje.AutoSize = true;
            this.lblNotProje.Location = new System.Drawing.Point(53, 74);
            this.lblNotProje.Name = "lblNotProje";
            this.lblNotProje.Size = new System.Drawing.Size(45, 13);
            this.lblNotProje.TabIndex = 0;
            this.lblNotProje.Text = "Projeler,";
            // 
            // lblNotSinif
            // 
            this.lblNotSinif.AutoSize = true;
            this.lblNotSinif.Location = new System.Drawing.Point(53, 43);
            this.lblNotSinif.Name = "lblNotSinif";
            this.lblNotSinif.Size = new System.Drawing.Size(27, 13);
            this.lblNotSinif.TabIndex = 0;
            this.lblNotSinif.Text = "Sınıf";
            // 
            // tabOgrenciler
            // 
            this.tabOgrenciler.BackColor = System.Drawing.Color.Azure;
            this.tabOgrenciler.Controls.Add(this.txtExcelYol);
            this.tabOgrenciler.Controls.Add(this.btnExcelAktar);
            this.tabOgrenciler.Controls.Add(this.btnExcelSec);
            this.tabOgrenciler.Controls.Add(this.btnOgrenciEkle);
            this.tabOgrenciler.Controls.Add(this.dgvOgrenciler);
            this.tabOgrenciler.Controls.Add(this.cmbOgrSinif);
            this.tabOgrenciler.Controls.Add(this.txtSifre);
            this.tabOgrenciler.Controls.Add(this.txtOgrNo);
            this.tabOgrenciler.Controls.Add(this.txtOgrSoyad);
            this.tabOgrenciler.Controls.Add(this.txtOgrAdi);
            this.tabOgrenciler.Controls.Add(this.lblsinif_sube);
            this.tabOgrenciler.Controls.Add(this.lblSifre);
            this.tabOgrenciler.Controls.Add(this.lblNo);
            this.tabOgrenciler.Controls.Add(this.lblSoyad);
            this.tabOgrenciler.Controls.Add(this.lblAd);
            this.tabOgrenciler.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabOgrenciler.Location = new System.Drawing.Point(4, 22);
            this.tabOgrenciler.Name = "tabOgrenciler";
            this.tabOgrenciler.Size = new System.Drawing.Size(792, 434);
            this.tabOgrenciler.TabIndex = 2;
            this.tabOgrenciler.Text = "Öğrenciler";
            this.tabOgrenciler.Visible = false;
            // 
            // txtExcelYol
            // 
            this.txtExcelYol.Location = new System.Drawing.Point(487, 94);
            this.txtExcelYol.Name = "txtExcelYol";
            this.txtExcelYol.ReadOnly = true;
            this.txtExcelYol.Size = new System.Drawing.Size(100, 29);
            this.txtExcelYol.TabIndex = 5;
            // 
            // btnExcelAktar
            // 
            this.btnExcelAktar.Location = new System.Drawing.Point(547, 143);
            this.btnExcelAktar.Name = "btnExcelAktar";
            this.btnExcelAktar.Size = new System.Drawing.Size(94, 41);
            this.btnExcelAktar.TabIndex = 4;
            this.btnExcelAktar.Text = "AKTAR";
            this.btnExcelAktar.UseVisualStyleBackColor = true;
            this.btnExcelAktar.Click += new System.EventHandler(this.btnExcelAktar_Click);
            // 
            // btnExcelSec
            // 
            this.btnExcelSec.Location = new System.Drawing.Point(435, 143);
            this.btnExcelSec.Name = "btnExcelSec";
            this.btnExcelSec.Size = new System.Drawing.Size(97, 41);
            this.btnExcelSec.TabIndex = 4;
            this.btnExcelSec.Text = "EXCEL";
            this.btnExcelSec.UseVisualStyleBackColor = true;
            this.btnExcelSec.Click += new System.EventHandler(this.btnExcelSec_Click);
            // 
            // btnOgrenciEkle
            // 
            this.btnOgrenciEkle.Location = new System.Drawing.Point(305, 143);
            this.btnOgrenciEkle.Name = "btnOgrenciEkle";
            this.btnOgrenciEkle.Size = new System.Drawing.Size(110, 41);
            this.btnOgrenciEkle.TabIndex = 4;
            this.btnOgrenciEkle.Text = "KAYDET";
            this.btnOgrenciEkle.UseVisualStyleBackColor = true;
            this.btnOgrenciEkle.Click += new System.EventHandler(this.btnOgrenciEkle_Click);
            // 
            // dgvOgrenciler
            // 
            this.dgvOgrenciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOgrenciler.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvOgrenciler.Location = new System.Drawing.Point(0, 202);
            this.dgvOgrenciler.Name = "dgvOgrenciler";
            this.dgvOgrenciler.Size = new System.Drawing.Size(792, 232);
            this.dgvOgrenciler.TabIndex = 3;
            // 
            // cmbOgrSinif
            // 
            this.cmbOgrSinif.FormattingEnabled = true;
            this.cmbOgrSinif.Location = new System.Drawing.Point(139, 164);
            this.cmbOgrSinif.Name = "cmbOgrSinif";
            this.cmbOgrSinif.Size = new System.Drawing.Size(121, 32);
            this.cmbOgrSinif.TabIndex = 2;
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(150, 129);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(100, 29);
            this.txtSifre.TabIndex = 1;
            // 
            // txtOgrNo
            // 
            this.txtOgrNo.Location = new System.Drawing.Point(150, 94);
            this.txtOgrNo.Name = "txtOgrNo";
            this.txtOgrNo.Size = new System.Drawing.Size(100, 29);
            this.txtOgrNo.TabIndex = 1;
            // 
            // txtOgrSoyad
            // 
            this.txtOgrSoyad.Location = new System.Drawing.Point(150, 59);
            this.txtOgrSoyad.Name = "txtOgrSoyad";
            this.txtOgrSoyad.Size = new System.Drawing.Size(100, 29);
            this.txtOgrSoyad.TabIndex = 1;
            // 
            // txtOgrAdi
            // 
            this.txtOgrAdi.Location = new System.Drawing.Point(150, 24);
            this.txtOgrAdi.Name = "txtOgrAdi";
            this.txtOgrAdi.Size = new System.Drawing.Size(100, 29);
            this.txtOgrAdi.TabIndex = 1;
            // 
            // lblsinif_sube
            // 
            this.lblsinif_sube.AutoSize = true;
            this.lblsinif_sube.Location = new System.Drawing.Point(30, 172);
            this.lblsinif_sube.Name = "lblsinif_sube";
            this.lblsinif_sube.Size = new System.Drawing.Size(95, 24);
            this.lblsinif_sube.TabIndex = 0;
            this.lblsinif_sube.Text = "Sınıf/Şube";
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(30, 132);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(47, 24);
            this.lblSifre.TabIndex = 0;
            this.lblSifre.Text = "Şifre";
            // 
            // lblNo
            // 
            this.lblNo.AutoSize = true;
            this.lblNo.Location = new System.Drawing.Point(30, 99);
            this.lblNo.Name = "lblNo";
            this.lblNo.Size = new System.Drawing.Size(77, 24);
            this.lblNo.TabIndex = 0;
            this.lblNo.Text = "Numara";
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(30, 64);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(63, 24);
            this.lblSoyad.TabIndex = 0;
            this.lblSoyad.Text = "Soyad";
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(30, 29);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(34, 24);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "Ad";
            // 
            // ımageList1
            // 
            this.ımageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.ımageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // ımageList2
            // 
            this.ımageList2.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.ımageList2.ImageSize = new System.Drawing.Size(16, 16);
            this.ımageList2.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // ogretmengiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "ogretmengiris";
            this.Text = "ogretmengiris";
            this.Load += new System.EventHandler(this.ogretmengiris_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabProjelerim.ResumeLayout(false);
            this.tabProjelerim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProjeler)).EndInit();
            this.tabNotlar.ResumeLayout(false);
            this.tabNotlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotlar)).EndInit();
            this.tabOgrenciler.ResumeLayout(false);
            this.tabOgrenciler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabProjelerim;
        private System.Windows.Forms.TabPage tabNotlar;
        private System.Windows.Forms.TextBox txtProjeAdi;
        private System.Windows.Forms.ComboBox cmbDers;
        private System.Windows.Forms.ComboBox cmbSinif;
        private System.Windows.Forms.Label lnlYonerge;
        private System.Windows.Forms.Label lnlProjeAdi;
        private System.Windows.Forms.Label lnlDers;
        private System.Windows.Forms.Label lblSinif;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.Button btnProjeEkle;
        private System.Windows.Forms.DateTimePicker dtpTeslimTarihi;
        private System.Windows.Forms.TextBox txtYonerge;
        private System.Windows.Forms.Label lblTeslim;
        private System.Windows.Forms.DataGridView dgvProjeler;
        private System.Windows.Forms.Button btnProjeGuncelle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnProjeSil;
        private System.Windows.Forms.ComboBox cmbNotProje;
        private System.Windows.Forms.ComboBox cmbNotSinif;
        private System.Windows.Forms.Label lblNotProje;
        private System.Windows.Forms.Label lblNotSinif;
        private System.Windows.Forms.DataGridView dgvNotlar;
        private System.Windows.Forms.TextBox txtDonut;
        private System.Windows.Forms.TextBox txtNot;
        private System.Windows.Forms.Label lblDonut;
        private System.Windows.Forms.Label lblNot;
        private System.Windows.Forms.Button btnNotKaydet;
        private System.Windows.Forms.Label lblHafta;
        private System.Windows.Forms.ComboBox cmbNotHafta;
        private System.Windows.Forms.TabPage tabOgrenciler;
        private System.Windows.Forms.ImageList ımageList2;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblsinif_sube;
        private System.Windows.Forms.Label lblNo;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtOgrAdi;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ComboBox cmbOgrSinif;
        private System.Windows.Forms.TextBox txtOgrNo;
        private System.Windows.Forms.TextBox txtOgrSoyad;
        private System.Windows.Forms.DataGridView dgvOgrenciler;
        private System.Windows.Forms.Button btnOgrenciEkle;
        private System.Windows.Forms.Button btnExcelAktar;
        private System.Windows.Forms.Button btnExcelSec;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.TextBox txtExcelYol;
    }
}