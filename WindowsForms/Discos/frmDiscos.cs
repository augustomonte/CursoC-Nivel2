using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Discos
{
    public partial class frmDiscos : Form
    {
        private List<Disco> listaDiscos;
        public frmDiscos()
        {
            InitializeComponent();
        }

        private void frmDiscos_Load(object sender, EventArgs e)
        {
            DiscosNegocio negocio = new DiscosNegocio();

            listaDiscos = negocio.listar();

            dgvDiscos.DataSource = listaDiscos;
            dgvDiscos.Columns["UrlTapa"].Visible = false;
            pcbTapaDisco.Load(listaDiscos[0].UrlTapa);
        }

        private void dgvDiscos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDiscos_SelectionChanged(object sender, EventArgs e)
        {
            Disco seleccion = (Disco)dgvDiscos.CurrentRow.DataBoundItem;
            CargarImagen(seleccion.UrlTapa);
        }

        private void CargarImagen(string imagen) 
        {
            try
            {
                pcbTapaDisco.Load(imagen);
            }
            catch (Exception)
            {
                pcbTapaDisco.Load("https://img.magnific.com/vector-premium/icono-marcador-posicion-imagen_990473-9495.jpg?semt=ais_hybrid&w=740&q=80");
            }
        }

        private void pcbTapaDisco_Click(object sender, EventArgs e)
        {

        }
    }
}
