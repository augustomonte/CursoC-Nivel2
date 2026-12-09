using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Persona p1 = new Persona();

            p1.setEdad(20);


            Botella b1 = new Botella("Aluminio", "Azul");

            Console.WriteLine(b1.Contenido);

            b1.RecargarBotella();

            Console.WriteLine(b1.Contenido);
        }
    }
}
