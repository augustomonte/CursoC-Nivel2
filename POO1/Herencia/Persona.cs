using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    abstract class Persona
    {
        private string nombre;
        private string apellido;
        private string dni;
        public float Sueldo { get; set; }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Apellido 
        {
            get { return apellido; }
        }

        public string DNI 
        {
            get { return dni; }
        }

        public override string ToString()
        {
            return "DNI: " + DNI + "\nNombre: " + Nombre + "\nSueldo: " + Sueldo;

        }
    }
}
