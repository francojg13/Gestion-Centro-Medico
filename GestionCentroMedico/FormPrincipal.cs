using System;
using System.Windows.Forms;
using GestionCentroMedico.Formularios;
using GestionCentroMedico.Modelos;

namespace GestionCentroMedico
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();

            // Configurar eventos de los botones
            this.Load += FormPrincipal_Load;
            this.btnPacientes.Click += new EventHandler(this.btnPacientes_Click);
            this.btnMedicos.Click += new EventHandler(this.btnMedicos_Click);
            this.btnUsuarios.Click += new EventHandler(this.btnUsuarios_Click);
            this.btnSalir.Click += new EventHandler(this.btnSalir_Click);
        }

        // Al cargar el formulario
        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            ConfigurarPermisosPorRol();
            MostrarInfoUsuario();
        }

        // Configurar permisos según el rol del usuario
        private void ConfigurarPermisosPorRol()
        {
            if (Program.UsuarioActual == null)
                return;

            switch (Program.UsuarioActual.Rol)
            {
                case RolUsuario.Administrador:
                    // Admin tiene acceso a todo
                    btnPacientes.Enabled = true;
                    btnMedicos.Enabled = true;
                    btnUsuarios.Visible = true; // Solo admin puede gestionar usuarios
                    break;

                case RolUsuario.Medico:
                    // Médico solo puede ver pacientes (para fichas médicas)
                    btnPacientes.Enabled = true;
                    btnMedicos.Enabled = false;
                    btnUsuarios.Visible = false;
                    break;

                case RolUsuario.Recepcionista:
                    // Recepcionista puede ver todo pero con restricciones internas
                    btnPacientes.Enabled = true;
                    btnMedicos.Enabled = true;
                    btnUsuarios.Visible = false;
                    break;
            }
        }

        // Mostrar información del usuario logueado
        private void MostrarInfoUsuario()
        {
            if (Program.UsuarioActual != null)
            {
                this.Text = $"Gestión Centro Médico - Usuario: {Program.UsuarioActual.NombreCompleto} ({Program.UsuarioActual.Rol})";
            }
        }

        // Evento del botón Gestión de Pacientes
        private void btnPacientes_Click(object sender, EventArgs e)
        {
            FormPacientes formPacientes = new FormPacientes();
            formPacientes.ShowDialog();
        }

        // Evento del botón Gestión de Médicos
        private void btnMedicos_Click(object sender, EventArgs e)
        {
            FormMedicos formMedicos = new FormMedicos();
            formMedicos.ShowDialog();
        }

        // Evento del botón Gestión de Usuarios
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            FormGestionUsuarios formUsuarios = new FormGestionUsuarios();
            formUsuarios.ShowDialog();
        }

        // Evento del botón Salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Confirmar antes de salir
            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}