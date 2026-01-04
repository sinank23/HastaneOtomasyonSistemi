using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomasyon
{
    public partial class FormAdminGiris : Form
    {
        public FormAdminGiris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(
                "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True"))
            {
                baglanti.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT AdminID FROM Adminler WHERE TCNo=@tc AND Sifre=@sifre", baglanti);

                cmd.Parameters.AddWithValue("@tc", txtTC.Text.Trim());
                cmd.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

                object sonuc = cmd.ExecuteScalar();

                if (sonuc != null)
                {
                    FormAdmin panel = new FormAdmin();
                    panel.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("TC veya şifre yanlış!");
                }
            }
        }
    }
}
