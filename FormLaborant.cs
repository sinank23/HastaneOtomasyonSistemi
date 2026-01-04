using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomasyon
{
    public partial class FormLaborant : Form
    {
        int aktifLaborantID;
        int secilenLabIslemID = 0;
        string secilenDurum = "";

        SqlConnection baglanti = new SqlConnection(
            "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True");

        public FormLaborant(int laborantID)
        {
            InitializeComponent();
            aktifLaborantID = laborantID;
        }

        // --------------------------------------------------
        // FORM LOAD
        // --------------------------------------------------
        private void FormLaborant_Load(object sender, EventArgs e)
        {
            LabIstekleriniYukle();
        }

        // --------------------------------------------------
        // LAB İSTEKLERİ (Sadece İSTENDİ + TAMAMLANDI)
        // --------------------------------------------------
        private void LabIstekleriniYukle()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    L.LabIslemID,
                    H.Ad + ' ' + H.Soyad AS Hasta,
                    T.TahlilAdi,
                    L.SonucDegeri,
                    L.Durum
                FROM LabSonuclari L
                JOIN Randevular R ON L.RandevuID = R.RandevuID
                JOIN Hastalar H ON R.HastaID = H.HastaID
                JOIN Tahliller T ON L.TahlilID = T.TahlilID
                WHERE L.Durum IN ('İstendi','Tamamlandı')
                ORDER BY L.LabIslemID DESC",
                baglanti);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvLabIstekler.DataSource = dt;
        }

        // --------------------------------------------------
        // SATIR SEÇME
        // --------------------------------------------------
        private void dgvLabIstekler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvLabIstekler.Rows[e.RowIndex];

            secilenLabIslemID = Convert.ToInt32(row.Cells["LabIslemID"].Value);
            secilenDurum = row.Cells["Durum"].Value.ToString();

            string hastaAd = row.Cells["Hasta"].Value.ToString();
            string tahlilAdi = row.Cells["TahlilAdi"].Value.ToString();

            lblSecilen.Text = $"Seçilen: {secilenLabIslemID} - {hastaAd} - {tahlilAdi}";

            if (row.Cells["SonucDegeri"].Value != DBNull.Value)
                txtSonuc.Text = row.Cells["SonucDegeri"].Value.ToString();
            else
                txtSonuc.Clear();
        }

        // --------------------------------------------------
        // SONUÇ GİR (SP + TRIGGER)
        // --------------------------------------------------
        private void btnSonucKaydet_Click(object sender, EventArgs e)
        {
            if (secilenLabIslemID == 0)
            {
                MessageBox.Show("Lütfen bir tahlil seçiniz!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSonuc.Text))
            {
                MessageBox.Show("Sonuç alanı boş olamaz!");
                return;
            }

            if (secilenDurum == "Tamamlandı")
            {
                MessageBox.Show("Bu tahlilin sonucu zaten girilmiştir!");
                return;
            }

            try
            {
                SqlCommand cmd = new SqlCommand("SP_LabSonucGir", baglanti);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@LabIslemID", SqlDbType.Int).Value = secilenLabIslemID;
                cmd.Parameters.Add("@SonucDegeri", SqlDbType.NVarChar, 200)
                               .Value = txtSonuc.Text.Trim();

                baglanti.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Sonuç başarıyla kaydedildi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                baglanti.Close();
            }

            // Trigger: TRG_LabSonucu_Girildi → Durum = Tamamlandı
            secilenLabIslemID = 0;
            secilenDurum = "";
            txtSonuc.Clear();
            lblSecilen.Text = "Seçilen: -";

            LabIstekleriniYukle();
        }
    }
}
