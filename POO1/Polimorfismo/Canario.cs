using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class Canario : AnimalDomestico, Flyable
    {
        public Canario(string nombre) 
        {
            Nombre = nombre;
        }

        public string volar() 
        {
            return "Vuela como un Canario...";
        }
    }
}
