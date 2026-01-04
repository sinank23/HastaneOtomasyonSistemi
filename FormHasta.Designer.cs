namespace HastaneOtomasyon
{
    partial class FormHasta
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
            this.lblSecilenID = new System.Windows.Forms.Label();
            this.lblSecilenID.Location = new System.Drawing.Point(20, 20);
            this.lblSecilenID.Size = new System.Drawing.Size(300, 20);
            this.lblSecilenID.Text = "Seçilen: -";
            this.Controls.Add(this.lblSecilenID);

            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.lblTC = new System.Windows.Forms.Label();
            this.lblDogumTarihi = new System.Windows.Forms.Label();
            this.lblYas = new System.Windows.Forms.Label();

            this.cmbBolum = new System.Windows.Forms.ComboBox();
            this.cmbDoktor = new System.Windows.Forms.ComboBox();
            this.dtRandevu = new System.Windows.Forms.DateTimePicker();
            this.btnRandevuAl = new System.Windows.Forms.Button();

            this.dgvRandevular = new System.Windows.Forms.DataGridView();
            this.dgvTahliller = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTahliller)).BeginInit();
            this.SuspendLayout();

            // FORM
            this.Text = "Hasta Paneli";
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FormHasta_Load);

            // LABELS
            this.lblAdSoyad.Location = new System.Drawing.Point(20, 20);
            this.lblAdSoyad.Size = new System.Drawing.Size(300, 20);
            this.lblAdSoyad.Text = "Ad Soyad:";

            this.lblTC.Location = new System.Drawing.Point(20, 45);
            this.lblTC.Size = new System.Drawing.Size(300, 20);
            this.lblTC.Text = "TC:";

            this.lblDogumTarihi.Location = new System.Drawing.Point(20, 70);
            this.lblDogumTarihi.Size = new System.Drawing.Size(300, 20);
            this.lblDogumTarihi.Text = "Doğum Tarihi:";

            this.lblYas.Location = new System.Drawing.Point(20, 95);
            this.lblYas.Size = new System.Drawing.Size(300, 20);
            this.lblYas.Text = "Yaş:";

            // COMBO BÖLÜM
            this.cmbBolum.Location = new System.Drawing.Point(20, 140);
            this.cmbBolum.Size = new System.Drawing.Size(200, 24);
            this.cmbBolum.SelectedIndexChanged += new System.EventHandler(this.cmbBolum_SelectedIndexChanged);

            // COMBO DOKTOR
            this.cmbDoktor.Location = new System.Drawing.Point(240, 140);
            this.cmbDoktor.Size = new System.Drawing.Size(200, 24);

            // DATE
            this.dtRandevu.Location = new System.Drawing.Point(460, 140);
            this.dtRandevu.Size = new System.Drawing.Size(200, 24);

            // BUTTON
            this.btnRandevuAl.Location = new System.Drawing.Point(680, 135);
            this.btnRandevuAl.Size = new System.Drawing.Size(150, 30);
            this.btnRandevuAl.Text = "Randevu Al";
            this.btnRandevuAl.Click += new System.EventHandler(this.btnRandevuAl_Click);

            // DGV RANDEVULAR
            this.dgvRandevular.Location = new System.Drawing.Point(20, 190);
            this.dgvRandevular.Size = new System.Drawing.Size(450, 380);
            this.dgvRandevular.ReadOnly = true;

            // DGV TAHLİLLER
            this.dgvTahliller.Location = new System.Drawing.Point(500, 190);
            this.dgvTahliller.Size = new System.Drawing.Size(450, 380);
            this.dgvTahliller.ReadOnly = true;

            // ADD
            this.Controls.Add(this.lblAdSoyad);
            this.Controls.Add(this.lblTC);
            this.Controls.Add(this.lblDogumTarihi);
            this.Controls.Add(this.lblYas);
            this.Controls.Add(this.cmbBolum);
            this.Controls.Add(this.cmbDoktor);
            this.Controls.Add(this.dtRandevu);
            this.Controls.Add(this.btnRandevuAl);
            this.Controls.Add(this.dgvRandevular);
            this.Controls.Add(this.dgvTahliller);

            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTahliller)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblSecilenID;

        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.Label lblYas;

        private System.Windows.Forms.ComboBox cmbBolum;
        private System.Windows.Forms.ComboBox cmbDoktor;
        private System.Windows.Forms.DateTimePicker dtRandevu;
        private System.Windows.Forms.Button btnRandevuAl;

        private System.Windows.Forms.DataGridView dgvRandevular;
        private System.Windows.Forms.DataGridView dgvTahliller;
    }
}
