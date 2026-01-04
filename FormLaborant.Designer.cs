using System.Windows.Forms;

namespace HastaneOtomasyon
{
    partial class FormLaborant
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvLabIstekler;
        private System.Windows.Forms.GroupBox grpSonuc;
        private System.Windows.Forms.Label lblSecilen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.Button btnSonucKaydet;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvLabIstekler = new System.Windows.Forms.DataGridView();
            this.grpSonuc = new System.Windows.Forms.GroupBox();
            this.lblSecilen = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.btnSonucKaydet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLabIstekler)).BeginInit();
            this.grpSonuc.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvLabIstekler
            // 
            this.dgvLabIstekler.AllowUserToAddRows = false;
            this.dgvLabIstekler.AllowUserToDeleteRows = false;
            this.dgvLabIstekler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLabIstekler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLabIstekler.Location = new System.Drawing.Point(12, 12);
            this.dgvLabIstekler.MultiSelect = false;
            this.dgvLabIstekler.Name = "dgvLabIstekler";
            this.dgvLabIstekler.ReadOnly = true;
            this.dgvLabIstekler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLabIstekler.Size = new System.Drawing.Size(640, 350);
            this.dgvLabIstekler.TabIndex = 0;
            this.dgvLabIstekler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLabIstekler_CellClick);
            // 
            // grpSonuc
            // 
            this.grpSonuc.Controls.Add(this.btnSonucKaydet);
            this.grpSonuc.Controls.Add(this.txtSonuc);
            this.grpSonuc.Controls.Add(this.label1);
            this.grpSonuc.Controls.Add(this.lblSecilen);
            this.grpSonuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSonuc.Location = new System.Drawing.Point(12, 380);
            this.grpSonuc.Name = "grpSonuc";
            this.grpSonuc.Size = new System.Drawing.Size(640, 160);
            this.grpSonuc.TabIndex = 1;
            this.grpSonuc.TabStop = false;
            this.grpSonuc.Text = "Tahlil Sonucu Girişi";
            // 
            // lblSecilen
            // 
            this.lblSecilen.AutoSize = true;
            this.lblSecilen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblSecilen.Location = new System.Drawing.Point(20, 30);
            this.lblSecilen.Name = "lblSecilen";
            this.lblSecilen.Size = new System.Drawing.Size(104, 15);
            this.lblSecilen.TabIndex = 0;
            this.lblSecilen.Text = "Seçilen İşlem: -";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "Sonuç:";
            // 
            // txtSonuc
            // 
            this.txtSonuc.Location = new System.Drawing.Point(90, 62);
            this.txtSonuc.Multiline = true;
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.Size = new System.Drawing.Size(420, 60);
            this.txtSonuc.TabIndex = 2;
            // 
            // btnSonucKaydet
            // 
            this.btnSonucKaydet.Location = new System.Drawing.Point(520, 62);
            this.btnSonucKaydet.Name = "btnSonucKaydet";
            this.btnSonucKaydet.Size = new System.Drawing.Size(100, 60);
            this.btnSonucKaydet.TabIndex = 3;
            this.btnSonucKaydet.Text = "Sonucu Kaydet";
            this.btnSonucKaydet.UseVisualStyleBackColor = true;
            this.btnSonucKaydet.Click += new System.EventHandler(this.btnSonucKaydet_Click);
            // 
            // FormLaborant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 561);
            this.Controls.Add(this.grpSonuc);
            this.Controls.Add(this.dgvLabIstekler);
            this.Name = "FormLaborant";
            this.Text = "Laborant Paneli";
            this.Load += new System.EventHandler(this.FormLaborant_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLabIstekler)).EndInit();
            this.grpSonuc.ResumeLayout(false);
            this.grpSonuc.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
