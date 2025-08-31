using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registro
{
    internal class Alumno: Persona
    {
        public string Carrera { get; set; }

        public Alumno(string nombre, string apellido, int edad, string carrera)
        {
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
            Carrera = carrera;
            Tipo = "Alumno";
        }

        public override string MostrarDatos()
        {
            return $"{base.MostrarDatos()}, Carrera: {Carrera}";
        }
    }
}

