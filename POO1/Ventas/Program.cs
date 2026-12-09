using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ventas
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Articulo[] articulos = new Articulo[10];

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Ingrese Codigo de Articulo:");
                articulos[i].CodigoArticulo = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese Precio del artiuclo:");
                articulos[i].Precio = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese Codigo de marca:");
                articulos[i].CodigoMarca = int.Parse(Console.ReadLine());
            }

            for (int x = 0; x < articulos.Length; x++)
            {
                Console.WriteLine("Articulo: " + articulos[x].CodigoArticulo + "\nPrecio: " + articulos[x].Precio + "\nMarca: " + articulos[x].CodigoMarca);
            }


            Venta venta = new Venta();
            Console.WriteLine("Ingrese Venta:");
            Console.WriteLine("Ingrese Codigo de Cliente:");
            venta.CodigoCliente = int.Parse(Console.ReadLine());

            while (venta.CodigoCliente != 0)
            {
                Console.WriteLine("Codigo de Articulo:");
                venta.CodigoArticulo = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese Cantidad:");
                venta.Cantidad = int.Parse(Console.ReadLine());







                Console.WriteLine("Ingrese Codigo de Clinte:");
                venta.CodigoCliente = int.Parse(Console.ReadLine());
            }
            
        }
    }
}
