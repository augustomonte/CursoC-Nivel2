using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto1
{
    internal class Botella
    {

        public Botella() { }

        public Botella(string color, string material, float contenido = 0) 
        {
            this.color = color;
            this.material = material;
            this.Contenido = contenido;
        }

        // Botella: Capacidad, Color, Material

        public int Capacidad { get; set; }
        private string color;
        private string material;
        public float Contenido { get; set; }


        public string getColor() 
        {
            return color;
        }
        public string Material 
        {
            get { return material; }
        }



        public void RecargarBotella() 
        {
            Console.WriteLine("Recargando 50ml a la botella...");
            Contenido += 50;
        }
    }
}
