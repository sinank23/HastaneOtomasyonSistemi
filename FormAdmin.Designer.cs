using System.Windows.Forms;

namespace HastaneOtomasyon
{
    partial class FormAdmin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBox1;

        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.Label lblRol;

        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSifre;

        private System.Windows.Forms.ComboBox cmbRol;

        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;

        private System.Windows.Forms.DataGridView dgvListe;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();

            this.lblID = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblSifre = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();

            this.txtID = new System.Windows.Forms.TextBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();

            this.cmbRol = new System.Windows.Forms.ComboBox();

            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();

            this.dgvListe = new System.Windows.Forms.DataGridView();

            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).BeginInit();
            this.SuspendLayout();

            // -----------------------------
            // GROUPBOX
            // -----------------------------
            this.groupBox1.Controls.Add(this.lblID);
            this.groupBox1.Controls.Add(this.txtID);
            this.groupBox1.Controls.Add(this.lblAd);
            this.groupBox1.Controls.Add(this.txtAd);
            this.groupBox1.Controls.Add(this.lblSifre);
            this.groupBox1.Controls.Add(this.txtSifre);
            this.groupBox1.Controls.Add(this.lblRol);
            this.groupBox1.Controls.Add(this.cmbRol);
            this.groupBox1.Controls.Add(this.btnKaydet);
            this.groupBox1.Controls.Add(this.btnGuncelle);
            this.groupBox1.Controls.Add(this.btnSil);

            this.groupBox1.Location = new System.Drawing.Point(20, 20);
            this.groupBox1.Size = new System.Drawing.Size(300, 300);
            this.groupBox1.Text = "Kullanıcı İşlemleri";

            // -----------------------------
            // LABEL + TEXTBOX ID
            // -----------------------------
            this.lblID.Text = "ID:";
            this.lblID.Location = new System.Drawing.Point(20, 30);
            this.txtID.Location = new System.Drawing.Point(120, 25);
            this.txtID.Width = 150;

            // -----------------------------
            // LABEL + TEXTBOX AD
            // -----------------------------
            this.lblAd.Text = "Kullanıcı Adı:";
            this.lblAd.Location = new System.Drawing.Point(20, 70);
            this.txtAd.Location = new System.Drawing.Point(120, 65);
            this.txtAd.Width = 150;

            // -----------------------------
            // LABEL + TEXTBOX SIFRE
            // -----------------------------
            this.lblSifre.Text = "Şifre:";
            this.lblSifre.Location = new System.Drawing.Point(20, 110);
            this.txtSifre.Location = new System.Drawing.Point(120, 105);
            this.txtSifre.Width = 150;

            // -----------------------------
            // LABEL + COMBOBOX ROL
            // -----------------------------
            this.lblRol.Text = "Rol:";
            this.lblRol.Location = new System.Drawing.Point(20, 150);
            this.cmbRol.Location = new System.Drawing.Point(120, 145);
            this.cmbRol.Width = 150;
            this.cmbRol.Items.AddRange(new object[]
            {
                "Admin", "Doktor", "Sekreter", "Laborant", "Hasta"
            });

            // -----------------------------
            // BUTTONS
            // -----------------------------
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Location = new System.Drawing.Point(20, 200);
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Location = new System.Drawing.Point(110, 200);
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.Text = "Sil";
            this.btnSil.Location = new System.Drawing.Point(200, 200);
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            // -----------------------------
            // DATAGRIDVIEW
            // -----------------------------
            this.dgvListe.Location = new System.Drawing.Point(340, 20);
            this.dgvListe.Size = new System.Drawing.Size(450, 300);
            this.dgvListe.ReadOnly = true;
            this.dgvListe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvListe.MultiSelect = false;
            this.dgvListe.CellClick += new DataGridViewCellEventHandler(this.dgvListe_CellClick);

            // -----------------------------
            // FORM
            // -----------------------------
            this.ClientSize = new System.Drawing.Size(820, 360);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvListe);
            this.Text = "Admin Paneli";
            this.Load += new System.EventHandler(this.FormAdmin_Load);

            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
