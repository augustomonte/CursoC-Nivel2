using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ventas
{
    internal class Articulo
    {
        // Articulo: Cod.Articulo(3 digitos), Precio, Cod.Marca(1 a 10)

        public int CodigoArticulo { get; set; }
        public float Precio { get; set; }
        private int codmarca;

        public int CodigoMarca 
        {
            get { return codmarca; }
            set { if (value > 0 && value < 11) { codmarca = value; } else { codmarca = -1; } }
        }
    }
}
