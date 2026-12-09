using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Persona > Lider > Developer > Tester

            List<Lider> listaLideres = new List<Lider>();


            Lider l1 = new Lider();
            Lider l2 = new Lider();
            Lider l3 = new Lider();

            listaLideres.Add(l1);
            listaLideres.Add(l2);
            listaLideres.Add(l3);

            l1.Sueldo = 100;
            l2.Sueldo = 400;
            l3.Sueldo = 600;

            l1.Nombre = "Augusto";
            l2.Nombre = "Agustina";
            l3.Nombre = "Michi";

            foreach (Lider item in listaLideres)
            {
                Console.WriteLine(item.ToString());
            }


            Persona p1 = new Persona();

            Console.WriteLine("Cantidad de lideres: " + listaLideres.Count());

            Console.ReadKey();
        }
    }
}
