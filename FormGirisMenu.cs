using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// Bu form sistemin ana giriş menüsüdür.
// Kullanıcılar buradan rolüne göre giriş yapar.


namespace HastaneOtomasyon
{
    public partial class FormGirisMenu : Form
    {
        public FormGirisMenu()
        {
            InitializeComponent();
        }
        // Hasta giriş formuna yönlendirme işlemi yapılır   
        private void btnHasta_Click(object sender, EventArgs e)
        {
            FormHastaGiris f = new FormHastaGiris();
            f.Show();
            this.Hide();
        }

        private void btnDoktor_Click(object sender, EventArgs e)
        {
            FormDoktorGiris f = new FormDoktorGiris();
            f.Show();
            this.Hide();
        }

        private void btnSekreter_Click(object sender, EventArgs e)
        {
            FormSekreterGiris f = new FormSekreterGiris();
            f.Show();
            this.Hide();
        }

        private void btnLaborant_Click(object sender, EventArgs e)
        {
            FormLaborantGiris f = new FormLaborantGiris();
            f.Show();
            this.Hide();
        }

        private void FormGirisMenu_Load(object sender, EventArgs e)
        {

        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FormAdmin f = new FormAdmin();
            f.Show();
            this.Hide();
        }
    }
}
