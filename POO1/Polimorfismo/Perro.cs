using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class Perro : AnimalDomestico
    {

        public Perro(string nombre) 
        {
            Nombre = nombre;
        }

        public Perro(string nombre, string dueño) 
        {
            Nombre = nombre;
            Dueño = dueño;
        }

        public override string Comunicarse()
        {
            return "Guar Guau...";
        }
    }
}
