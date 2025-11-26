using System;
using System.Windows.Forms;
using GestionCentroMedico.Datos;
using GestionCentroMedico.Modelos;
using GestionCentroMedico.Validaciones;

namespace GestionCentroMedico.Formularios
{
    public partial class FormGestionUsuarios : Form
    {
        private RepositorioDatos repositorio;
        private bool modoEdicion = false;
        private string nombreUsuarioOriginal = "";

        public FormGestionUsuarios()
        {
            InitializeComponent();
            repositorio = RepositorioDatos.ObtenerInstancia();

            // Configuro eventos
            this.Load += FormGestionUsuarios_Load;
            btnNuevo.Click += BtnNuevo_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += BtnCancelar_Click;
            btnCerrar.Click += BtnCerrar_Click;
            dgvUsuarios.CellClick += DgvUsuarios_CellClick;
        }

        // Al cargar el formulario
        private void FormGestionUsuarios_Load(object sender, EventArgs e)
        {
            CargarRoles();
            CargarGrilla();
            LimpiarCampos();
            BloquearCampos();
            ConfigurarBotones(false);
        }

        // Cargar roles en el ComboBox
        private void CargarRoles()
        {
            cboRol.Items.Clear();
            cboRol.Items.Add(RolUsuario.Administrador);
            cboRol.Items.Add(RolUsuario.Medico);
            cboRol.Items.Add(RolUsuario.Recepcionista);

            if (cboRol.Items.Count > 0)
                cboRol.SelectedIndex = 0;
        }

        // Cargar datos en la grilla
        private void CargarGrilla()
        {
            dgvUsuarios.DataSource = null;

            // Usar BindingSource para estabilizar CurrencyManager
            var bs = new BindingSource();
            bs.DataSource = repositorio.ObtenerUsuarios();
            dgvUsuarios.DataSource = bs;

            // Ocultar columnas sensibles si existen
            if (dgvUsuarios.Columns["Contrasena"] != null)
                dgvUsuarios.Columns["Contrasena"].Visible = false;

            if (dgvUsuarios.Columns["FechaCreacion"] != null)
                dgvUsuarios.Columns["FechaCreacion"].Visible = false;

            // Evitar que el DataGridView tenga una celda actual inmediatamente
            try
            {
                dgvUsuarios.ClearSelection();
                if (dgvUsuarios.Rows.Count > 0)
                {
                    dgvUsuarios.CurrentCell = null;
                }
            }
            catch
            {
                // Ignorar errores de inicialización
            }
        }

        // Botón Nuevo
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            DesbloquearCampos();
            ConfigurarBotones(true);
            modoEdicion = false;
            txtNombreUsuario.Focus();
        }

        // Botón Guardar
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Usuario usuario = new Usuario
                {
                    NombreUsuario = txtNombreUsuario.Text.Trim(),
                    Contrasena = txtContrasena.Text,
                    NombreCompleto = txtNombreCompleto.Text.Trim(),
                    Rol = (RolUsuario)cboRol.SelectedItem,
                    Activo = chkActivo.Checked
                };

                bool exito = repositorio.AgregarUsuario(usuario);

