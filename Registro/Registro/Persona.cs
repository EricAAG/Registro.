using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registro
{
    internal class Persona
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }
        public string Tipo { get; set; }

        public Persona() { }

        public Persona(string nombre, string apellido, int edad)
        {
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
        }

        public virtual string MostrarDatos()
        {
            return $"Nombre: {Nombre}, Apellido: {Apellido}, Edad: {Edad}";
        }
    }
}
