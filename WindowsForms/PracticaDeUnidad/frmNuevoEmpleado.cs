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
    public partial class frmNuevoEmpleado : Form
    {
        public frmNuevoEmpleado()
        {
            InitializeComponent();
        }

        private void btnEmpleado_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "") { txtNombre.BackColor = Color.Red; }
            if (txtDni.Text == "") { txtDni.BackColor = Color.Red; }
            if (txtDireccion.Text == "")
        }

        private void btnEmpleado_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void txtDni_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtDni_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < 48 || e.KeyChar > 59) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void txtNombre_MultilineChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            MessageBox.Show("Nombre, tiene " + txtNombre.Text.Length + " caracteres");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
