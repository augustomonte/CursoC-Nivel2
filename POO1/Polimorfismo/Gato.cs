using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class Gato : AnimalDomestico
    {

        public Gato(string nombre) 
        {
            Nombre = nombre;
        }

        public Gato(string nombre, string dueño) 
        {
            Nombre = nombre;
            Dueño = dueño;
        }
        public override string Comunicarse()
        {
            return "Miau miau...";
        }
    }
}
