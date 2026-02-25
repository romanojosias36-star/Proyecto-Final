using Proyecto_Final.Forms;
using System;
using System.Windows.Forms;

namespace Proyecto_Final
{
    public partial class mainForm : Form
    {
        public mainForm()
        {
            InitializeComponent();
        }

        private void btnPacientes_Click(object sender, EventArgs e)
        {
            FrmPacientes frm = new FrmPacientes();
            frm.Show();
            this.Hide();
        }

        private void btnMedicos_Click(object sender, EventArgs e)
        {
            FrmMedicos frm = new FrmMedicos();
            frm.Show();
            this.Hide();
        }

        private void btnFichaMedicas_Click(object sender, EventArgs e)
        {
            FrmFichaMedica frm = new FrmFichaMedica();
            frm.Show();
            this.Hide();
        }

        private void btnTurnos_Click(object sender, EventArgs e)
        {
            FrmTurnos frm = new FrmTurnos();
            frm.Show();
            this.Hide();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
           
            primer frm = new primer();
            frm.Show();
            this.Close();
        }



        private void btnBucle_Click(object sender, EventArgs e)
        {
            for(int i = 10; i >= 0; i-= 2)
            {
                MessageBox.Show("Mensaje número: " + i);
            }
        }

        private void btnCerrar_Load(object sender, EventArgs e)
        {
          
        }
    }
}
