using System;

namespace GestionCentroMedico.Modelos
{
    public class Medico
    {
        // Propiedades
        public string Matricula { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Especialidad { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public DateTime FechaAlta { get; set; }
        public bool Activo { get; set; }

        // Constructor vacío (necesario para JSON)
        public Medico()
        {
            FechaAlta = DateTime.Now;
            Activo = true;
        }

        // Constructor con parámetros
        public Medico(string matricula, string nombre, string apellido, string especialidad,
                     string telefono, string email)
        {
            Matricula = matricula;
            Nombre = nombre;
            Apellido = apellido;
            Especialidad = especialidad;
            Telefono = telefono;
            Email = email;
            FechaAlta = DateTime.Now;
            Activo = true;
        }

        // Método para obtener nombre completo
        public string NombreCompleto()
        {
            return $"Dr./Dra. {Apellido}, {Nombre}";
        }

        // Override ToString para facilitar debugging
        public override string ToString()
        {
            return $"Médico: {NombreCompleto()} - Matrícula: {Matricula} - {Especialidad}";
        }
    }
}