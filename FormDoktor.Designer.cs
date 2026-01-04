namespace HastaneOtomasyon
{
    partial class FormDoktor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblDoktorAdSoyad = new System.Windows.Forms.Label();
            this.lblBolum = new System.Windows.Forms.Label();
            this.lblHastaAdSoyad = new System.Windows.Forms.Label();
            this.lblTC = new System.Windows.Forms.Label();
            this.lblDogumTarihi = new System.Windows.Forms.Label();
            this.lblYas = new System.Windows.Forms.Label();

            this.dgvRandevular = new System.Windows.Forms.DataGridView();
            this.dgvGecmis = new System.Windows.Forms.DataGridView();
            this.dgvGecmisTahlil = new System.Windows.Forms.DataGridView();

            this.dgvRadyoloji = new System.Windows.Forms.DataGridView();
            this.pictureBoxRadyoloji = new System.Windows.Forms.PictureBox();

            this.cmbTahlil = new System.Windows.Forms.ComboBox();
            this.btnTahlilIste = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmisTahlil)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRadyoloji)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRadyoloji)).BeginInit();
            this.SuspendLayout();

            // ------------------------------------------------
            // FORM
            // ------------------------------------------------
            this.Text = "Doktor Paneli";
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FormDoktor_Load);

            // ------------------------------------------------
            // DOKTOR BİLGİLERİ
            // ------------------------------------------------
            this.lblDoktorAdSoyad.Location = new System.Drawing.Point(20, 15);
            this.lblDoktorAdSoyad.Size = new System.Drawing.Size(400, 20);
            this.lblDoktorAdSoyad.Text = "Ad Soyad:";

            this.lblBolum.Location = new System.Drawing.Point(450, 15);
            this.lblBolum.Size = new System.Drawing.Size(300, 20);
            this.lblBolum.Text = "Bölüm:";

            // ------------------------------------------------
            // RANDEVULAR (SOL)
            // ------------------------------------------------
            this.dgvRandevular.Location = new System.Drawing.Point(20, 50);
            this.dgvRandevular.Size = new System.Drawing.Size(500, 230);
            this.dgvRandevular.ReadOnly = true;
            this.dgvRandevular.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRandevular.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRandevular_CellClick);

            // ------------------------------------------------
            // HASTA BİLGİLERİ (SAĞ ÜST)
            // ------------------------------------------------
            this.lblHastaAdSoyad.Location = new System.Drawing.Point(550, 60);
            this.lblHastaAdSoyad.Size = new System.Drawing.Size(300, 20);
            this.lblHastaAdSoyad.Text = "Ad Soyad:";

            this.lblTC.Location = new System.Drawing.Point(550, 90);
            this.lblTC.Size = new System.Drawing.Size(300, 20);
            this.lblTC.Text = "TC:";

            this.lblDogumTarihi.Location = new System.Drawing.Point(550, 120);
            this.lblDogumTarihi.Size = new System.Drawing.Size(300, 20);
            this.lblDogumTarihi.Text = "Doğum Tarihi:";

            this.lblYas.Location = new System.Drawing.Point(550, 150);
            this.lblYas.Size = new System.Drawing.Size(300, 20);
            this.lblYas.Text = "Yaş:";

            // ------------------------------------------------
            // GEÇMİŞ RANDEVULAR
            // ------------------------------------------------
            this.dgvGecmis.Location = new System.Drawing.Point(20, 300);
            this.dgvGecmis.Size = new System.Drawing.Size(500, 250);
            this.dgvGecmis.ReadOnly = true;

            // ------------------------------------------------
            // GEÇMİŞ TAHLİLLER
            // ------------------------------------------------
            this.dgvGecmisTahlil.Location = new System.Drawing.Point(550, 180);
            this.dgvGecmisTahlil.Size = new System.Drawing.Size(500, 120);
            this.dgvGecmisTahlil.ReadOnly = true;

            // ------------------------------------------------
            // RADYOLOJİ LİSTESİ (YENİ)
            // ------------------------------------------------
            this.dgvRadyoloji.Location = new System.Drawing.Point(550, 310);
            this.dgvRadyoloji.Size = new System.Drawing.Size(500, 100);
            this.dgvRadyoloji.ReadOnly = true;
            this.dgvRadyoloji.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRadyoloji.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRadyoloji_CellClick);

            // ------------------------------------------------
            // RADYOLOJİ GÖRÜNTÜ (YENİ)
            // ------------------------------------------------
            this.pictureBoxRadyoloji.Location = new System.Drawing.Point(550, 420);
            this.pictureBoxRadyoloji.Size = new System.Drawing.Size(300, 160);
            this.pictureBoxRadyoloji.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxRadyoloji.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // ------------------------------------------------
            // TAHLİL İSTE
            // ------------------------------------------------
            this.cmbTahlil.Location = new System.Drawing.Point(20, 560);
            this.cmbTahlil.Size = new System.Drawing.Size(250, 25);

            this.btnTahlilIste.Location = new System.Drawing.Point(290, 555);
            this.btnTahlilIste.Size = new System.Drawing.Size(150, 30);
            this.btnTahlilIste.Text = "Tahlil İste";
            this.btnTahlilIste.Click += new System.EventHandler(this.btnTahlilIste_Click);

            // ------------------------------------------------
            // ADD CONTROLS
            // ------------------------------------------------
            this.Controls.Add(this.lblDoktorAdSoyad);
            this.Controls.Add(this.lblBolum);
            this.Controls.Add(this.dgvRandevular);
            this.Controls.Add(this.lblHastaAdSoyad);
            this.Controls.Add(this.lblTC);
            this.Controls.Add(this.lblDogumTarihi);
            this.Controls.Add(this.lblYas);
            this.Controls.Add(this.dgvGecmis);
            this.Controls.Add(this.dgvGecmisTahlil);
            this.Controls.Add(this.dgvRadyoloji);
            this.Controls.Add(this.pictureBoxRadyoloji);
            this.Controls.Add(this.cmbTahlil);
            this.Controls.Add(this.btnTahlilIste);

            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmisTahlil)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRadyoloji)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRadyoloji)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblDoktorAdSoyad;
        private System.Windows.Forms.Label lblBolum;
        private System.Windows.Forms.Label lblHastaAdSoyad;
        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.Label lblYas;

        private System.Windows.Forms.DataGridView dgvRandevular;
        private System.Windows.Forms.DataGridView dgvGecmis;
        private System.Windows.Forms.DataGridView dgvGecmisTahlil;

        private System.Windows.Forms.DataGridView dgvRadyoloji;
        private System.Windows.Forms.PictureBox pictureBoxRadyoloji;

        private System.Windows.Forms.ComboBox cmbTahlil;
        private System.Windows.Forms.Button btnTahlilIste;
    }
}
