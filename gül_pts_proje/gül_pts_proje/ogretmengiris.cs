using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;



namespace gül_zeh_proje
{
    public partial class ogretmengiris : Form
    {
        public int ogretmenID;
        MySqlConnection baglanti = new MySqlConnection("server=localhost;database=ptss;Uid=root");
        public ogretmengiris(int _ogretmenID)
        {
            InitializeComponent();
            ogretmenID = _ogretmenID;


        }
        int seciliProjeID = 0;
        int seciliGelisimID = 0;
        string seciliDosyaYolu = "";


        void FormuTemizle()
        {
            txtProjeAdi.Clear();
            txtYonerge.Clear();

            cmbSinif.SelectedIndex = -1;
            cmbDers.SelectedIndex = -1;

            dgvProjeler.ClearSelection();
        }
        void NotFormuTemizle()
        {
            txtNot.Clear();
            txtDonut.Clear();

            seciliGelisimID = 0;
            seciliDosyaYolu = "";
            dtpTeslimTarihi.Value = DateTime.Now;

            dgvNotlar.ClearSelection();
        }

        void YeniProjeModu()
        {
            seciliProjeID = 0;

            txtProjeAdi.Clear();
            txtYonerge.Clear();

            dgvProjeler.ClearSelection();
        }


        void SiniflariYukle(ComboBox cmb)
        {
        
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT DISTINCT sınıf_sube FROM ogrenci",
                    baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmb.DisplayMember = "sınıf_sube";
                cmb.ValueMember = "sınıf_sube";
                cmb.DataSource = dt;
                cmb.SelectedIndex = -1;
            }

        
        void ProjeleriListele()
        {
                MySqlDataAdapter da = new MySqlDataAdapter(@"
        SELECT p.idproje, p.projeAdi, d.dersAdi, p.yönerge
        FROM proje p
        INNER JOIN ders d ON p.dersID = d.idders
        WHERE p.ogretmenID = @ogrt",
                baglanti);

            da.SelectCommand.Parameters.AddWithValue("@ogrt", ogretmenID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvProjeler.DataSource = dt;
            dgvProjeler.Columns["idproje"].Visible = false;
        }
        void NotlariListele()
{
    if (cmbNotProje.SelectedIndex == -1 || cmbNotHafta.SelectedIndex == -1)
    {
        dgvNotlar.DataSource = null;
        return;
    }

    MySqlDataAdapter da = new MySqlDataAdapter(@"
        SELECT 
            g.id AS idgelisim,
            o.ogrenciAdi,
            o.ogrencisoyadi,
            p.projeAdi,
            g.dosyayolu,
            g.gnot,
            g.donut,
            g.hafta,
            g.aciklama,
            p.ttarihi
        FROM gelisimNotlari g
        INNER JOIN ogrenci o ON g.ogrenciID = o.idogrenci
        INNER JOIN proje p ON g.projeID = p.idproje
        WHERE g.projeID = @pid
          AND g.hafta = @hafta",
        baglanti);

    da.SelectCommand.Parameters.AddWithValue("@pid", cmbNotProje.SelectedValue);
    da.SelectCommand.Parameters.AddWithValue("@hafta", cmbNotHafta.SelectedValue);

    DataTable dt = new DataTable();
    da.Fill(dt);

    dgvNotlar.DataSource = dt;

    if (dgvNotlar.Columns.Contains("idgelisim"))
        dgvNotlar.Columns["idgelisim"].Visible = false;
}


        void ProjeleriListele_Sinif_Ders()
        {
            if (cmbSinif.SelectedIndex == -1 || cmbDers.SelectedIndex == -1)
            {
                dgvProjeler.DataSource = null;
                return;
            }

            MySqlDataAdapter da = new MySqlDataAdapter(@"
        SELECT p.idproje, p.projeAdi, d.dersAdi, p.yönerge
        FROM proje p
        INNER JOIN ders d ON p.dersID = d.idders
        WHERE p.ogretmenID = @ogrt
          AND p.dersID = @ders
    ", baglanti);

            da.SelectCommand.Parameters.AddWithValue("@ogrt", ogretmenID);
            da.SelectCommand.Parameters.AddWithValue("@ders", cmbDers.SelectedValue);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvProjeler.DataSource = dt;

            if (dgvProjeler.Columns.Contains("idproje"))
                dgvProjeler.Columns["idproje"].Visible = false;
        }
        void HaftalariYukle()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("hafta", typeof(int));

            for (int i = 1; i <= 16; i++)
                dt.Rows.Add(i);

            cmbNotHafta.DisplayMember = "hafta";
            cmbNotHafta.ValueMember = "hafta";
            cmbNotHafta.DataSource = dt;
            cmbNotHafta.SelectedIndex = -1;
        }




        private void ogretmengiris_Load(object sender, EventArgs e)
        {
            SiniflariYukle(cmbSinif);

            SiniflariYukle(cmbNotSinif);
            HaftalariYukle();
            // ProjeleriListele();
            dgvProjeler.DataSource = null;
        }
        private void cmbSinif_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbSinif.SelectedIndex == -1) return;

