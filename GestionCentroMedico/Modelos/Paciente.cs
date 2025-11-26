using System;

namespace GestionCentroMedico.Modelos
{
    public class Paciente
    {
        // Propiedades
        public string DNI { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public string ObraSocial { get; set; }
        public DateTime FechaRegistro { get; set; }

        // Constructor vacío (necesario para JSON)
        public Paciente()
        {
            FechaRegistro = DateTime.Now;
        }

        // Constructor con parámetros
        public Paciente(string dni, string nombre, string apellido, DateTime fechaNacimiento,
                       string telefono, string email, string direccion, string obraSocial)
        {
            DNI = dni;
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            Telefono = telefono;
            Email = email;
            Direccion = direccion;
            ObraSocial = obraSocial;
            FechaRegistro = DateTime.Now;
        }

        // Método para obtener nombre completo
        public string NombreCompleto()
        {
            return $"{Apellido}, {Nombre}";
        }

        // Método para calcular edad
        public int ObtenerEdad()
        {
            int edad = DateTime.Now.Year - FechaNacimiento.Year;
            if (DateTime.Now.DayOfYear < FechaNacimiento.DayOfYear)
                edad--;
            return edad;
        }

        // Override ToString para facilitar debugging
        public override string ToString()
        {
            return $"Paciente: {NombreCompleto()} - DNI: {DNI}";
        }
    }
}
