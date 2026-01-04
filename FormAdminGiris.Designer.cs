namespace HastaneOtomasyon
{
    partial class FormAdminGiris
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtTC;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTC = new System.Windows.Forms.Label();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtTC = new System.Windows.Forms.TextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.btnGiris = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // lblTC
            this.lblTC.AutoSize = true;
            this.lblTC.Location = new System.Drawing.Point(25, 25);
            this.lblTC.Text = "TC No:";

            // txtTC
            this.txtTC.Location = new System.Drawing.Point(100, 22);
            this.txtTC.Size = new System.Drawing.Size(160, 26);

            // lblSifre
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(25, 65);
            this.lblSifre.Text = "Şifre:";

            // txtSifre
            this.txtSifre.Location = new System.Drawing.Point(100, 62);
            this.txtSifre.Size = new System.Drawing.Size(160, 26);
            this.txtSifre.PasswordChar = '*';

            // btnGiris
            this.btnGiris.Location = new System.Drawing.Point(100, 105);
            this.btnGiris.Size = new System.Drawing.Size(160, 32);
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(300, 160);
            this.Controls.Add(this.lblTC);
            this.Controls.Add(this.txtTC);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.btnGiris);

            this.Name = "FormAdminGiris";
            this.Text = "Admin Giriş";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
