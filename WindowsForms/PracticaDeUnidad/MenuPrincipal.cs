using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticaDeUnidad
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Bienvenido a AM Sistemas");
        }

        private void frmMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            MessageBox.Show("Gracias por utilizar AM Sistemas");
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Se disparo el Click", "Atencion");
            this.BackColor = Color.Aquamarine;
        }

        private void frmMenu_Click(object sender, EventArgs e)
        {
            MouseEventArgs click = (MouseEventArgs)e;

            if (click.Button == MouseButtons.Left)
            {
                MessageBox.Show("Presiono click izquierdo", "Atencion");
            }
            else if (click.Button == MouseButtons.Right) 
            {
                MessageBox.Show("Presiono click derecho", "Atencion");
            }

            if (click.Button == MouseButtons.Middle) 
            {
                MessageBox.Show("Presiono el boton del medio", "Atencion");
            }
        }

        private void lblNombre_MouseMove(object sender, MouseEventArgs e)
        {
        }


        private void lblNombre_MouseLeave(object sender, EventArgs e)
        {
        }

        private void cargarNuevoEmpleadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNuevoEmpleado ventana = new frmNuevoEmpleado();
            ventana.MdiParent = this;
            ventana.Show();

        }
    }
}
