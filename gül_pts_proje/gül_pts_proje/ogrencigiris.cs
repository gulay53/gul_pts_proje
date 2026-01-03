using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Mysqlx.Resultset;
using MySqlX.XDevAPI.Relational;
using System.Data.OleDb;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace gül_zeh_proje
{
    public partial class ogrencigiris : Form
    {
        private int _ogrenciID;
        public ogrencigiris(int ogrenciID)
        {
            InitializeComponent();
            _ogrenciID = ogrenciID;
        }
        MySqlConnection baglanti = new MySqlConnection("server=localhost;database=ptss;Uid=root");
        int seciliGelisimID = 0;
        string seciliDosyaYolu = "";
        string seciliDosyaYoluYeni = "";



        void ListeleOgrenciProjeleri()
        {
            try
            {
                if (baglanti.State != ConnectionState.Open)
                    baglanti.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(@"
            SELECT g.id, g.aciklama, g.dosyayolu, g.gnot, g.donut,
                   p.projeAdi, p.yönerge, g.hafta
            FROM gelisimNotlari g
            INNER JOIN proje p ON g.projeID = p.idproje
            WHERE g.ogrenciID = @ogrID",
                    baglanti);
                da.SelectCommand.Parameters.AddWithValue("@ogrID", _ogrenciID);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOgrenciBilgileri.DataSource = dt;

                // Gizlemek istediğin kolonlar varsa
                if (dgvOgrenciBilgileri.Columns.Contains("id"))
                    dgvOgrenciBilgileri.Columns["id"].Visible = false;
            }
            finally
            {
                if (baglanti.State != ConnectionState.Closed)
                    baglanti.Close();
            
            }
        }
            void DersleriYukle()
            {
                try
                {
                    baglanti.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(
                        "SELECT d.idders, d.dersAdi " +
                        "FROM ders d " +
                        "INNER JOIN ogrenci_ders od ON d.idders = od.idders " +
                        "WHERE od.idogrenci = @ogrID", baglanti);
                    da.SelectCommand.Parameters.AddWithValue("@ogrID", _ogrenciID);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbDersOgrenci.DisplayMember = "dersAdi";
                    cmbDersOgrenci.ValueMember = "idders";
                    cmbDersOgrenci.DataSource = dt;
                    cmbDersOgrenci.SelectedIndex = -1;
                }
                finally { baglanti.Close(); }
            }
        
            void Listele()
        {
                try
                {
                    if (baglanti.State != ConnectionState.Open)
                        baglanti.Open();

                    string sorgu = @"
            SELECT 
                g.id AS idgelisim,
                o.ogrenciAdi,
                o.ogrencisoyadi,
                g.aciklama,
                g.gnot,
                g.donut,
                g.dosyayolu,
                p.projeAdi,
                p.yönerge,
                p.dosya,
                g.hafta,
                d.dersAdi
            FROM gelisimNotlari g
            INNER JOIN ogrenci o ON g.ogrenciID = o.idogrenci
            INNER JOIN proje p ON g.projeID = p.idproje
            INNER JOIN ders d ON p.dersID = d.idders
            WHERE g.ogrenciID = @ogrID";

                    MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                    da.SelectCommand.Parameters.AddWithValue("@ogrID", _ogrenciID);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvOgrenciBilgileri.DataSource = dt;

                    if (dgvOgrenciBilgileri.Columns.Contains("idgelisim"))
                        dgvOgrenciBilgileri.Columns["idgelisim"].Visible = false;
                }
                finally
                {
                    if (baglanti.State != ConnectionState.Closed)
                        baglanti.Close();
                }



            }



        // Ders/Proje/Hafta seçilince filtreli listele
        void ListeleSecilenProje()
        {
            if (cmbDersOgrenci.SelectedIndex == -1 ||
                cmbProjeOgrenci.SelectedIndex == -1 ||
                cmbHaftaOgrenci.SelectedIndex == -1)
                return;

            try
            {
                if (baglanti.State != ConnectionState.Open)
                    baglanti.Open();

                string sorgu = @"
            SELECT 
                g.id AS idgelisim,
                o.ogrenciAdi,
                o.ogrencisoyadi,
                g.aciklama,
                g.gnot,
                g.donut,
                g.dosyayolu,
                p.projeAdi,
                p.yönerge,
                p.dosya,
                g.hafta,
                d.dersAdi
            FROM gelisimNotlari g
            INNER JOIN ogrenci o ON g.ogrenciID = o.idogrenci
            INNER JOIN proje p ON g.projeID = p.idproje
            INNER JOIN ders d ON p.dersID = d.idders
            WHERE g.ogrenciID = @ogrID
              AND g.projeID = @projeID
              AND g.hafta = @hafta
              AND d.idders = @dersID";

                MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@ogrID", _ogrenciID);
                da.SelectCommand.Parameters.AddWithValue("@projeID", cmbProjeOgrenci.SelectedValue);
                da.SelectCommand.Parameters.AddWithValue("@hafta", cmbHaftaOgrenci.SelectedValue);
                da.SelectCommand.Parameters.AddWithValue("@dersID", cmbDersOgrenci.SelectedValue);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOgrenciBilgileri.DataSource = dt;

                if (dgvOgrenciBilgileri.Columns.Contains("idgelisim"))
                    dgvOgrenciBilgileri.Columns["idgelisim"].Visible = false;
            }
            finally
            {
                if (baglanti.State != ConnectionState.Closed)
                    baglanti.Close();
            }
        }

        private void ogrencigiris_Load(object sender, EventArgs e)
        {
            {

                MySqlConnection baglanti = new MySqlConnection(
                    "server=localhost;database=ptss;Uid=root");

                try
                {
                    baglanti.Open();
                    MySqlCommand komut = new MySqlCommand("SELECT ogrenciAdi,ogrencisoyadi FROM ogrenci WHERE idogrenci=@id", baglanti);

                    komut.Parameters.AddWithValue("@id", _ogrenciID);

                    MySqlDataReader dr = komut.ExecuteReader();
                    if (dr.Read())
                    {
                        lblhos.Text = "Hoşgeldin " + dr["ogrenciAdi"].ToString() + " " + dr["ogrencisoyadi"].ToString();

                    }
                }
                finally
                {
                    baglanti.Close();
                } // Dersleri yükle
               DersleriYukle();

                // Haftaları yükle
                DataTable haftalar = new DataTable();
                haftalar.Columns.Add("hafta", typeof(int));
                for (int i = 1; i <= 16; i++)
                    haftalar.Rows.Add(i);

                cmbHaftaOgrenci.DisplayMember = "hafta";
                cmbHaftaOgrenci.ValueMember = "hafta";
                cmbHaftaOgrenci.DataSource = haftalar;
                cmbHaftaOgrenci.SelectedIndex = -1;

            }

        }



        private void lblhos_Click(object sender, EventArgs e)
        {

        }

        private void cmbDersOgrenci_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbDersOgrenci.SelectedIndex == -1) return;

            try
            {
                MySqlDataAdapter da = new MySqlDataAdapter(@"
            SELECT p.idproje, p.projeAdi
            FROM proje p
            INNER JOIN ders d ON p.dersID = d.idders
            INNER JOIN ogrenci_ders od ON d.idders = od.idders
            INNER JOIN ogrenci o ON od.idogrenci = o.idogrenci
            WHERE o.idogrenci = @ogrenciID
              AND d.idders = @dersID",
                    baglanti);

                da.SelectCommand.Parameters.AddWithValue("@ogrenciID", _ogrenciID);
                da.SelectCommand.Parameters.AddWithValue("@dersID", cmbDersOgrenci.SelectedValue);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbProjeOgrenci.DisplayMember = "projeAdi";
                cmbProjeOgrenci.ValueMember = "idproje";
                cmbProjeOgrenci.DataSource = dt;
                cmbProjeOgrenci.SelectedIndex = -1; // başta seçili olmasın
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void cmbProjeOgrenci_SelectedIndexChanged(object sender, EventArgs e)
        {

            ListeleSecilenProje();
        }

        private void cmbHaftaOgrenci_SelectedIndexChanged(object sender, EventArgs e)
        {

            ListeleSecilenProje();
        }



        private void dgvOgrenciBilgileri_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            object val = dgvOgrenciBilgileri.Rows[e.RowIndex].Cells["dosyayolu"].Value;

            if (val == DBNull.Value || val == null || val.ToString().Trim() == "")
            {
                MessageBox.Show("Öğrenci henüz dosya yüklememiş");
                return;
            }

            string yol = val.ToString();
            if (System.IO.File.Exists(yol))
                System.Diagnostics.Process.Start(yol);
            else
                MessageBox.Show("Dosya bulunamadı");
        }
      
        private void btnDosyaSec_Click(object sender, EventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Tüm Dosyalar|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                seciliDosyaYoluYeni = ofd.FileName;
                txtDosyaYol.Text = System.IO.Path.GetFileName(seciliDosyaYoluYeni);
            }
        }

           
        

        private void btnAciklamaKaydet_Click(object sender, EventArgs e)
        {
         

            if (seciliGelisimID == 0)
            {
                MessageBox.Show("Lütfen bir proje seçin.");
                return;
            }

            try
            {
                baglanti.Open();

                MySqlCommand komut = new MySqlCommand(@"
            UPDATE gelisimNotlari
            SET aciklama = @aciklama,
                dosyayolu = @dosya
            WHERE id = @id", baglanti);

                komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
            
                komut.Parameters.AddWithValue("@dosya",
                    string.IsNullOrEmpty(seciliDosyaYoluYeni) ? seciliDosyaYolu : seciliDosyaYoluYeni);
                komut.Parameters.AddWithValue("@id", seciliGelisimID);

                komut.ExecuteNonQuery();

                MessageBox.Show("Açıklama ve dosya kaydedildi ✅");

               
                ListeleOgrenciProjeleri();

                txtAciklama.Clear();
                txtDosyaYol.Text = "";
                seciliDosyaYoluYeni = "";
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
           
        

        private void dgvOgrenciBilgileri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvOgrenciBilgileri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvOgrenciBilgileri.Rows[e.RowIndex];

            // Gelisim ID
            seciliGelisimID = row.Cells["idgelisim"].Value != DBNull.Value
                ? Convert.ToInt32(row.Cells["idgelisim"].Value)
                : 0;

            // Açıklama
            txtAciklama.Text = row.Cells["aciklama"].Value != DBNull.Value
                ? row.Cells["aciklama"].Value.ToString()
                : "";

            // Dosya yolu
            seciliDosyaYolu = row.Cells["dosyayolu"].Value != DBNull.Value
                ? row.Cells["dosyayolu"].Value.ToString()
                : "";
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void lblAciklama_Click(object sender, EventArgs e)
        {

        }

        private void lblProjeOgrenci_Click(object sender, EventArgs e)
        {

        }

        private void lblHaftaOgrenci_Click(object sender, EventArgs e)
        {

        }
    }
    }



    
    


    

