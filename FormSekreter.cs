using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

// Bu form sekreterlerin hasta ve doktorlara randevu oluşturmasını
// ve randevu bilgilerini yönetmesini sağlar.


namespace HastaneOtomasyon
{
    public partial class FormSekreter : Form
    {
        int aktifSekreterID;
        int secilenRandevuID = 0;

        SqlConnection baglanti = new SqlConnection(
            "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True");

        public FormSekreter()
        {
            InitializeComponent();
        }

        public FormSekreter(int sekreterID) : this()
        {
            aktifSekreterID = sekreterID;
        }

        private void FormSekreter_Load(object sender, EventArgs e)
        {
            RandevuListesiniYukle();
            DurumlariYukle();
        }

        // RANDEVU DURUM LİSTESİ
        void DurumlariYukle()
        {
            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Beklemede");
            cmbDurum.Items.Add("Onaylandı");
            cmbDurum.Items.Add("Geldi");      // trg devreye girer ve sıra oluşturur
            cmbDurum.Items.Add("İptal");
            cmbDurum.Items.Add("Bitti");
        }

        // RANDEVULARI LİSTELE
        void RandevuListesiniYukle()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    R.RandevuID,
                    H.Ad + ' ' + H.Soyad AS Hasta,
                    D.Ad + ' ' + D.Soyad AS Doktor,
                    B.BolumAd AS Bolum,
                    R.RandevuTarihSaat,
                    R.Durum
                FROM Randevular R
                JOIN Hastalar H ON R.HastaID = H.HastaID
                JOIN Doktorlar D ON R.DoktorID = D.DoktorID
                JOIN Bölümler B ON D.BolumID = B.BolumID
                ORDER BY R.RandevuTarihSaat DESC",
                baglanti);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvRandevular.DataSource = dt;
        }

        // RANDEVU SEÇME
        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            secilenRandevuID = Convert.ToInt32(dgvRandevular.Rows[e.RowIndex].Cells["RandevuID"].Value);

            lblSecilenID.Text = "Seçilen: " + secilenRandevuID;
        }

        // RANDEVU DURUMU GÜNCELLE  SP + Trigger
        private void btnDurumGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenRandevuID == 0)
            {
                MessageBox.Show("Lütfen bir randevu seçiniz!");
                return;
            }

            if (cmbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir durum seçiniz!");
                return;
            }

            string yeniDurum = cmbDurum.SelectedItem.ToString();

            SqlCommand cmd = new SqlCommand("SP_RandevuDurumGuncelle", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RandevuID", secilenRandevuID);
            cmd.Parameters.AddWithValue("@YeniDurum", yeniDurum);

            baglanti.Open();
            cmd.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Randevu durumu güncellendi!");

            // Eğer yeniDurum = 'Geldi' ise TRIGGER otomatik sıra oluşturacak.
            RandevuListesiniYukle();
        }
    }
}
