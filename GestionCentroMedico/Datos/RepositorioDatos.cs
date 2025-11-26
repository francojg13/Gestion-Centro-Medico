using System;
using System.Collections.Generic;
using System.Linq;
using GestionCentroMedico.Modelos;

namespace GestionCentroMedico.Datos
{
    public class RepositorioDatos
    {
        // Managers para cada tipo de dato
        private JsonManager<Paciente> managerPacientes;
        private JsonManager<Medico> managerMedicos;
        private JsonManager<FichaMedica> managerFichas;
        private JsonManager<Usuario> managerUsuarios;

        // Listas en memoria
        private List<Paciente> pacientes;
        private List<Medico> medicos;
        private List<FichaMedica> fichasMedicas;
        private List<Usuario> usuarios;

        // Singleton para tener una única instancia
        private static RepositorioDatos instancia;

        // Constructor privado
        private RepositorioDatos()
        {
            // Inicializar los managers
            managerPacientes = new JsonManager<Paciente>("pacientes.json");
            managerMedicos = new JsonManager<Medico>("medicos.json");
            managerFichas = new JsonManager<FichaMedica>("fichasMedicas.json");
            managerUsuarios = new JsonManager<Usuario>("usuarios.json");

            // Cargar datos desde JSON
            CargarDatos();

            // Crear usuario admin por defecto si no existe
            CrearUsuarioAdminPorDefecto();
        }

        // Método para obtener la instancia única
        public static RepositorioDatos ObtenerInstancia()
        {
            if (instancia == null)
            {
                instancia = new RepositorioDatos();
            }
            return instancia;
        }

        // Cargar todos los datos desde JSON
        private void CargarDatos()
        {
            pacientes = managerPacientes.Cargar();
            medicos = managerMedicos.Cargar();
            fichasMedicas = managerFichas.Cargar();
            usuarios = managerUsuarios.Cargar();
        }

        // Crear usuario administrador por defecto
        private void CrearUsuarioAdminPorDefecto()
        {
            if (usuarios.Count == 0)
            {
                Usuario admin = new Usuario("admin", "admin123", "Administrador del Sistema", RolUsuario.Administrador);
                usuarios.Add(admin);
                managerUsuarios.Guardar(usuarios);
            }
        }

        // ==================== MÉTODOS PARA PACIENTES ====================

        // Obtener todos los pacientes
        public List<Paciente> ObtenerPacientes()
        {
            return pacientes;
        }

        // Obtener paciente por DNI
        public Paciente ObtenerPacientePorDNI(string dni)
        {
            return pacientes.FirstOrDefault(p => p.DNI == dni);
        }

