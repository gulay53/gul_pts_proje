namespace gül_zeh_proje
{
    partial class Form1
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
            this.btngrs = new System.Windows.Forms.Button();
            this.lblkullaniciadi = new System.Windows.Forms.Label();
            this.lblsifre = new System.Windows.Forms.Label();
            this.lblyetki = new System.Windows.Forms.Label();
            this.txtkullaniciadi = new System.Windows.Forms.TextBox();
            this.txtsifre = new System.Windows.Forms.TextBox();
            this.rbogretmen = new System.Windows.Forms.RadioButton();
            this.rbogrenci = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // btngrs
            // 
            this.btngrs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btngrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btngrs.ForeColor = System.Drawing.Color.Black;
            this.btngrs.Location = new System.Drawing.Point(299, 248);
            this.btngrs.Name = "btngrs";
            this.btngrs.Size = new System.Drawing.Size(102, 39);
            this.btngrs.TabIndex = 0;
            this.btngrs.Text = "GİRİŞ";
            this.btngrs.UseVisualStyleBackColor = false;
            this.btngrs.Click += new System.EventHandler(this.btngrs_Click);
            // 
            // lblkullaniciadi
            // 
            this.lblkullaniciadi.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lblkullaniciadi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblkullaniciadi.ForeColor = System.Drawing.Color.Black;
            this.lblkullaniciadi.Location = new System.Drawing.Point(130, 91);
            this.lblkullaniciadi.Name = "lblkullaniciadi";
            this.lblkullaniciadi.Size = new System.Drawing.Size(100, 24);
            this.lblkullaniciadi.TabIndex = 1;
            this.lblkullaniciadi.Text = "Kullanıcı Adı";
            this.lblkullaniciadi.Click += new System.EventHandler(this.lblkullaniciadi_Click);
            // 
            // lblsifre
            // 
            this.lblsifre.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lblsifre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblsifre.Location = new System.Drawing.Point(130, 135);
            this.lblsifre.Name = "lblsifre";
            this.lblsifre.Size = new System.Drawing.Size(100, 24);
            this.lblsifre.TabIndex = 1;
            this.lblsifre.Text = "Şifre";
            this.lblsifre.Click += new System.EventHandler(this.lblsifre_Click);
            // 
            // lblyetki
            // 
            this.lblyetki.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblyetki.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.lblyetki.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblyetki.Location = new System.Drawing.Point(130, 186);
            this.lblyetki.Name = "lblyetki";
            this.lblyetki.Size = new System.Drawing.Size(100, 24);
            this.lblyetki.TabIndex = 1;
            this.lblyetki.Text = "Yetki";
            this.lblyetki.Click += new System.EventHandler(this.lblyetki_Click);
            // 
            // txtkullaniciadi
            // 
            this.txtkullaniciadi.Location = new System.Drawing.Point(253, 91);
            this.txtkullaniciadi.Name = "txtkullaniciadi";
            this.txtkullaniciadi.Size = new System.Drawing.Size(100, 20);
            this.txtkullaniciadi.TabIndex = 2;
            // 
            // txtsifre
            // 
            this.txtsifre.Location = new System.Drawing.Point(253, 135);
            this.txtsifre.Name = "txtsifre";
            this.txtsifre.Size = new System.Drawing.Size(100, 20);
            this.txtsifre.TabIndex = 2;
            // 
            // rbogretmen
            // 
            this.rbogretmen.AutoSize = true;
            this.rbogretmen.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.rbogretmen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbogretmen.Location = new System.Drawing.Point(253, 186);
            this.rbogretmen.Name = "rbogretmen";
            this.rbogretmen.Size = new System.Drawing.Size(98, 24);
            this.rbogretmen.TabIndex = 3;
            this.rbogretmen.TabStop = true;
            this.rbogretmen.Text = "Öğretmen";
            this.rbogretmen.UseVisualStyleBackColor = false;
            // 
            // rbogrenci
            // 
            this.rbogrenci.AutoSize = true;
            this.rbogrenci.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.rbogrenci.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rbogrenci.Location = new System.Drawing.Point(364, 186);
            this.rbogrenci.Name = "rbogrenci";
            this.rbogrenci.Size = new System.Drawing.Size(82, 24);
            this.rbogrenci.TabIndex = 3;
            this.rbogrenci.TabStop = true;
            this.rbogrenci.Text = "Öğrenci";
            this.rbogrenci.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.rbogrenci);
            this.Controls.Add(this.rbogretmen);
            this.Controls.Add(this.txtsifre);
            this.Controls.Add(this.txtkullaniciadi);
            this.Controls.Add(this.lblyetki);
            this.Controls.Add(this.lblsifre);
            this.Controls.Add(this.lblkullaniciadi);
            this.Controls.Add(this.btngrs);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btngrs;
        private System.Windows.Forms.Label lblkullaniciadi;
        private System.Windows.Forms.Label lblsifre;
        private System.Windows.Forms.Label lblyetki;
        private System.Windows.Forms.TextBox txtkullaniciadi;
        private System.Windows.Forms.TextBox txtsifre;
        private System.Windows.Forms.RadioButton rbogretmen;
        private System.Windows.Forms.RadioButton rbogrenci;
    }
}

