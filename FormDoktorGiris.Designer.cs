namespace HastaneOtomasyon
{
    partial class FormDoktorGiris
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTC = new System.Windows.Forms.Label();
            this.txtDoktorTC = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtDoktorSifre = new System.Windows.Forms.TextBox();
            this.btnDoktorGiris = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTC
            // 
            this.lblTC.AutoSize = true;
            this.lblTC.Location = new System.Drawing.Point(282, 114);
            this.lblTC.Name = "lblTC";
            this.lblTC.Size = new System.Drawing.Size(51, 16);
            this.lblTC.TabIndex = 0;
            this.lblTC.Text = "TC NO:";
            // 
            // txtDoktorTC
            // 
            this.txtDoktorTC.Location = new System.Drawing.Point(453, 107);
            this.txtDoktorTC.Name = "txtDoktorTC";
            this.txtDoktorTC.Size = new System.Drawing.Size(100, 22);
            this.txtDoktorTC.TabIndex = 1;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(285, 178);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(37, 16);
            this.lblSifre.TabIndex = 2;
            this.lblSifre.Text = "Şifre:";
            // 
            // txtDoktorSifre
            // 
            this.txtDoktorSifre.Location = new System.Drawing.Point(453, 178);
            this.txtDoktorSifre.Name = "txtDoktorSifre";
            this.txtDoktorSifre.Size = new System.Drawing.Size(100, 22);
            this.txtDoktorSifre.TabIndex = 3;
            // 
            // btnDoktorGiris
            // 
            this.btnDoktorGiris.Location = new System.Drawing.Point(380, 261);
            this.btnDoktorGiris.Name = "btnDoktorGiris";
            this.btnDoktorGiris.Size = new System.Drawing.Size(75, 23);
            this.btnDoktorGiris.TabIndex = 4;
            this.btnDoktorGiris.Text = "Giriş Yap";
            this.btnDoktorGiris.UseVisualStyleBackColor = true;
            this.btnDoktorGiris.Click += new System.EventHandler(this.btnDoktorGiris_Click);
            // 
            // FormDoktorGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.btnDoktorGiris);
            this.Controls.Add(this.txtDoktorSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtDoktorTC);
            this.Controls.Add(this.lblTC);
            this.Name = "FormDoktorGiris";
            this.Text = "FormDoktorGiris";
            this.Load += new System.EventHandler(this.FormDoktorGiris_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.TextBox txtDoktorTC;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtDoktorSifre;
        private System.Windows.Forms.Button btnDoktorGiris;
    }
}