using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace GestionCentroMedico.Datos
{
    public class JsonManager<T> where T : class
    {
        private string rutaArchivo;

        // Constructor: recibe la ruta del archivo JSON
        public JsonManager(string nombreArchivo)
        {
            // Obtener la carpeta "Data" en el directorio de la aplicación
            string carpetaData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

            // Crear la carpeta si no existe
            if (!Directory.Exists(carpetaData))
            {
                Directory.CreateDirectory(carpetaData);
            }

            // Ruta completa del archivo
            rutaArchivo = Path.Combine(carpetaData, nombreArchivo);
        }

        // Método para guardar una lista de objetos en JSON
        public bool Guardar(List<T> datos)
        {
            try
            {
                // Serializar la lista a JSON con formato legible
                string json = JsonConvert.SerializeObject(datos, Formatting.Indented);

                // Escribir el JSON en el archivo
                File.WriteAllText(rutaArchivo, json);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar: {ex.Message}");
                return false;
            }
        }

        // Método para cargar la lista de objetos desde JSON
        public List<T> Cargar()
        {
            try
            {
                // Si el archivo no existe, devolver lista vacía
                if (!File.Exists(rutaArchivo))
                {
                    return new List<T>();
                }

                // Leer el contenido del archivo
                string json = File.ReadAllText(rutaArchivo);

                // Si está vacío, devolver lista vacía
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<T>();
                }

                // Deserializar el JSON a lista de objetos
                List<T> datos = JsonConvert.DeserializeObject<List<T>>(json);

                return datos ?? new List<T>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar: {ex.Message}");
                return new List<T>();
            }
        }

        // Método para verificar si existe el archivo
        public bool ExisteArchivo()
        {
            return File.Exists(rutaArchivo);
        }

        // Método para obtener la ruta completa del archivo
        public string ObtenerRutaArchivo()
        {
            return rutaArchivo;
        }

        // Método para eliminar el archivo (útil para resetear datos)
        public bool EliminarArchivo()
        {
            try
            {
                if (File.Exists(rutaArchivo))
                {
                    File.Delete(rutaArchivo);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar archivo: {ex.Message}");
                return false;
            }
        }
    }
}