            MySqlDataAdapter da = new MySqlDataAdapter(@"
        SELECT DISTINCT d.idders, d.dersAdi
        FROM ders d
        INNER JOIN ogrenci_ders od ON d.idders = od.idders
        INNER JOIN ogrenci o ON od.idogrenci = o.idogrenci
        WHERE o.sınıf_sube = @sinif AND d.ogrtID = @ogrtID",
                baglanti);

            da.SelectCommand.Parameters.AddWithValue("@sinif", cmbSinif.SelectedValue);
            da.SelectCommand.Parameters.AddWithValue("@ogrtID", ogretmenID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbDers.DisplayMember = "dersAdi";
            cmbDers.ValueMember = "idders";
            cmbDers.DataSource = dt;
        }

        private void btnProjeEkle_Click(object sender, EventArgs e)
        {
            

            if (seciliProjeID != 0)
            {
                MessageBox.Show("Güncelleme için Güncelle butonunu kullanın");
                return;
            }

            if (cmbDers.SelectedIndex == -1 || txtProjeAdi.Text == "")
            {
                MessageBox.Show("Eksik bilgi var");
                return;
            }

            MySqlCommand komut = new MySqlCommand(@"
        INSERT INTO proje
        (projeAdi, ogretmenID, dersID, yönerge,ttarihi)
        VALUES
        (@adi, @ogrt, @ders, @yonerge,@ttarih)",
                baglanti);

            komut.Parameters.AddWithValue("@adi", txtProjeAdi.Text);
            komut.Parameters.AddWithValue("@ogrt", ogretmenID);
            komut.Parameters.AddWithValue("@ders", cmbDers.SelectedValue);
            komut.Parameters.AddWithValue("@yonerge", txtYonerge.Text);
            komut.Parameters.AddWithValue("@ttarih", dtpTeslimTarihi.Text);

            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Proje eklendi");

            ProjeleriListele_Sinif_Ders();
            YeniProjeModu();



        }

        
        private void btnListele_Click(object sender, EventArgs e)
        {

            ProjeleriListele();
            FormuTemizle();

        }

        private void btnProjeGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliProjeID == 0)
            {
                MessageBox.Show("Lütfen güncellenecek projeyi seçin");
                return;
            }

            if (txtProjeAdi.Text == "" || cmbDers.SelectedIndex == -1)
            {
                MessageBox.Show("Eksik bilgi var");
                return;
            }

            MySqlCommand komut = new MySqlCommand(@"
        UPDATE proje
        SET 
            projeAdi = @adi,
            dersID = @ders,
            yönerge = @yonerge,
           ttarihi = @ttarih
        WHERE idproje = @id",
                baglanti);

            komut.Parameters.AddWithValue("@adi", txtProjeAdi.Text);
            komut.Parameters.AddWithValue("@ders", cmbDers.SelectedValue);
            komut.Parameters.AddWithValue("@yonerge", txtYonerge.Text);
            komut.Parameters.AddWithValue("@ttarih", dtpTeslimTarihi.Value);
            komut.Parameters.AddWithValue("@id", seciliProjeID);


            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Proje güncellendi ✅");

