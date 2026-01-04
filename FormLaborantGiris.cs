using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomasyon
{
    public partial class FormLaborantGiris : Form
    {
        public FormLaborantGiris()
        {
            InitializeComponent();
        }

        private void FormLaborantGiris_Load(object sender, EventArgs e)
        {
            // Şimdilik boş, sorun yok.
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(
                "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True");

            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "SELECT LaborantID FROM Laborantlar WHERE TCNo=@tc AND Sifre=@sifre",
                baglanti);

            komut.Parameters.AddWithValue("@tc", txtTC.Text.Trim());
            komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

            object sonuc = komut.ExecuteScalar();
            baglanti.Close();

            if (sonuc != null)
            {
                int laborantID = Convert.ToInt32(sonuc);

                FormLaborant f = new FormLaborant(laborantID);
                f.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("TC veya Şifre yanlış!");
            }
        }
    }
}
