using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Perro p1 = new Perro("Tito");

            Gato g1 = new Gato("Michi");

            Console.WriteLine("Los gatos hacen: " + g1.Comunicarse());

            Console.WriteLine("Los perros hacen: " + p1.Comunicarse());

            List<Animal> listaAnimales = new List<Animal>();


            listaAnimales.Add(p1);
            listaAnimales.Add(g1);
            listaAnimales.Add(new Tortuga("Manuelita"));

            foreach (Animal item in listaAnimales)
            {
                Console.WriteLine(item.Comunicarse());
            }

            List<Flyable> listaVoladores = new List<Flyable>();

            listaVoladores.Add(new Canario("Jorge"));
            listaVoladores.Add(new Aguila());


            List<Aquatic> listaAcuaticos = new List<Aquatic>();

            listaAcuaticos.Add(new Pez());
            listaAcuaticos.Add(new Tiburon());
            


            Console.ReadKey();
        }
    }
}
