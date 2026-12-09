using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioFormulario
{
    public partial class frmDatosPersonales : Form
    {
        public frmDatosPersonales()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            List<Persona> listaPersonas = new List<Persona>();

            if (txtNombre.Text == "") { txtNombre.BackColor = Color.IndianRed; } else { txtNombre.BackColor = SystemColors.Window; }
            if (txtApellido.Text == "") { txtApellido.BackColor = Color.IndianRed; } else { txtApellido.BackColor = SystemColors.Window; }
            if (txtEdad.Text == "") { txtEdad.BackColor = Color.IndianRed; } else { txtEdad.BackColor = SystemColors.Window; }
            if (txtDireccion.Text == "") { txtDireccion.BackColor = Color.IndianRed; } else { txtDireccion.BackColor = SystemColors.Window; }


            // Pinta el TextBox ocn los datos de Persona()
            if (txtNombre.Text != "" && txtApellido.Text != "" && txtEdad.Text != "" && txtDireccion.Text != "") 
            {
                Persona p = new Persona(txtNombre.Text, txtApellido.Text, txtEdad.Text, txtDireccion.Text);

                listaPersonas.Append(p);

                txtResultado.AppendText("Nombre y Apellido: " + p.Nombre + " " + p.Apellido + Environment.NewLine +
                                        "Edad: " + p.Edad + Environment.NewLine +
                                        "Direccion: " + p.Direccion + Environment.NewLine + 
                                        "-----------------------------------------" + Environment.NewLine); 

            }

        }

        private void txtEdad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < 48 || e.KeyChar > 59) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
