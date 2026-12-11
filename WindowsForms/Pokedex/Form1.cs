using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;


namespace Pokedex
{
    public partial class frmPrincipal : Form
    {
        private List<Pokemon> listaPokemon;
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void dgvPokemons_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            PokemonNegocio negocio = new PokemonNegocio();

            listaPokemon = negocio.listar();

            dgvPokemons.DataSource = listaPokemon;
            dgvPokemons.Columns["UrlImagen"].Visible = false;
            imgPokemon.Load(listaPokemon[0].UrlImagen);
        }

        private void dgvPokemons_SelectionChanged(object sender, EventArgs e)
        {
            Pokemon seleccionado  = (Pokemon)dgvPokemons.CurrentRow.DataBoundItem;
            CargarImagen(seleccionado.UrlImagen);
        }

        private void CargarImagen(string imagen) 
        {
            try
            {
                imgPokemon.Load(imagen);
            }
            catch (Exception)
            {
                imgPokemon.Load("https://img.magnific.com/vector-premium/icono-marcador-posicion-imagen_990473-9495.jpg?semt=ais_hybrid&w=740&q=80");
                
            }
        }
    }
}
