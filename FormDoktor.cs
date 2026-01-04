using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
using System.Drawing;


// Bu form doktorların kendilerine ait randevuları görmesini,
// hastalara teşhis ve tedavi bilgisi girmesini sağlar.


namespace HastaneOtomasyon
{
    public partial class FormDoktor : Form
    {
        


        int aktifDoktorID;
        int secilenRandevuID = 0;
        int secilenHastaID = 0;
        string secilenRandevuDurum = "";

        SqlConnection baglanti = new SqlConnection(
            "Data Source=localhost;Initial Catalog=HastaneDB;Integrated Security=True");

        public FormDoktor(int doktorID)
        {
            InitializeComponent();
            aktifDoktorID = doktorID;
        }

        // -------------------------------------------------------
        // FORM LOAD
        // -------------------------------------------------------
        private void FormDoktor_Load(object sender, EventArgs e)
        {
            DoktorBilgisiGetir();
            RandevulariGetir();
        }

        // DOKTOR BİLGİSİ
        private void DoktorBilgisiGetir()
        {
            SqlCommand cmd = new SqlCommand(@"
                SELECT D.Ad + ' ' + D.Soyad AS Doktor, B.BolumAd
                FROM Doktorlar D
                JOIN Bölümler B ON D.BolumID = B.BolumID
                WHERE D.DoktorID = @id", baglanti);

            cmd.Parameters.Add("@id", SqlDbType.Int).Value = aktifDoktorID;

            baglanti.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                lblDoktorAdSoyad.Text = "Ad Soyad: " + dr["Doktor"];
                lblBolum.Text = "Bölüm: " + dr["BolumAd"];
            }
            dr.Close();
            baglanti.Close();
        }

        // DOKTORUN RANDEVULARI
        private void RandevulariGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    R.RandevuID,
                    H.HastaID,
                    H.Ad + ' ' + H.Soyad AS Hasta,
                    R.RandevuTarihSaat,
                    R.Durum
                FROM Randevular R
                JOIN Hastalar H ON R.HastaID = H.HastaID
                WHERE R.DoktorID = @doktor
                ORDER BY R.RandevuTarihSaat DESC", baglanti);

            da.SelectCommand.Parameters.Add("@doktor", SqlDbType.Int).Value = aktifDoktorID;

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRandevular.DataSource = dt;
        }

        // RANDEVU SEÇİMİ
        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dgvRandevular.Rows[e.RowIndex];

            secilenRandevuID = Convert.ToInt32(r.Cells["RandevuID"].Value);
            secilenHastaID = Convert.ToInt32(r.Cells["HastaID"].Value);
            secilenRandevuDurum = r.Cells["Durum"].Value.ToString();

            HastaBilgisiGetir();
            GecmisRandevulariGetir();
            GecmisTahlilleriGetir();
            TahlilleriYukle();
            RadyolojiYukle();
        }

        // HASTA BİLGİSİ (Fn_HastaYasi)
        private void HastaBilgisiGetir()
        {
            SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    Ad + ' ' + Soyad AS Hasta,
                    TCNo,
                    DogumTarihi,
                    dbo.Fn_HastaYasi(@id) AS Yas
                FROM Hastalar
                WHERE HastaID = @id", baglanti);

            cmd.Parameters.Add("@id", SqlDbType.Int).Value = secilenHastaID;

            baglanti.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                lblHastaAdSoyad.Text = "Ad Soyad: " + dr["Hasta"];
                lblTC.Text = "TC: " + dr["TCNo"];
                lblDogumTarihi.Text = "Doğum Tarihi: " +
                    Convert.ToDateTime(dr["DogumTarihi"]).ToShortDateString();
                lblYas.Text = "Yaş: " + dr["Yas"];
            }
            dr.Close();
            baglanti.Close();
        }

        // HASTA GEÇMİŞ RANDEVULARI
        private void GecmisRandevulariGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    R.RandevuTarihSaat,
                    R.Durum,
                    D.Ad + ' ' + D.Soyad AS Doktor
                FROM Randevular R
                JOIN Doktorlar D ON R.DoktorID = D.DoktorID
                WHERE R.HastaID = @id
                ORDER BY R.RandevuTarihSaat DESC", baglanti);

            da.SelectCommand.Parameters.Add("@id", SqlDbType.Int).Value = secilenHastaID;

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvGecmis.DataSource = dt;
        }

        // TAHLİLLER (ComboBox)
        private void TahlilleriYukle()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT TahlilID, TahlilAdi FROM Tahliller", baglanti);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbTahlil.DataSource = dt;
            cmbTahlil.DisplayMember = "TahlilAdi";
            cmbTahlil.ValueMember = "TahlilID";
            cmbTahlil.SelectedIndex = -1;
        }

        // TAHLİL İSTE (SP + Trigger)
        private void btnTahlilIste_Click(object sender, EventArgs e)
        {
            if (secilenRandevuID == 0 || cmbTahlil.SelectedIndex < 0)
            {
                MessageBox.Show("Randevu ve tahlil seçiniz!");
                return;
            }

            if (secilenRandevuDurum != "Geldi")
            {
                MessageBox.Show("Tahlil sadece GELDİ durumundaki randevularda istenir.");
                return;
            }

            try
            {
                SqlCommand cmd = new SqlCommand("SP_TahlilIstekEkle", baglanti);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@RandevuID", SqlDbType.Int).Value = secilenRandevuID;
                cmd.Parameters.Add("@TahlilID", SqlDbType.Int).Value =
                    Convert.ToInt32(cmbTahlil.SelectedValue);

                baglanti.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Tahlil isteği oluşturuldu!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                baglanti.Close();
            }

            GecmisTahlilleriGetir();
        }

        // GEÇMİŞ TAHLİLLER
        private void GecmisTahlilleriGetir()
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
                ORDER BY L.LabIslemID DESC", baglanti);

            da.SelectCommand.Parameters.Add("@id", SqlDbType.Int).Value = secilenHastaID;

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvGecmisTahlil.DataSource = dt;
        }

        private void dgvRadyoloji_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string dosyaYolu = dgvRadyoloji.Rows[e.RowIndex]
                .Cells["DosyaYolu"].Value
                .ToString()
                .Trim(); 


            if (!System.IO.File.Exists(dosyaYolu))
            {
                MessageBox.Show("Görüntü dosyası bulunamadı:\n" + dosyaYolu);
                return;
            }

            
            if (pictureBoxRadyoloji.Image != null)
            {
                pictureBoxRadyoloji.Image.Dispose();
                pictureBoxRadyoloji.Image = null;
            }

            pictureBoxRadyoloji.Image = System.Drawing.Image.FromFile(dosyaYolu);
            pictureBoxRadyoloji.SizeMode = PictureBoxSizeMode.Zoom;
        }



        private void RadyolojiYukle()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
        SELECT 
            GoruntuTuru,
            Aciklama,
            DosyaYolu
        FROM RadyolojiGoruntuleri
        WHERE RandevuID = @rid", baglanti);

            da.SelectCommand.Parameters.AddWithValue("@rid", secilenRandevuID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvRadyoloji.DataSource = dt;

            
            dgvRadyoloji.Columns["DosyaYolu"].Visible = false;
        }



    }
}
