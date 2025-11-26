using System;

namespace GestionCentroMedico.Modelos
{
    public class Usuario
    {
        // Propiedades
        public string NombreUsuario { get; set; }
        public string Contrasena { get; set; }
        public string NombreCompleto { get; set; }
        public RolUsuario Rol { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Constructor vacío (necesario para JSON)
        public Usuario()
        {
            FechaCreacion = DateTime.Now;
            Activo = true;
        }

        // Constructor con parámetros
        public Usuario(string nombreUsuario, string contrasena, string nombreCompleto, RolUsuario rol)
        {
            NombreUsuario = nombreUsuario;
            Contrasena = contrasena;
            NombreCompleto = nombreCompleto;
            Rol = rol;
            Activo = true;
            FechaCreacion = DateTime.Now;
        }

        // Método para verificar contraseña
        public bool VerificarContrasena(string contrasena)
        {
            return Contrasena == contrasena;
        }

        // Override ToString
        public override string ToString()
        {
            return $"{NombreCompleto} ({Rol})";
        }
    }

    // Enum para roles de usuario
    public enum RolUsuario
    {
        Administrador,
        Medico,
        Recepcionista
    }
}