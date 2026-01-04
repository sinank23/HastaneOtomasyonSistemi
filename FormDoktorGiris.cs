using System;
using System.Data.SqlClient;
using System.Windows.Forms;


// bu form doktorların tc no ve şifre ile sisteme giriş yapmasını sağlar.


namespace HastaneOtomasyon
{
    public partial class FormDoktorGiris : Form
    {
        public FormDoktorGiris()
        {
            InitializeComponent();
        }

        // doktor bilgileri kontrol edilerek doktor paneline yönlendirme yapılır

        private void btnDoktorGiris_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(
                "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True");

            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "SELECT DoktorID FROM Doktorlar WHERE SicilNo=@sicil AND Sifre=@sifre",
                baglanti);

            komut.Parameters.AddWithValue("@sicil", txtDoktorTC.Text.Trim());
            komut.Parameters.AddWithValue("@sifre", txtDoktorSifre.Text.Trim());

            object sonuc = komut.ExecuteScalar();
            baglanti.Close();

            if (sonuc != null)
            {
                int doktorID = Convert.ToInt32(sonuc);

                FormDoktor f = new FormDoktor(doktorID);
                f.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("TC veya Şifre yanlış!");
            }
        }

        private void FormDoktorGiris_Load(object sender, EventArgs e)
        {

        }

        private void btnDoktorGiris_Click_1(object sender, EventArgs e)
        {

        }
    }
}
