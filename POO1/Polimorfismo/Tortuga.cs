using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class Tortuga : AnimalDomestico
    {
        public Tortuga(string nombre) 
        {
            Nombre = nombre;
        }

        public override string Comunicarse()
        {
            return "Aaa Aaa..";
        }
    }
}
