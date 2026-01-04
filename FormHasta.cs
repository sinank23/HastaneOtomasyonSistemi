using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;



// Bu form hastanın randevu almasını, mevcut randevularını
// ve kendi tıbbi bilgilerini görüntülemesini sağlar.

namespace HastaneOtomasyon
{
    public partial class FormHasta : Form
    {
        int aktifHastaID;
        SqlConnection baglanti = new SqlConnection(
            "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True");

        public FormHasta(int hastaID)
        {
            InitializeComponent();
            aktifHastaID = hastaID;
        }


        // FORM LOAD 
        // bu form açıldığında hastaya ait randevular listelenir
        private void FormHasta_Load(object sender, EventArgs e)
        {
            HastaBilgileriYukle();
            BolumleriYukle();
            RandevularimiYukle();
            LabGecmisiYukle();
            RandevuHatirlat();
        }

        
        // HASTA BİLGİLERİNİ GETİRİR
        
        void HastaBilgileriYukle()
        {
            baglanti.Open();

            SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    Ad, Soyad, TCNo, DogumTarihi,
                    dbo.Fn_HastaYasi(HastaID) AS Yas
                FROM Hastalar
                WHERE HastaID = @id", baglanti);

            cmd.Parameters.AddWithValue("@id", aktifHastaID);

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                lblAdSoyad.Text = dr["Ad"] + " " + dr["Soyad"];
                lblTC.Text = dr["TCNo"].ToString();
                lblDogumTarihi.Text = Convert.ToDateTime(dr["DogumTarihi"]).ToShortDateString();
                lblYas.Text = dr["Yas"].ToString();
            }

            dr.Close();
            baglanti.Close();
        }

        
        // BÖLÜMLERİ YÜKLER
        
        void BolumleriYukle()
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT BolumID, BolumAd FROM Bölümler", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbBolum.DataSource = dt;
                cmbBolum.DisplayMember = "BolumAd";
                cmbBolum.ValueMember = "BolumID";
                cmbBolum.SelectedIndex = -1;
            }
        }

        
        // BÖLÜME GÖRE DOKTORLARI GETİRİR.
        
        private void cmbBolum_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBolum.SelectedValue == null)
                return;

            if (cmbBolum.SelectedValue is DataRowView)
                return;

            DoktorlariYukle();
        }


        void DoktorlariYukle()
        {
            cmbDoktor.DataSource = null;
            cmbDoktor.Items.Clear();
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT DoktorID, Ad + ' ' + Soyad AS Doktor FROM Doktorlar WHERE BolumID = @b",
                    conn);

                da.SelectCommand.Parameters.Add("@b", SqlDbType.Int)
    .Value = Convert.ToInt32(cmbBolum.SelectedValue);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbDoktor.DataSource = dt;
                cmbDoktor.DisplayMember = "Doktor";
                cmbDoktor.ValueMember = "DoktorID";
                cmbDoktor.SelectedIndex = -1;
            }
        }

        
        // SP İLE RANDEVU OLUŞTURUR
        
        private void btnRandevuAl_Click(object sender, EventArgs e)
        {
            if (cmbDoktor.SelectedIndex < 0)
            {
                MessageBox.Show("Doktor seçiniz!");
                return;
            }

            SqlCommand cmd = new SqlCommand("SP_RandevuOlustur", baglanti);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@HastaID", aktifHastaID);
            cmd.Parameters.AddWithValue("@DoktorID", cmbDoktor.SelectedValue);
            cmd.Parameters.AddWithValue("@RandevuTarihSaat", dtRandevu.Value);

            try
            {
                baglanti.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Randevu başarıyla oluşturuldu!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                baglanti.Close();
            }

            RandevularimiYukle();
        }

        
        // HASTANIN RANDEVULARINI ÇEKER
       
        void RandevularimiYukle()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    R.RandevuID,
                    D.Ad + ' ' + D.Soyad AS Doktor,
                    B.BolumAd AS Bolum,
                    R.RandevuTarihSaat,
                    R.Durum
                FROM Randevular R
                JOIN Doktorlar D ON R.DoktorID = D.DoktorID
                JOIN Bölümler B ON D.BolumID = B.BolumID
                WHERE R.HastaID = @id
                ORDER BY R.RandevuTarihSaat DESC",
                baglanti);

            da.SelectCommand.Parameters.AddWithValue("@id", aktifHastaID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvRandevular.DataSource = dt;
        }

        
        // LAB GEÇMİŞİNİ ÇEKER.
        
        void LabGecmisiYukle()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    L.LabIslemID,
                    T.TahlilAdi,
                    L.SonucDegeri,
                    L.Durum
                FROM LabSonuclari L
                JOIN Tahliller T ON L.TahlilID = T.TahlilID
                JOIN Randevular R ON L.RandevuID = R.RandevuID
                WHERE R.HastaID = @id
                ORDER BY L.LabIslemID DESC",
                baglanti);

            da.SelectCommand.Parameters.AddWithValue("@id", aktifHastaID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvTahliller.DataSource = dt;
        }

        void RandevuHatirlat()
        {
            SqlCommand cmd = new SqlCommand(@"
        SELECT TOP 1
            R.RandevuTarihSaat,
            D.Ad + ' ' + D.Soyad AS Doktor
        FROM Randevular R
        JOIN Doktorlar D ON R.DoktorID = D.DoktorID
        WHERE 
            R.HastaID = @hastaID
            AND CAST(R.RandevuTarihSaat AS DATE) = CAST(DATEADD(DAY, 1, GETDATE()) AS DATE)
            AND R.Durum <> 'İptal'
        ORDER BY R.RandevuTarihSaat ASC
    ", baglanti);

            cmd.Parameters.AddWithValue("@hastaID", aktifHastaID);

            try
            {
                baglanti.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    DateTime tarih = Convert.ToDateTime(dr["RandevuTarihSaat"]);
                    string doktor = dr["Doktor"].ToString();

                    MessageBox.Show(
                        $"📅 Yarın randevunuz var!\n\n" +
                        $"Tarih: {tarih:dd.MM.yyyy HH:mm}\n" +
                        $"Doktor: {doktor}",
                        "Randevu Hatırlatma",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hatırlatma kontrolünde hata: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
            }
        }

    }
}
