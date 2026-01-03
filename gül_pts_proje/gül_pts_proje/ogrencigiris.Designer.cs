namespace gül_zeh_proje
{
    partial class ogrencigiris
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
            this.lblhos = new System.Windows.Forms.Label();
            this.lblDersOgrenci = new System.Windows.Forms.Label();
            this.lblProjeOgrenci = new System.Windows.Forms.Label();
            this.lblHaftaOgrenci = new System.Windows.Forms.Label();
            this.cmbDersOgrenci = new System.Windows.Forms.ComboBox();
            this.cmbProjeOgrenci = new System.Windows.Forms.ComboBox();
            this.cmbHaftaOgrenci = new System.Windows.Forms.ComboBox();
            this.dgvOgrenciBilgileri = new System.Windows.Forms.DataGridView();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.txtDosyaYol = new System.Windows.Forms.TextBox();
            this.btnDosyaSec = new System.Windows.Forms.Button();
            this.btnAciklamaKaydet = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.lbldoyayolu = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciBilgileri)).BeginInit();
            this.SuspendLayout();
            // 
            // lblhos
            // 
            this.lblhos.AutoSize = true;
            this.lblhos.Location = new System.Drawing.Point(101, 68);
            this.lblhos.Name = "lblhos";
            this.lblhos.Size = new System.Drawing.Size(0, 13);
            this.lblhos.TabIndex = 0;
            this.lblhos.Click += new System.EventHandler(this.lblhos_Click);
            // 
            // lblDersOgrenci
            // 
            this.lblDersOgrenci.AutoSize = true;
            this.lblDersOgrenci.BackColor = System.Drawing.Color.White;
            this.lblDersOgrenci.Location = new System.Drawing.Point(346, 60);
            this.lblDersOgrenci.Name = "lblDersOgrenci";
            this.lblDersOgrenci.Size = new System.Drawing.Size(40, 13);
            this.lblDersOgrenci.TabIndex = 1;
            this.lblDersOgrenci.Text = "Dersler";
            // 
            // lblProjeOgrenci
            // 
            this.lblProjeOgrenci.AutoSize = true;
            this.lblProjeOgrenci.BackColor = System.Drawing.Color.White;
            this.lblProjeOgrenci.Location = new System.Drawing.Point(346, 107);
            this.lblProjeOgrenci.Name = "lblProjeOgrenci";
            this.lblProjeOgrenci.Size = new System.Drawing.Size(42, 13);
            this.lblProjeOgrenci.TabIndex = 1;
            this.lblProjeOgrenci.Text = "Projeler";
            this.lblProjeOgrenci.Click += new System.EventHandler(this.lblProjeOgrenci_Click);
            // 
            // lblHaftaOgrenci
            // 
            this.lblHaftaOgrenci.AutoSize = true;
            this.lblHaftaOgrenci.BackColor = System.Drawing.Color.White;
            this.lblHaftaOgrenci.Location = new System.Drawing.Point(346, 145);
            this.lblHaftaOgrenci.Name = "lblHaftaOgrenci";
            this.lblHaftaOgrenci.Size = new System.Drawing.Size(33, 13);
            this.lblHaftaOgrenci.TabIndex = 1;
            this.lblHaftaOgrenci.Text = "Hafta";
            this.lblHaftaOgrenci.Click += new System.EventHandler(this.lblHaftaOgrenci_Click);
            // 
            // cmbDersOgrenci
            // 
            this.cmbDersOgrenci.FormattingEnabled = true;
            this.cmbDersOgrenci.Location = new System.Drawing.Point(419, 60);
            this.cmbDersOgrenci.Name = "cmbDersOgrenci";
            this.cmbDersOgrenci.Size = new System.Drawing.Size(108, 21);
            this.cmbDersOgrenci.TabIndex = 2;
            this.cmbDersOgrenci.SelectedIndexChanged += new System.EventHandler(this.cmbDersOgrenci_SelectedIndexChanged);
            // 
            // cmbProjeOgrenci
            // 
            this.cmbProjeOgrenci.FormattingEnabled = true;
            this.cmbProjeOgrenci.Location = new System.Drawing.Point(419, 99);
            this.cmbProjeOgrenci.Name = "cmbProjeOgrenci";
            this.cmbProjeOgrenci.Size = new System.Drawing.Size(108, 21);
            this.cmbProjeOgrenci.TabIndex = 2;
            this.cmbProjeOgrenci.SelectedIndexChanged += new System.EventHandler(this.cmbProjeOgrenci_SelectedIndexChanged);
            // 
            // cmbHaftaOgrenci
            // 
            this.cmbHaftaOgrenci.FormattingEnabled = true;
            this.cmbHaftaOgrenci.Location = new System.Drawing.Point(419, 137);
            this.cmbHaftaOgrenci.Name = "cmbHaftaOgrenci";
            this.cmbHaftaOgrenci.Size = new System.Drawing.Size(108, 21);
            this.cmbHaftaOgrenci.TabIndex = 2;
            this.cmbHaftaOgrenci.SelectedIndexChanged += new System.EventHandler(this.cmbHaftaOgrenci_SelectedIndexChanged);
            // 
            // dgvOgrenciBilgileri
            // 
            this.dgvOgrenciBilgileri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOgrenciBilgileri.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvOgrenciBilgileri.Location = new System.Drawing.Point(0, 236);
            this.dgvOgrenciBilgileri.Name = "dgvOgrenciBilgileri";
            this.dgvOgrenciBilgileri.Size = new System.Drawing.Size(800, 214);
            this.dgvOgrenciBilgileri.TabIndex = 3;
            this.dgvOgrenciBilgileri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciBilgileri_CellClick);
            this.dgvOgrenciBilgileri.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciBilgileri_CellContentClick);
            this.dgvOgrenciBilgileri.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciBilgileri_CellDoubleClick);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(104, 107);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(100, 20);
            this.txtAciklama.TabIndex = 4;
            // 
            // txtDosyaYol
            // 
            this.txtDosyaYol.Location = new System.Drawing.Point(104, 138);
            this.txtDosyaYol.Name = "txtDosyaYol";
            this.txtDosyaYol.Size = new System.Drawing.Size(100, 20);
            this.txtDosyaYol.TabIndex = 4;
            // 
            // btnDosyaSec
            // 
            this.btnDosyaSec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnDosyaSec.Location = new System.Drawing.Point(230, 140);
            this.btnDosyaSec.Name = "btnDosyaSec";
            this.btnDosyaSec.Size = new System.Drawing.Size(75, 23);
            this.btnDosyaSec.TabIndex = 5;
            this.btnDosyaSec.Text = "SEÇ";
            this.btnDosyaSec.UseVisualStyleBackColor = false;
            this.btnDosyaSec.Click += new System.EventHandler(this.btnDosyaSec_Click);
            // 
            // btnAciklamaKaydet
            // 
            this.btnAciklamaKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAciklamaKaydet.Location = new System.Drawing.Point(230, 107);
            this.btnAciklamaKaydet.Name = "btnAciklamaKaydet";
            this.btnAciklamaKaydet.Size = new System.Drawing.Size(75, 23);
            this.btnAciklamaKaydet.TabIndex = 5;
            this.btnAciklamaKaydet.Text = "KAYDET";
            this.btnAciklamaKaydet.UseVisualStyleBackColor = false;
            this.btnAciklamaKaydet.Click += new System.EventHandler(this.btnAciklamaKaydet_Click);
            // 
            // btnListele
            // 
            this.btnListele.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnListele.Location = new System.Drawing.Point(349, 197);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(75, 23);
            this.btnListele.TabIndex = 6;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.BackColor = System.Drawing.Color.White;
            this.lblAciklama.Location = new System.Drawing.Point(32, 112);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(50, 13);
            this.lblAciklama.TabIndex = 7;
            this.lblAciklama.Text = "Açıklama";
            this.lblAciklama.Click += new System.EventHandler(this.lblAciklama_Click);
            // 
            // lbldoyayolu
            // 
            this.lbldoyayolu.AutoSize = true;
            this.lbldoyayolu.BackColor = System.Drawing.Color.White;
            this.lbldoyayolu.Location = new System.Drawing.Point(32, 145);
            this.lbldoyayolu.Name = "lbldoyayolu";
            this.lbldoyayolu.Size = new System.Drawing.Size(61, 13);
            this.lbldoyayolu.TabIndex = 7;
            this.lbldoyayolu.Text = "Dosya Yolu";
            // 
            // ogrencigiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbldoyayolu);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnAciklamaKaydet);
            this.Controls.Add(this.btnDosyaSec);
            this.Controls.Add(this.txtDosyaYol);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.dgvOgrenciBilgileri);
            this.Controls.Add(this.cmbHaftaOgrenci);
            this.Controls.Add(this.cmbProjeOgrenci);
            this.Controls.Add(this.cmbDersOgrenci);
            this.Controls.Add(this.lblHaftaOgrenci);
            this.Controls.Add(this.lblProjeOgrenci);
            this.Controls.Add(this.lblDersOgrenci);
            this.Controls.Add(this.lblhos);
            this.Name = "ogrencigiris";
            this.Text = "ogrencigiris";
            this.Load += new System.EventHandler(this.ogrencigiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciBilgileri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblhos;
        private System.Windows.Forms.Label lblDersOgrenci;
        private System.Windows.Forms.Label lblProjeOgrenci;
        private System.Windows.Forms.Label lblHaftaOgrenci;
        private System.Windows.Forms.ComboBox cmbDersOgrenci;
        private System.Windows.Forms.ComboBox cmbProjeOgrenci;
        private System.Windows.Forms.ComboBox cmbHaftaOgrenci;
        private System.Windows.Forms.DataGridView dgvOgrenciBilgileri;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.TextBox txtDosyaYol;
        private System.Windows.Forms.Button btnDosyaSec;
        private System.Windows.Forms.Button btnAciklamaKaydet;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Label lbldoyayolu;
    }
}