        // Agregar paciente
        public bool AgregarPaciente(Paciente paciente)
        {
            try
            {
                // Verificar que no exista un paciente con ese DNI
                if (ObtenerPacientePorDNI(paciente.DNI) != null)
                {
                    return false; // Ya existe
                }

                pacientes.Add(paciente);
                return managerPacientes.Guardar(pacientes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar paciente: {ex.Message}");
                return false;
            }
        }

        // Modificar paciente
        public bool ModificarPaciente(Paciente pacienteModificado)
        {
            try
            {
                var paciente = ObtenerPacientePorDNI(pacienteModificado.DNI);
                if (paciente == null)
                {
                    return false; // No existe
                }

                // Actualizar datos
                paciente.Nombre = pacienteModificado.Nombre;
                paciente.Apellido = pacienteModificado.Apellido;
                paciente.FechaNacimiento = pacienteModificado.FechaNacimiento;
                paciente.Telefono = pacienteModificado.Telefono;
                paciente.Email = pacienteModificado.Email;
                paciente.Direccion = pacienteModificado.Direccion;
                paciente.ObraSocial = pacienteModificado.ObraSocial;

                return managerPacientes.Guardar(pacientes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar paciente: {ex.Message}");
                return false;
            }
        }

        // Eliminar paciente
        public bool EliminarPaciente(string dni)
        {
            try
            {
                var paciente = ObtenerPacientePorDNI(dni);
                if (paciente == null)
                {
                    return false; // No existe
                }

                pacientes.Remove(paciente);

                // También eliminar su ficha médica si existe
                var ficha = ObtenerFichaPorDNI(dni);
                if (ficha != null)
                {
                    fichasMedicas.Remove(ficha);
                    managerFichas.Guardar(fichasMedicas);
                }

                return managerPacientes.Guardar(pacientes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar paciente: {ex.Message}");
                return false;
            }
        }

        // Buscar pacientes por nombre o apellido
        public List<Paciente> BuscarPacientes(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                return pacientes;
            }

            termino = termino.ToLower();
            return pacientes.Where(p =>
                p.Nombre.ToLower().Contains(termino) ||
                p.Apellido.ToLower().Contains(termino) ||
                p.DNI.Contains(termino)
            ).ToList();
        }

        // ==================== MÉTODOS PARA MÉDICOS ====================

        // Obtener todos los médicos
        public List<Medico> ObtenerMedicos()
        {
            return medicos;
        }

        // Obtener médico por matrícula
        public Medico ObtenerMedicoPorMatricula(string matricula)
        {
            return medicos.FirstOrDefault(m => m.Matricula == matricula);
        }

        // Agregar médico
        public bool AgregarMedico(Medico medico)
        {
            try
            {
                // Verificar que no exista un médico con esa matrícula
                if (ObtenerMedicoPorMatricula(medico.Matricula) != null)
                {
                    return false; // Ya existe
                }

                medicos.Add(medico);
                return managerMedicos.Guardar(medicos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar médico: {ex.Message}");
                return false;
            }
        }

        // Modificar médico
        public bool ModificarMedico(Medico medicoModificado)
        {
            try
            {
                var medico = ObtenerMedicoPorMatricula(medicoModificado.Matricula);
                if (medico == null)
                {
                    return false; // No existe
                }

                // Actualizar datos
                medico.Nombre = medicoModificado.Nombre;
                medico.Apellido = medicoModificado.Apellido;
                medico.Especialidad = medicoModificado.Especialidad;
                medico.Telefono = medicoModificado.Telefono;
                medico.Email = medicoModificado.Email;
                medico.Activo = medicoModificado.Activo;

                return managerMedicos.Guardar(medicos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar médico: {ex.Message}");
                return false;
            }
        }

        // Eliminar médico
        public bool EliminarMedico(string matricula)
        {
            try
            {
                var medico = ObtenerMedicoPorMatricula(matricula);
                if (medico == null)
                {
                    return false; // No existe
                }

                medicos.Remove(medico);
                return managerMedicos.Guardar(medicos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar médico: {ex.Message}");
                return false;
            }
        }

        // Buscar médicos por nombre, apellido o especialidad
        public List<Medico> BuscarMedicos(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                return medicos;
            }

            termino = termino.ToLower();
            return medicos.Where(m =>
                m.Nombre.ToLower().Contains(termino) ||
                m.Apellido.ToLower().Contains(termino) ||
                m.Especialidad.ToLower().Contains(termino) ||
                m.Matricula.Contains(termino)
            ).ToList();
        }

        // Obtener médicos activos
        public List<Medico> ObtenerMedicosActivos()
        {
            return medicos.Where(m => m.Activo).ToList();
        }

        // ==================== MÉTODOS PARA FICHAS MÉDICAS ====================

        // Obtener todas las fichas
        public List<FichaMedica> ObtenerFichas()
        {
            return fichasMedicas;
        }

        // Obtener ficha por DNI del paciente
        public FichaMedica ObtenerFichaPorDNI(string dni)
        {
            return fichasMedicas.FirstOrDefault(f => f.DNIPaciente == dni);
        }

        // Crear ficha médica para un paciente
        public bool CrearFichaMedica(FichaMedica ficha)
        {
            try
            {
                // Verificar que no exista ya una ficha para ese paciente
                if (ObtenerFichaPorDNI(ficha.DNIPaciente) != null)
                {
                    return false; // Ya existe
                }

                fichasMedicas.Add(ficha);
                return managerFichas.Guardar(fichasMedicas);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear ficha médica: {ex.Message}");
                return false;
            }
        }

        // Modificar ficha médica
        public bool ModificarFichaMedica(FichaMedica fichaModificada)
        {
            try
            {
                var ficha = ObtenerFichaPorDNI(fichaModificada.DNIPaciente);
                if (ficha == null)
                {
                    return false; // No existe
                }

                // Actualizar datos
                ficha.ObservacionesGenerales = fichaModificada.ObservacionesGenerales;
                ficha.Alergias = fichaModificada.Alergias;
                ficha.GrupoSanguineo = fichaModificada.GrupoSanguineo;
                ficha.EnfermedadesCronicas = fichaModificada.EnfermedadesCronicas;
                ficha.HistorialConsultas = fichaModificada.HistorialConsultas;
                ficha.UltimaActualizacion = DateTime.Now;

                return managerFichas.Guardar(fichasMedicas);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar ficha médica: {ex.Message}");
                return false;
            }
        }

        // Agregar consulta a una ficha
        public bool AgregarConsulta(string dniPaciente, Consulta consulta)
        {
            try
            {
                var ficha = ObtenerFichaPorDNI(dniPaciente);
                if (ficha == null)
                {
                    return false; // No existe la ficha
                }

                ficha.AgregarConsulta(consulta);
                return managerFichas.Guardar(fichasMedicas);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar consulta: {ex.Message}");
                return false;
            }
        }

        // ==================== MÉTODOS GENERALES ====================

        // Guardar todos los datos
        public bool GuardarTodo()
        {
            bool exitoPacientes = managerPacientes.Guardar(pacientes);
            bool exitoMedicos = managerMedicos.Guardar(medicos);
            bool exitoFichas = managerFichas.Guardar(fichasMedicas);

            return exitoPacientes && exitoMedicos && exitoFichas;
        }

        // Recargar todos los datos desde JSON
        public void RecargarDatos()
        {
            CargarDatos();
        }

        // ==================== MÉTODOS PARA USUARIOS ====================

        // Obtener todos los usuarios
        public List<Usuario> ObtenerUsuarios()
        {
            return usuarios;
        }

        // Obtener usuario por nombre de usuario
        public Usuario ObtenerUsuarioPorNombre(string nombreUsuario)
        {
            return usuarios.FirstOrDefault(u => u.NombreUsuario.Equals(nombreUsuario, StringComparison.OrdinalIgnoreCase));
        }

        // Autenticar usuario
        public Usuario AutenticarUsuario(string nombreUsuario, string contrasena)
        {
            var usuario = ObtenerUsuarioPorNombre(nombreUsuario);

            if (usuario != null && usuario.Activo && usuario.VerificarContrasena(contrasena))
            {
                return usuario;
            }

            return null;
        }

        // Agregar usuario
        public bool AgregarUsuario(Usuario usuario)
        {
            try
            {
                if (ObtenerUsuarioPorNombre(usuario.NombreUsuario) != null)
                {
                    return false; // Ya existe
                }

                usuarios.Add(usuario);
                return managerUsuarios.Guardar(usuarios);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar usuario: {ex.Message}");
                return false;
            }
        }

        // Modificar usuario
        public bool ModificarUsuario(Usuario usuarioModificado)
        {
            try
            {
                var usuario = ObtenerUsuarioPorNombre(usuarioModificado.NombreUsuario);
                if (usuario == null)
                {
                    return false;
                }

                usuario.Contrasena = usuarioModificado.Contrasena;
                usuario.NombreCompleto = usuarioModificado.NombreCompleto;
                usuario.Rol = usuarioModificado.Rol;
                usuario.Activo = usuarioModificado.Activo;

                return managerUsuarios.Guardar(usuarios);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar usuario: {ex.Message}");
                return false;
            }
        }

        // Eliminar usuario
        public bool EliminarUsuario(string nombreUsuario)
        {
            try
            {
                var usuario = ObtenerUsuarioPorNombre(nombreUsuario);
                if (usuario == null)
                {
                    return false;
                }

                usuarios.Remove(usuario);
                return managerUsuarios.Guardar(usuarios);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar usuario: {ex.Message}");
                return false;
            }
        }
    }
}