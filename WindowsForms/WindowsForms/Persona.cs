using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsForms
{
    internal class Persona
    {

        public Persona(string nombre, string apellido, DateTime nacimiento, string hincha, string estadocivil, string discapacidad) 
        {
            Nombre = nombre;
            Apellido = apellido;
            Nacimiento = nacimiento;
            Hincha = hincha;
            EstadoCivil = estadocivil;
            Discapacitado = discapacidad;
        }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime Nacimiento { get; set; }
        public string Hincha { get; set; }
        public string EstadoCivil { get; set; }
        public string Discapacitado { get; set; }
    }
}
