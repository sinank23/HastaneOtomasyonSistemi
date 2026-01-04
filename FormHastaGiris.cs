using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//  bu form hastaların tc ve şifre ile sisteme giriş yapmasını sağlar.


namespace HastaneOtomasyon
{
    public partial class FormHastaGiris : Form
    {
        public FormHastaGiris()
        {
            InitializeComponent();
        }

        // hasta bilgileri veritabanından kontrol edilerek giriş işlemi yapılır
        private void btnGiris_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(
                "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True");

            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "SELECT HastaID FROM Hastalar WHERE TCNo=@tc AND Sifre=@sifre",
                baglanti);

            komut.Parameters.AddWithValue("@tc", txtTC.Text.Trim());
            komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

            object sonuc = komut.ExecuteScalar();
            MessageBox.Show("Sonuç: " + (sonuc == null ? "null" : sonuc.ToString()));

            baglanti.Close();

            if (sonuc != null)
            {
                int hastaID = Convert.ToInt32(sonuc);
                FormHasta frm = new FormHasta(hastaID);
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("TC veya Şifre yanlış!");
            }
        }

        private void txtSifre_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtTC_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
