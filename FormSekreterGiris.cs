using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomasyon
{
    public partial class FormSekreterGiris : Form
    {
        public FormSekreterGiris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(
                "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True");

            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "SELECT SekreterID FROM Sekreterler WHERE TCNo=@tc AND Sifre=@sifre",
                baglanti);

            komut.Parameters.AddWithValue("@tc", txtTC.Text.Trim());
            komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

            object sonuc = komut.ExecuteScalar();
            baglanti.Close();

            if (sonuc != null)
            {
                int sekreterID = Convert.ToInt32(sonuc);

                // İŞTE BURADA ARTIK HATA OLMAYACAK
                FormSekreter frm = new FormSekreter(sekreterID);
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("TC veya Şifre yanlış!");
            }
        }
    }
}
