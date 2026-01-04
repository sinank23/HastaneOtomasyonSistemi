using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomasyon
{
    public partial class FormAdmin : Form
    {
        SqlConnection baglanti = new SqlConnection(
            "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True");

        public FormAdmin()
        {
            InitializeComponent();
        }

        // -----------------------------
        // LİSTELEME
        // -----------------------------
        private void Listele()
        {
            using (SqlConnection conn = new SqlConnection(baglanti.ConnectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT KullaniciID AS ID, KullaniciAdi AS Kullanici, Sifre, Rol FROM Kullanicilar",
                    conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvListe.DataSource = dt;
            }
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            Listele();
        }

        // -----------------------------
        // SATIR SEÇİLİNCE KUTULARA YANSIT
        // -----------------------------
        private void dgvListe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvListe.Rows[e.RowIndex];

            txtID.Text = row.Cells["ID"].Value.ToString();
            txtAd.Text = row.Cells["Kullanici"].Value.ToString();
            txtSifre.Text = row.Cells["Sifre"].Value.ToString();
            cmbRol.Text = row.Cells["Rol"].Value.ToString();
        }

        // -----------------------------
        // EKLEME
        // -----------------------------
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAd.Text == "" || txtSifre.Text == "" || cmbRol.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(baglanti.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Rol) VALUES (@ad, @sifre, @rol)",
                    conn);

                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@sifre", txtSifre.Text);
                cmd.Parameters.AddWithValue("@rol", cmbRol.SelectedItem.ToString());

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kullanıcı başarıyla eklendi!");
            Listele();
        }

        // -----------------------------
        // GÜNCELLEME
        // -----------------------------
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Önce bir kullanıcı seçiniz!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(baglanti.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Kullanicilar SET KullaniciAdi=@ad, Sifre=@sifre, Rol=@rol WHERE KullaniciID=@id",
                    conn);

                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@sifre", txtSifre.Text);
                cmd.Parameters.AddWithValue("@rol", cmbRol.Text);
                cmd.Parameters.AddWithValue("@id", txtID.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kullanıcı güncellendi!");
            Listele();
        }

        // -----------------------------
        // SİLME
        // -----------------------------
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Silinecek kullanıcı seçiniz!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(baglanti.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Kullanicilar WHERE KullaniciID=@id",
                    conn);

                cmd.Parameters.AddWithValue("@id", txtID.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kullanıcı silindi!");
            Listele();
        }
    }
}
