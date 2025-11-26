using System;
using System.Text.RegularExpressions;

namespace GestionCentroMedico.Validaciones
{
    public static class Validaciones
    {
        // Validar formato de email
        public static bool ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; // Email es opcional, si está vacío es válido

            // Patrón regex para validar email
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, patron);
        }

        // Validar formato de teléfono argentino
        public static bool ValidarTelefonoArgentino(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return true; // Teléfono es opcional

            // Eliminar espacios, guiones y paréntesis para validar solo números
            string telefonoLimpio = Regex.Replace(telefono, @"[\s\-\(\)]", "");

            // Validar que tenga entre 10 y 13 dígitos (con o sin código de país)
            // Ejemplos válidos: 3815551234, 543815551234, 011-5551-2345
            if (telefonoLimpio.Length < 10 || telefonoLimpio.Length > 13)
                return false;

            // Validar que solo contenga dígitos
            return Regex.IsMatch(telefonoLimpio, @"^\d+$");
        }

        // Validar que el nombre solo contenga letras y espacios
        public static bool ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return false; // Nombre es obligatorio

            // Permitir letras (incluyendo acentos), espacios, apóstrofes y guiones
            // Ejemplos válidos: María José, O'Connor, Jean-Pierre
            string patron = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s'\-]+$";
            return Regex.IsMatch(nombre, patron);
        }

        // Validar que el apellido solo contenga letras y espacios
        public static bool ValidarApellido(string apellido)
        {
            return ValidarNombre(apellido); // Usa la misma validación que nombre
        }

        // Validar que la fecha de nacimiento sea válida
        public static bool ValidarFechaNacimiento(DateTime fechaNacimiento, out string mensaje)
        {
            mensaje = string.Empty;

            // No puede ser fecha futura
            if (fechaNacimiento > DateTime.Now)
            {
                mensaje = "La fecha de nacimiento no puede ser futura";
                return false;
            }

            // Calcular edad
            int edad = DateTime.Now.Year - fechaNacimiento.Year;
            if (DateTime.Now.DayOfYear < fechaNacimiento.DayOfYear)
                edad--;

            // Validar rango de edad razonable (0 a 120 años)
            if (edad < 0)
            {
                mensaje = "La fecha de nacimiento no es válida";
                return false;
            }

            if (edad > 120)
            {
                mensaje = "La fecha de nacimiento es demasiado antigua (más de 120 años)";
                return false;
            }

            return true;
        }

        // Validar DNI (solo números, entre 7 y 8 dígitos en Argentina)
        public static bool ValidarDNI(string dni, out string mensaje)
        {
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(dni))
            {
                mensaje = "El DNI es obligatorio";
                return false;
            }

            // Eliminar puntos y espacios
            string dniLimpio = dni.Replace(".", "").Replace(" ", "");

            // Validar que solo contenga números
            if (!Regex.IsMatch(dniLimpio, @"^\d+$"))
            {
                mensaje = "El DNI debe contener solo números";
                return false;
            }

            // Validar longitud (7 u 8 dígitos en Argentina)
            if (dniLimpio.Length < 7 || dniLimpio.Length > 8)
            {
                mensaje = "El DNI debe tener entre 7 y 8 dígitos";
                return false;
            }

            return true;
        }

        // Validar matrícula profesional (solo números)
        public static bool ValidarMatricula(string matricula, out string mensaje)
        {
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(matricula))
            {
                mensaje = "La matrícula es obligatoria";
                return false;
            }

            // Eliminar espacios
            string matriculaLimpia = matricula.Replace(" ", "");

            // Validar que solo contenga números
            if (!Regex.IsMatch(matriculaLimpia, @"^\d+$"))
            {
                mensaje = "La matrícula debe contener solo números";
                return false;
            }

            // Validar longitud mínima (al menos 4 dígitos)
            if (matriculaLimpia.Length < 4)
            {
                mensaje = "La matrícula debe tener al menos 4 dígitos";
                return false;
            }

            return true;
        }

        // Método auxiliar para formatear teléfono argentino
        public static string FormatearTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return string.Empty;

            // Eliminar todo excepto números
            string telefonoLimpio = Regex.Replace(telefono, @"[^\d]", "");

            // Si tiene código de país (54)
            if (telefonoLimpio.StartsWith("54") && telefonoLimpio.Length >= 12)
            {
                return $"+54 {telefonoLimpio.Substring(2, 3)} {telefonoLimpio.Substring(5, 4)}-{telefonoLimpio.Substring(9)}";
            }
            // Si es número de 10 dígitos (código de área + número)
            else if (telefonoLimpio.Length == 10)
            {
                return $"{telefonoLimpio.Substring(0, 3)} {telefonoLimpio.Substring(3, 4)}-{telefonoLimpio.Substring(7)}";
            }

            // Devolver sin formato si no cumple patrones conocidos
            return telefono;
        }

        // Validar dirección: solo letras, números y espacios (opcional)
        public static bool ValidarDireccion(string direccion)
        {
            if (string.IsNullOrWhiteSpace(direccion))
                return true; // Dirección es opcional

            // Permitir letras (con acentos), números y espacios
            string patron = @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]+$";
            return Regex.IsMatch(direccion, patron);
        }

        // Validar campo sin símbolos: solo letras, números y espacios (opcional)
        public static bool ValidarCampoSinSimbolos(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return true; // Campo opcional

            string patron = @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]+$";
            return Regex.IsMatch(texto, patron);
        }

        // Validar grupo sanguíneo (permite A+, A-, B+, B-, AB+, AB-, O+, O-) o valores vacíos
        public static bool ValidarGrupoSanguineo(string grupo)
        {
            if (string.IsNullOrWhiteSpace(grupo))
                return true; // Permitir vacío

            // Normalizar
            string g = grupo.Trim().ToUpper();

            // Permitir también la etiqueta 'NO ESPECIFICADO'
            if (g == "NO ESPECIFICADO")
                return true;

            // Patrón para grupos básicos con signo
            string patron = "^(A|B|AB|O)[+-]$";
            return Regex.IsMatch(g, patron);
        }

        // Validar nombre de usuario (alfanumérico y algunos caracteres permitidos)
        public static bool ValidarNombreUsuario(string nombreUsuario, out string mensaje)
        {
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                mensaje = "El nombre de usuario es obligatorio";
                return false;
            }

            // No permitir espacios en el nombre de usuario
            if (nombreUsuario.Contains(" "))
            {
                mensaje = "El nombre de usuario no puede contener espacios";
                return false;
            }

            // Permitir letras, números, puntos, guiones y guiones bajos
            string patron = "^[a-zA-Z0-9._-]+$";
            if (!Regex.IsMatch(nombreUsuario, patron))
            {
                mensaje = "El nombre de usuario solo puede contener letras, números, puntos, guiones y guiones bajos";
                return false;
            }

            // Longitud mínima y máxima razonable
            if (nombreUsuario.Length < 3 || nombreUsuario.Length > 30)
            {
                mensaje = "El nombre de usuario debe tener entre 3 y 30 caracteres";
                return false;
            }

            return true;
        }

        // Validar contraseña (longitud y composición básica)
        public static bool ValidarContrasena(string contrasena, out string mensaje)
        {
            mensaje = string.Empty;

            if (string.IsNullOrEmpty(contrasena))
            {
                mensaje = "La contraseña es obligatoria";
                return false;
            }

            if (contrasena.Length < 6)
            {
                mensaje = "La contraseña debe tener al menos 6 caracteres";
                return false;
            }

            // Requerir al menos una letra y un número
            if (!Regex.IsMatch(contrasena, @"[A-Za-z]"))
            {
                mensaje = "La contraseña debe contener al menos una letra";
                return false;
            }

            if (!Regex.IsMatch(contrasena, @"\d"))
            {
                mensaje = "La contraseña debe contener al menos un número";
                return false;
            }

            return true;
        }
    }
}