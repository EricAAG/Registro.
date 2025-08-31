using System;

namespace Registro
{
    internal class Profesor : Persona
    {
        public string Materia { get; set; }

        public Profesor(string nombre, string apellido, int edad, string materia)
            : base(nombre, apellido, edad)
        {
            Materia = materia;
            Tipo = "Profesor";
        }

        // Sobrescribir el método MostrarDatos
        public override string MostrarDatos()
        {
            return $"{base.MostrarDatos()}, Materia: {Materia}";
        }
    }
}
