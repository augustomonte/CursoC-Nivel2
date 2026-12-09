using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1
{
    internal class Telefono
    {

        public Telefono(string marca, string modelo) 
        {
            this.marca = marca;
            this.modelo = modelo;
        }

        public Telefono(string marca, string modelo, string numero) 
        {
            this.marca = marca;
            this.modelo = modelo;
            this.NumeroTelefonico = numero;
        }
        public Telefono() { }


        private string modelo;
        private string marca;
        public string NumeroTelefonico { get; set; }
        private int codigooperador;

        public string Modelo 
        {
            get { return modelo; }
        }

        public string Marca 
        {
            get { return marca; }
        }

        public int CodigoOperador 
        {
            get { return codigooperador; }
            set { if (value == 1 || value == 2 || value == 3) { codigooperador = value; } else { codigooperador = 0; } }
        }


        public void Llamar() 
        {
            Console.WriteLine("Realizando Llamada...");
        }

        public void Llamar(string contacto) 
        {
            Console.WriteLine("LLamando a " + contacto + "...");
        }

        public void Llamar(Telefono t) 
        {
            Console.WriteLine(marca + " " + modelo);
            Console.WriteLine("LLamando a " + t.NumeroTelefonico + "...");
        }
    }
}
