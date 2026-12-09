using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto1
{
    internal class Persona
    {
        // Persona: Edad, Sueldo, Nombre

        private int edad;
        private float sueldo;
        private string nombre;

        public void setEdad(int Edad) 
        {
            edad = Edad;
        }

        public int getEdad() 
        {
            return edad;
        }
    }
}