            ProjeleriListele_Sinif_Ders();
            YeniProjeModu();
        }
        private void cmbDers_SelectedIndexChanged(object sender, EventArgs e)
        {

            ProjeleriListele_Sinif_Ders();
        }

        private void btnProjeSil_Click(object sender, EventArgs e)
        { 
            if (seciliProjeID == 0)
            {
                MessageBox.Show("Lütfen silinecek projeyi seçin");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Bu projeyi silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap == DialogResult.No) return;

            MySqlCommand komut = new MySqlCommand(
                "DELETE FROM proje WHERE idproje=@id",
                baglanti);

            komut.Parameters.AddWithValue("@id", seciliProjeID);

            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Proje silindi 🗑️");

            ProjeleriListele_Sinif_Ders();
            FormuTemizle();
            seciliProjeID = 0;
        }



        private void dgvProjeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvProjeler.Rows[e.RowIndex];

            // Seçili proje ID
            seciliProjeID = Convert.ToInt32(row.Cells["idproje"].Value);

            // Proje adı
            txtProjeAdi.Text = row.Cells["projeAdi"].Value?.ToString();

            // Yönerge (NULL güvenli)
            txtYonerge.Text = row.Cells["yönerge"].Value?.ToString();

            // Teslim tarihi (NULL kontrolü)
            if (row.Cells["ttarihi"].Value != DBNull.Value)
                dtpTeslimTarihi.Value = Convert.ToDateTime(row.Cells["ttarihi"].Value);
            else
                dtpTeslimTarihi.Value = DateTime.Now;

            // Ders seçimi (Text yerine Value)
            if (row.Cells["dersID"].Value != DBNull.Value)
                cmbDers.SelectedValue = row.Cells["dersID"].Value;
        

      }