                if (exito)
                {
                    MessageBox.Show("Usuario guardado correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarGrilla();
                    LimpiarCampos();
                    BloquearCampos();
                    ConfigurarBotones(false);
                }
                else
                {
                    MessageBox.Show("Ya existe un usuario con ese nombre", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Modificar
        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.Rows.Count == 0)
            {
                MessageBox.Show("No hay usuarios para modificar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un usuario de la lista", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MessageBox.Show("Debe seleccionar un usuario de la lista", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!modoEdicion)
            {
                // Modo edición activado
                modoEdicion = true;
                nombreUsuarioOriginal = txtNombreUsuario.Text;
                DesbloquearCampos();
                txtNombreUsuario.Enabled = false; // No permitir cambiar el nombre de usuario
                ConfigurarBotones(true);
                txtContrasena.Focus();
            }
            else
            {
                // Guardar modificaciones
                if (!ValidarCampos())
                    return;

                try
                {
                    Usuario usuario = new Usuario
                    {
                        NombreUsuario = nombreUsuarioOriginal,
                        Contrasena = txtContrasena.Text,
                        NombreCompleto = txtNombreCompleto.Text.Trim(),
                        Rol = (RolUsuario)cboRol.SelectedItem,
                        Activo = chkActivo.Checked
                    };

                    bool exito = repositorio.ModificarUsuario(usuario);

                    if (exito)
                    {
                        MessageBox.Show("Usuario modificado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarGrilla();
                        LimpiarCampos();
                        BloquearCampos();
                        ConfigurarBotones(false);
                        modoEdicion = false;
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar el usuario", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Botón Eliminar
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.Rows.Count == 0)
            {
                MessageBox.Show("No hay usuarios para eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un usuario de la lista", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MessageBox.Show("Debe seleccionar un usuario de la lista", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // No permitir eliminar el usuario actual
            if (txtNombreUsuario.Text.Equals(Program.UsuarioActual.NombreUsuario, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("No puede eliminar el usuario con el que está logueado", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                $"¿Está seguro de eliminar al usuario {txtNombreCompleto.Text}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    bool exito = repositorio.EliminarUsuario(txtNombreUsuario.Text);

                    if (exito)
                    {
                        MessageBox.Show("Usuario eliminado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarGrilla();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el usuario", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Botón Cancelar
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            BloquearCampos();
            ConfigurarBotones(false);
            modoEdicion = false;
        }

        // Botón Cerrar
        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Al hacer clic en una celda de la grilla
        private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Seleccionar la fila clicada explícitamente
            dgvUsuarios.ClearSelection();
            if (e.RowIndex < dgvUsuarios.Rows.Count)
                dgvUsuarios.Rows[e.RowIndex].Selected = true;

            CargarDatosUsuarioSeleccionado(e.RowIndex);
        }

        // Cargar datos del usuario seleccionado
        private void CargarDatosUsuarioSeleccionado(int rowIndex = -1)
        {
            try
            {
                if (modoEdicion)
                    return;

                DataGridViewRow fila = null;

                if (rowIndex >= 0 && rowIndex < dgvUsuarios.Rows.Count)
                {
                    fila = dgvUsuarios.Rows[rowIndex];
                }
                else if (dgvUsuarios.SelectedRows.Count > 0)
                {
                    fila = dgvUsuarios.SelectedRows[0];
                }

                if (fila == null)
                    return;

                txtNombreUsuario.Text = fila.Cells["NombreUsuario"]?.Value?.ToString() ?? "";
                txtContrasena.Text = fila.Cells["Contrasena"]?.Value?.ToString() ?? "";
                txtNombreCompleto.Text = fila.Cells["NombreCompleto"]?.Value?.ToString() ?? "";

                if (fila.Cells["Rol"].Value != null)
                    cboRol.SelectedItem = (RolUsuario)fila.Cells["Rol"].Value;

                if (fila.Cells["Activo"].Value != null)
                    chkActivo.Checked = Convert.ToBoolean(fila.Cells["Activo"].Value);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al seleccionar: {ex.Message}");
            }
        }

        // Validar campos
        private bool ValidarCampos()
        {
            // Validar nombre de usuario (caracteres permitidos, longitud, sin espacios)
            string mensajeUsuario;
            if (!Validaciones.Validaciones.ValidarNombreUsuario(txtNombreUsuario.Text.Trim(), out mensajeUsuario))
            {
                MessageBox.Show(mensajeUsuario, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            // Validar contraseña (mínimo, composición básica)
            string mensajeContrasena;
            if (!Validaciones.Validaciones.ValidarContrasena(txtContrasena.Text, out mensajeContrasena))
            {
                MessageBox.Show(mensajeContrasena, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContrasena.Focus();
                return false;
            }

            // Validar nombre completo (solo letras y espacios)
            if (!Validaciones.Validaciones.ValidarNombre(txtNombreCompleto.Text.Trim()))
            {
                MessageBox.Show("El nombre completo es obligatorio y solo debe contener letras y espacios", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCompleto.Focus();
                return false;
            }

            // Validar rol seleccionado
            if (cboRol.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un rol", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboRol.Focus();
                return false;
            }

            return true;
        }

        // Limpiar campos
        private void LimpiarCampos()
        {
            txtNombreUsuario.Clear();
            txtContrasena.Clear();
            txtNombreCompleto.Clear();
            cboRol.SelectedIndex = 0;
            chkActivo.Checked = true;
        }

        // Bloquear campos
        private void BloquearCampos()
        {
            txtNombreUsuario.Enabled = false;
            txtContrasena.Enabled = false;
            txtNombreCompleto.Enabled = false;
            cboRol.Enabled = false;
            chkActivo.Enabled = false;
        }

        // Desbloquear campos
        private void DesbloquearCampos()
        {
            txtNombreUsuario.Enabled = true;
            txtContrasena.Enabled = true;
            txtNombreCompleto.Enabled = true;
            cboRol.Enabled = true;
            chkActivo.Enabled = true;
        }

        // Configurar estado de botones
        private void ConfigurarBotones(bool enEdicion)
        {
            if (enEdicion)
            {
                btnNuevo.Enabled = false;
                btnGuardar.Enabled = !modoEdicion;
                btnModificar.Text = modoEdicion ? "Guardar Cambios" : "Modificar";
                btnEliminar.Enabled = false;
                btnCancelar.Enabled = true;
            }
            else
            {
                btnNuevo.Enabled = true;
                btnGuardar.Enabled = false;
                btnModificar.Text = "Modificar";
                btnEliminar.Enabled = true;
                btnCancelar.Enabled = false;
            }
        }
    }
}