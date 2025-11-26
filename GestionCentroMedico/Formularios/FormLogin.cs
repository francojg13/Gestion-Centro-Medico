using System;
using System.Windows.Forms;
using GestionCentroMedico.Datos;
using GestionCentroMedico.Modelos;

namespace GestionCentroMedico.Formularios
{
    public partial class FormLogin : Form
    {
        private RepositorioDatos repositorio;
        public Usuario UsuarioAutenticado { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
            repositorio = RepositorioDatos.ObtenerInstancia();

            // Configurar eventos
            btnIngresar.Click += BtnIngresar_Click;
            btnSalir.Click += BtnSalir_Click;
            txtContrasena.KeyPress += TxtContrasena_KeyPress;
            this.Load += FormLogin_Load;
        }

        // Al cargar el formulario
        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        // Permitir login con Enter
        private void TxtContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnIngresar_Click(sender, e);
                e.Handled = true;
            }
        }

        // Botón Ingresar
        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(usuario))
            {
                MessageBox.Show("Por favor ingrese su usuario", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Por favor ingrese su contraseña", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContrasena.Focus();
                return;
            }

            // Intentar autenticar
            UsuarioAutenticado = repositorio.AutenticarUsuario(usuario, contrasena);

            if (UsuarioAutenticado != null)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Error de autenticación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContrasena.Clear();
                txtContrasena.Focus();
            }
        }

        // Botón Salir
        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}