using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Telefono t1 = new Telefono("Samsung", "S23 Ultra", "11343434");
            Telefono t2 = new Telefono("Motorola", "Moto E40", "12212323");

            Console.WriteLine(t1.Marca + "\n" + t1.Modelo + "\n" + t1.NumeroTelefonico);

            t1.Llamar();
            t2.Llamar();

            t1.Llamar("Augusto");
            t1.Llamar(t2);


            Console.ReadKey();
        }
    }
}
