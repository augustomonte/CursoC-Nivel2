using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace Discos
{
    internal class DiscosNegocio
    {
        public List<Disco> listar() 
        {
            List<Disco> listaDiscos = new List<Disco>();
            SqlConnection conexion = new SqlConnection();
            SqlCommand comando = new SqlCommand();
            SqlDataReader lector;

            try
            {
                conexion.ConnectionString = "server=.\\SQLEXPRESS; database=DISCOS_DB; integrated security=true";
                comando.CommandType = System.Data.  CommandType.Text;
                comando.CommandText = "select Titulo, CantidadCanciones, UrlImagenTapa from DISCOS";
                comando.Connection = conexion;

                conexion.Open();
                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Disco aux = new Disco();
                    aux.Titulo = lector["Titulo"].ToString();
                    aux.CantidadCanciones = lector.GetInt32(1);
                    aux.UrlTapa = lector["UrlImagenTapa"].ToString();

                    listaDiscos.Add(aux);
                }


                conexion.Close();
                return listaDiscos;
            }
            catch (Exception)
            {

                throw;
            }
        }


    }
}
