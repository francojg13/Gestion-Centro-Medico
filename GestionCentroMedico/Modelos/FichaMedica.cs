using System;
using System.Collections.Generic;

namespace GestionCentroMedico.Modelos
{
    // Clase para representar una consulta individual
    public class Consulta
    {
        public DateTime Fecha { get; set; }
        public string MatriculaMedico { get; set; }
        public string NombreMedico { get; set; }
        public string Motivo { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public string Observaciones { get; set; }

        public Consulta()
        {
            Fecha = DateTime.Now;
        }
    }

    // Clase FichaMedica
    public class FichaMedica
    {
        // Propiedades
        public string DNIPaciente { get; set; } // Relación 1 a 1 con Paciente
        public string NombrePaciente { get; set; } // Para facilitar visualización
        public List<Consulta> HistorialConsultas { get; set; }
        public string ObservacionesGenerales { get; set; }
        public string Alergias { get; set; }
        public string GrupoSanguineo { get; set; }
        public string EnfermedadesCronicas { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? UltimaActualizacion { get; set; }

        // Constructor vacío (necesario para JSON)
        public FichaMedica()
        {
            HistorialConsultas = new List<Consulta>();
            FechaCreacion = DateTime.Now;
        }

        // Constructor con parámetros
        public FichaMedica(string dniPaciente, string nombrePaciente)
        {
            DNIPaciente = dniPaciente;
            NombrePaciente = nombrePaciente;
            HistorialConsultas = new List<Consulta>();
            FechaCreacion = DateTime.Now;
            ObservacionesGenerales = string.Empty;
            Alergias = "Ninguna";
            GrupoSanguineo = "No especificado";
            EnfermedadesCronicas = "Ninguna";
        }

        // Método para agregar una consulta
        public void AgregarConsulta(Consulta consulta)
        {
            HistorialConsultas.Add(consulta);
            UltimaActualizacion = DateTime.Now;
        }

        // Método para obtener total de consultas
        public int TotalConsultas()
        {
            return HistorialConsultas.Count;
        }

        // Override ToString
        public override string ToString()
        {
            return $"Ficha Médica - Paciente: {NombrePaciente} (DNI: {DNIPaciente}) - Consultas: {TotalConsultas()}";
        }
    }
}