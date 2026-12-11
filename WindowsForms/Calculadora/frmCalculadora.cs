using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class frmCalculadora : Form
    {
        public frmCalculadora()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {

            int a, b, r;

            try
            {

                a = int.Parse(txt1.Text);
                b = int.Parse(txt2.Text);

                r = a + b;

                lblResultado.Text = "= " + r;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ingreso no adecuado");
            }
            finally
            {

            }
        }

        private int calcular() 
        {
            try
            {
                return 1;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