//notlar bölümü
        private void cmbNotSinif_SelectedIndexChanged(object sender, EventArgs e)
        {

 if (cmbNotSinif.SelectedIndex == -1) return;

            NotFormuTemizle();
            dgvNotlar.DataSource = null;

            MySqlDataAdapter da = new MySqlDataAdapter(@"
        SELECT DISTINCT p.idproje, p.projeAdi
        FROM proje p
        INNER JOIN ders d ON p.dersID = d.idders
        INNER JOIN ogrenci_ders od ON d.idders = od.idders
        INNER JOIN ogrenci o ON od.idogrenci = o.idogrenci
        WHERE o.sınıf_sube = @sinif AND p.ogretmenID = @ogrt",
                baglanti);

            da.SelectCommand.Parameters.AddWithValue("@sinif", cmbNotSinif.SelectedValue);
            da.SelectCommand.Parameters.AddWithValue("@ogrt", ogretmenID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbNotProje.DisplayMember = "projeAdi";
            cmbNotProje.ValueMember = "idproje";
            cmbNotProje.DataSource = dt;
            cmbNotProje.SelectedIndex = -1; 
        }
        

        private void cmbNotProje_SelectedIndexChanged(object sender, EventArgs e)
        {
       
            NotlariListele();
            NotFormuTemizle();
        }

        private void dgvNotlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvNotlar.Rows[e.RowIndex];

            // idgelisim güvenli okuma
            if (row.Cells["idgelisim"].Value != DBNull.Value)
                seciliGelisimID = Convert.ToInt32(row.Cells["idgelisim"].Value);
            else
                seciliGelisimID = 0;

            // dosyayolu DBNull kontrolü
            if (row.Cells["dosyayolu"].Value != DBNull.Value)
                seciliDosyaYolu = row.Cells["dosyayolu"].Value.ToString();
            else
                seciliDosyaYolu = "";

            // not ve dönüt (zaten güvenli ama netleştirdik)
            txtNot.Text = row.Cells["gnot"].Value != DBNull.Value
                ? row.Cells["gnot"].Value.ToString()
                : "";

            txtDonut.Text = row.Cells["donut"].Value != DBNull.Value
                ? row.Cells["donut"].Value.ToString()
                : "";
        }

        private void dgvNotlar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
          if (e.RowIndex < 0) return;

            object val = dgvNotlar.Rows[e.RowIndex].Cells["dosyayolu"].Value;

            if (val == DBNull.Value || val == null || val.ToString().Trim() == "")
            {
                MessageBox.Show("Bu öğrenci henüz dosya yüklememiş");
                return;
            }

            string yol = val.ToString();

            if (System.IO.File.Exists(yol))
            {
                System.Diagnostics.Process.Start(yol);
            }
            else
            {
                MessageBox.Show("Dosya bulunamadı");
            }
        }

        

        private void btnNotKaydet_Click(object sender, EventArgs e)
        {
      
            if (seciliGelisimID == 0)
            {
                MessageBox.Show("Öğrenci seçiniz");
                return;
            }

            MySqlCommand cmd = new MySqlCommand(@"
        UPDATE gelisimNotlari
        SET 
            gnot = @not,
            donut = @donut
            
        WHERE id = @id",
                baglanti);

            cmd.Parameters.AddWithValue("@not", txtNot.Text);
            cmd.Parameters.AddWithValue("@donut", txtDonut.Text);
            cmd.Parameters.AddWithValue("@id", seciliGelisimID);

            baglanti.Open();
            cmd.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Not kaydedildi ✅");

            NotlariListele();
            NotFormuTemizle();
        }

      

        private void cmbNotHafta_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbNotHafta.SelectedIndex == -1) return;

            NotlariListele();
            NotFormuTemizle();
        }

        private void btnOgrenciEkle_Click(object sender, EventArgs e)
        {
       
            if (txtOgrAdi.Text == "" || txtOgrSoyad.Text == "" ||
                txtOgrNo.Text == "" || txtSifre.Text == "" ||
                cmbSinif.SelectedIndex == -1)
            {
                MessageBox.Show("Tüm alanları doldurun");
                return;
            }

            MySqlCommand komut = new MySqlCommand(@"
        INSERT INTO ogrenci
        (ogrenciAdi, ogrencisoyadi, ogrNo, sinif_sube, sifre)
        VALUES
        (@adi, @soyad, @no, @sinif, @sifre)", baglanti);

            komut.Parameters.AddWithValue("@adi", txtOgrAdi.Text);
            komut.Parameters.AddWithValue("@soyad", txtOgrSoyad.Text);
            komut.Parameters.AddWithValue("@no", txtOgrNo.Text);
            komut.Parameters.AddWithValue("@sinif", cmbOgrSinif.Text);
            komut.Parameters.AddWithValue("@sifre", txtSifre.Text);

            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Öğrenci eklendi ✅");

            txtOgrAdi.Clear();
            txtOgrSoyad.Clear();
            txtOgrNo.Clear();
            txtSifre.Clear();
            cmbOgrSinif.SelectedIndex = -1;
        }
        string excelYol = "";
        private void btnExcelSec_Click(object sender, EventArgs e)
        {
           


            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel Dosyaları|*.xlsx;*.xls";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                excelYol = ofd.FileName;
                txtExcelYol.Text = excelYol;
            }
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
       
            if (string.IsNullOrEmpty(excelYol))
            {
                MessageBox.Show("Önce Excel dosyası seçin");
                return;
            }

            string connStr =
                "Provider=Microsoft.ACE.OLEDB.12.0;" +
                "Data Source=" + excelYol + ";" +
                "Extended Properties='Excel 12.0 Xml;HDR=YES;'";

            OleDbConnection excelBaglanti = new OleDbConnection(connStr);
            DataTable dt = new DataTable();

            try
            {
                excelBaglanti.Open();

                OleDbDataAdapter da =
                    new OleDbDataAdapter("SELECT * FROM [Sayfa1$]", excelBaglanti);

                da.Fill(dt);
                excelBaglanti.Close();

                baglanti.Open();

                foreach (DataRow row in dt.Rows)
                {
                    MySqlCommand komut = new MySqlCommand(@"
                INSERT INTO ogrenci
                (ogrenciAdi, ogrencisoyadi, sınıf_sube, sifre)
                VALUES
                (@adi, @soyadi, @sinif, @sifre)", baglanti);

                    komut.Parameters.AddWithValue("@adi", row["ogrenciAdi"].ToString());
                    komut.Parameters.AddWithValue("@soyadi", row["ogrencisoyadi"].ToString());
                    komut.Parameters.AddWithValue("@sinif", row["sınıf_sube"].ToString());
                    komut.Parameters.AddWithValue("@sifre", row["sifre"].ToString());

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Excel’den öğrenciler başarıyla aktarıldı ✅");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

    }
}














