using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace gül_zeh_proje
{
    public partial class Form1 : Form
   
        {
           MySqlConnection baglanti = new MySqlConnection("server=localhost;database=ptss;Uid=root");
            public Form1()
            {
                InitializeComponent();



            }
        private void Form1_Load(object sender, EventArgs e)
        {

        }




        private void btngrs_Click(object sender, EventArgs e)

        {

            string kullanici = txtkullaniciadi.Text;
                string sifre = txtsifre.Text;
                if (rbogrenci.Checked)
                {
                    ogrenci(kullanici, sifre);

                }
                else if (rbogretmen.Checked)
                {
                    ogretmen(kullanici, sifre);
                }
                else
                {
                    MessageBox.Show("Lütfen öğrenci veya öğretmen seçin");
                }
            }
            void ogrenci(string ad, string sifre)
            {

                MySqlConnection baglanti = new MySqlConnection("server=localhost;database=ptss;Uid=root");
                try
                {
                    baglanti.Open();
                    MySqlCommand komut = new MySqlCommand("Select * from ogrenci where ogrenciAdi=@ogrenciAdi AND sifre=@sifre", baglanti);
                    komut.Parameters.AddWithValue("@ogrenciAdi", ad);
                    komut.Parameters.AddWithValue("@sifre", sifre);
                    MySqlDataReader dr = komut.ExecuteReader();
                    if (dr.Read())
                    {
                       // MessageBox.Show("Öğrenci Girişi başarılı");
                        // int ogrenciID = 0;

                        int ogrenciID = Convert.ToInt32(dr["idogrenci"]);
                        dr.Close();
                    // baglanti.Close();
                    ogrencigiris o = new ogrencigiris(ogrenciID);
                        o.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Öğrenci adı ve şifre yanlış");
                    }
                }
                finally
                {
                    baglanti.Close();
                }
            }

            void ogretmen(string ad, string sifre)
            {
                try
                {
                    baglanti.Open();
                   MySqlCommand komut = new MySqlCommand("Select * from ogretmen where kadi=@kadi AND sifre=@sifre", baglanti);
                    komut.Parameters.AddWithValue("@kadi", ad);
                    komut.Parameters.AddWithValue("@sifre", sifre);
                    MySqlDataReader dr = komut.ExecuteReader();
                    if (dr.Read())
                    {
                        MessageBox.Show("öğretmen girişi başarılı");
                        int ogretmenID = 0;

                        ogretmenID = Convert.ToInt32(dr["idogretmen"]);


                    dr.Close();
                    ogretmengiris ogr = new ogretmengiris(ogretmenID);
                        ogr.Show();
                        this.Hide();
                    }
                    else

                    {
                        MessageBox.Show("Kullanıcı adı veya şifre yanlış");
                    }
                }
                finally
                {
                    baglanti.Close();
                }



            }

        private void lblkullaniciadi_Click(object sender, EventArgs e)
        {

        }

        private void lblsifre_Click(object sender, EventArgs e)
        {

        }

        private void lblyetki_Click(object sender, EventArgs e)
        {

        }
    }
    }

    





