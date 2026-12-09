using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Bienvenido al programa");

            cboHincha.Items.Add("Racing");
            cboHincha.Items.Add("River");
            cboHincha.Items.Add("Boca");
            cboHincha.Items.Add("San Lorenzo");
            cboHincha.Items.Add("Independiente");
            cboHincha.Items.Add("Velez");
            cboHincha.Items.Add("Estudiantes de la Plata");
        }

        private void btnIngreso_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            DateTime nacimiento = dtpFechaNacimiento.Value;
            string hincha = cboHincha.SelectedItem.ToString();
            string discapacidad = ckbDiscapacidad.Checked == true ? "Discapacitado" : "No Discapacitado";

            string estadocivil;
            if (rbSoltero.Checked)
            {
                estadocivil = "Soltero";
            }
            else
            {
                estadocivil = "Casado";
            }

            Persona p1 = new Persona(nombre, apellido, nacimiento, hincha, discapacidad, estadocivil);

            lvElementos.Items.Add(p1.Nombre);
            lvElementos.Items.Add(p1.Apellido);
            lvElementos.Items.Add(p1.Nacimiento.ToString());
            lvElementos.Items.Add(p1.Hincha);
            lvElementos.Items.Add(p1.Discapacitado);
            lvElementos.Items.Add(p1.EstadoCivil);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSaludar_MouseUp(object sender, MouseEventArgs e)
        {

        }

        private void btnSaludar_MouseMove(object sender, MouseEventArgs e)
        {
            lblNombre.BackColor = Color.LightBlue;
        }

        private void btnVerPerfil_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            DateTime nacimiento = dtpFechaNacimiento.Value;
            string hincha = cboHincha.SelectedItem.ToString();
            string discapacidad = ckbDiscapacidad.Checked == true ? "Discapacitado" : "No Discapacitado";

            string estadocivil;
            if (rbSoltero.Checked)
            {
                estadocivil = "Soltero";
            }
            else 
            {
                estadocivil = "Casado";
            }

            Persona p1 = new Persona(nombre, apellido, nacimiento, hincha, discapacidad, estadocivil);

            MessageBox.Show(p1.Nombre + "\n" + p1.Apellido + "\n" + p1.Nacimiento + "\n" + p1.Hincha + "\n" + p1.Discapacitado + "\n" + p1.EstadoCivil);

        }
    }
}
