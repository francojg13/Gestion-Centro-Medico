using System;
using System.Windows.Forms;
using GestionCentroMedico.Datos;
using GestionCentroMedico.Modelos;
using GestionCentroMedico.Validaciones;

namespace GestionCentroMedico.Formularios
{
    public partial class FormPacientes : Form
    {
        private RepositorioDatos repositorio;
        private bool modoEdicion = false;
        private string dniOriginal = "";
        private bool cargandoDatos = false; // Flag para evitar bucle infinito

        public FormPacientes()
        {
            InitializeComponent();
            repositorio = RepositorioDatos.ObtenerInstancia();

            // Configurar eventos
            this.Load += FormPacientes_Load;
            btnNuevo.Click += BtnNuevo_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += BtnCancelar_Click;
            btnCerrar.Click += BtnCerrar_Click;
            btnVerFicha.Click += BtnVerFicha_Click;
            btnBuscar.Click += BtnBuscar_Click;
            dgvPacientes.CellClick += DgvPacientes_CellClick;
            txtBuscar.KeyPress += TxtBuscar_KeyPress;

            // Cargar obras sociales
            CargarObrasSociales();
        }

        // Cargar lista de obras sociales
        private void CargarObrasSociales()
        {
            cboObraSocial.Items.Clear();
            cboObraSocial.Items.Add("Particular (sin obra social)");
            cboObraSocial.Items.Add("OSDE");
            cboObraSocial.Items.Add("Swiss Medical");
            cboObraSocial.Items.Add("Galeno");
            cboObraSocial.Items.Add("Medifé");
            cboObraSocial.Items.Add("IOMA");
            cboObraSocial.Items.Add("PAMI");
            cboObraSocial.Items.Add("OSECAC");
            cboObraSocial.Items.Add("OSDEPYM");
            cboObraSocial.Items.Add("OSPPRA");
            cboObraSocial.Items.Add("OSPRERA");
            cboObraSocial.Items.Add("OSPE");
            cboObraSocial.Items.Add("ACCORD SALUD");
            cboObraSocial.Items.Add("OMINT");
            cboObraSocial.Items.Add("SANCOR SALUD");
            cboObraSocial.Items.Add("HOSPITAL BRITÁNICO");
            cboObraSocial.Items.Add("HOSPITAL ALEMÁN");
            cboObraSocial.Items.Add("HOSPITAL ITALIANO");
            cboObraSocial.Items.Add("PREMEDIC");
            cboObraSocial.Items.Add("UNIÓN PERSONAL");
            cboObraSocial.Items.Add("DASUTEN");
            cboObraSocial.Items.Add("Otra");

            // Seleccionar el primero por defecto
            if (cboObraSocial.Items.Count > 0)
                cboObraSocial.SelectedIndex = 0;
        }

        // Evento al cargar el formulario
        private void FormPacientes_Load(object sender, EventArgs e)
        {
            CargarGrilla();
            LimpiarCampos();
            BloquearCampos();
            ConfigurarBotones(false);
        }

        // Cargar datos en la grilla
        private void CargarGrilla()
        {
            dgvPacientes.DataSource = null;

            // Usar BindingSource para evitar problemas con CurrencyManager
            var bs = new BindingSource();
            bs.DataSource = repositorio.ObtenerPacientes();
            dgvPacientes.DataSource = bs;

            // Ocultar columnas innecesarias
            if (dgvPacientes.Columns["FechaRegistro"] != null)
                dgvPacientes.Columns["FechaRegistro"].Visible = false;

            // Evitar que el DataGridView tenga una celda actual inmediatamente
            try
            {
                dgvPacientes.ClearSelection();
                if (dgvPacientes.Rows.Count > 0)
                {
                    dgvPacientes.CurrentCell = null;
                }
            }
            catch
            {
                // Ignorar errores si el control aún no está completamente inicializado
            }
        }

        // Buscar pacientes
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string termino = txtBuscar.Text.Trim();
            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = repositorio.BuscarPacientes(termino);
        }

        // Buscar al presionar Enter
        private void TxtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnBuscar_Click(sender, e);
                e.Handled = true;
            }
        }

        // Botón Nuevo
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            DesbloquearCampos();
            ConfigurarBotones(true);
            modoEdicion = false;
            txtDNI.Focus();
        }

        // Botón Guardar
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Paciente paciente = new Paciente
                {
                    DNI = txtDNI.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    FechaNacimiento = dtpFechaNacimiento.Value,
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    ObraSocial = cboObraSocial.Text.Trim()
                };

                bool exito = repositorio.AgregarPaciente(paciente);

                if (exito)
                {
                    MessageBox.Show("Paciente guardado correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarGrilla();
                    LimpiarCampos();
                    BloquearCampos();
                    ConfigurarBotones(false);
                }
                else
                {
                    MessageBox.Show("Ya existe un paciente con ese DNI", "Error",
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
            // Validar que haya filas en la grilla
            if (dgvPacientes.Rows.Count == 0)
            {
                MessageBox.Show("No hay pacientes para modificar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvPacientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un paciente de la lista para modificar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que los campos tengan datos (que haya un paciente realmente seleccionado)
            if (string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                MessageBox.Show("Debe seleccionar un paciente de la lista", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!modoEdicion)
            {
                // Modo edición activado
                modoEdicion = true;
                dniOriginal = txtDNI.Text;
                DesbloquearCampos();
                txtDNI.Enabled = false; // No permitir cambiar el DNI
                ConfigurarBotones(true);
                txtNombre.Focus();
            }
            else
            {
                // Guardar modificaciones
                if (!ValidarCampos())
                    return;

                try
                {
                    Paciente paciente = new Paciente
                    {
                        DNI = dniOriginal,
                        Nombre = txtNombre.Text.Trim(),
                        Apellido = txtApellido.Text.Trim(),
                        FechaNacimiento = dtpFechaNacimiento.Value,
                        Telefono = txtTelefono.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Direccion = txtDireccion.Text.Trim(),
                        ObraSocial = cboObraSocial.Text.Trim()
                    };

                    bool exito = repositorio.ModificarPaciente(paciente);

                    if (exito)
                    {
                        MessageBox.Show("Paciente modificado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarGrilla();
                        LimpiarCampos();
                        BloquearCampos();
                        ConfigurarBotones(false);
                        modoEdicion = false;
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar el paciente", "Error",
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
            // Validar que haya filas en la grilla
            if (dgvPacientes.Rows.Count == 0)
            {
                MessageBox.Show("No hay pacientes para eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvPacientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un paciente de la lista para eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que los campos tengan datos (que haya un paciente realmente seleccionado)
            if (string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                MessageBox.Show("Debe seleccionar un paciente de la lista", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                $"¿Está seguro de eliminar al paciente {txtNombre.Text} {txtApellido.Text}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    bool exito = repositorio.EliminarPaciente(txtDNI.Text);

                    if (exito)
                    {
                        MessageBox.Show("Paciente eliminado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarGrilla();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el paciente", "Error",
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

        // Botón Ver Ficha Médica
        private void BtnVerFicha_Click(object sender, EventArgs e)
        {
            // Validar que haya un paciente seleccionado
            if (dgvPacientes.SelectedRows.Count == 0 || string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                MessageBox.Show("Debe seleccionar un paciente de la lista", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el paciente seleccionado
            Paciente pacienteSeleccionado = repositorio.ObtenerPacientePorDNI(txtDNI.Text);

            if (pacienteSeleccionado != null)
            {
                FormFichaMedica formFicha = new FormFichaMedica(pacienteSeleccionado);

                // Mostrar el formulario después de que termine el evento actual para
                // evitar que la interacción del mouse con el DataGridView provoque
                // acceso a un índice inválido en el CurrencyManager.
                this.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        // Intentar limpiar la selección para reducir estados inconsistentes
                        dgvPacientes.ClearSelection();
                    }
                    catch
                    {
                        // Ignorar cualquier error de limpieza de selección
                    }

                    formFicha.ShowDialog();
                }));
            }
        }

        // Al hacer clic en una celda de la grilla
        private void DgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignorar clic en headers
            if (e.RowIndex < 0)
                return;

            CargarDatosPacienteSeleccionado();
        }

        // Método unificado para cargar datos del paciente seleccionado
        private void CargarDatosPacienteSeleccionado()
        {
            // Evitar bucle infinito
            if (cargandoDatos)
                return;

            try
            {
                cargandoDatos = true;

                // Si estamos en modo edición, no actualizar los campos
                if (modoEdicion)
                    return;

                if (dgvPacientes.SelectedRows.Count > 0 && dgvPacientes.Rows.Count > 0)
                {
                    DataGridViewRow fila = dgvPacientes.SelectedRows[0];

                    txtDNI.Text = fila.Cells["DNI"].Value?.ToString() ?? "";
                    txtNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? "";
                    txtApellido.Text = fila.Cells["Apellido"].Value?.ToString() ?? "";

                    if (fila.Cells["FechaNacimiento"].Value != null)
                        dtpFechaNacimiento.Value = Convert.ToDateTime(fila.Cells["FechaNacimiento"].Value);

                    txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString() ?? "";
                    txtEmail.Text = fila.Cells["Email"].Value?.ToString() ?? "";
                    txtDireccion.Text = fila.Cells["Direccion"].Value?.ToString() ?? "";
                    cboObraSocial.Text = fila.Cells["ObraSocial"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier error sin interrumpir el programa
                Console.WriteLine($"Error al seleccionar: {ex.Message}");
            }
            finally
            {
                cargandoDatos = false;
            }
        }

        // Validar campos obligatorios
        private bool ValidarCampos()
        {
            // Validar DNI
            string dniTexto = txtDNI.Text.Trim();
            bool dniValido = Validaciones.Validaciones.ValidarDNI(dniTexto, out string mensajeDNI);

            // DEBUG - Descomentar para ver qué está pasando
            // MessageBox.Show($"DNI: '{dniTexto}'\nLongitud: {dniTexto.Length}\nVálido: {dniValido}\nMensaje: {mensajeDNI}");

            if (!dniValido)
            {
                MessageBox.Show(mensajeDNI, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDNI.Focus();
                return false;
            }

            // Validar Nombre
            string nombreTexto = txtNombre.Text.Trim();
            if (!Validaciones.Validaciones.ValidarNombre(nombreTexto))
            {
                MessageBox.Show("El nombre es obligatorio y solo debe contener letras y espacios", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            // Validar Apellido
            string apellidoTexto = txtApellido.Text.Trim();
            if (!Validaciones.Validaciones.ValidarApellido(apellidoTexto))
            {
                MessageBox.Show("El apellido es obligatorio y solo debe contener letras y espacios", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return false;
            }

            // Validar Fecha de Nacimiento
            if (!Validaciones.Validaciones.ValidarFechaNacimiento(dtpFechaNacimiento.Value, out string mensajeFecha))
            {
                MessageBox.Show(mensajeFecha, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaNacimiento.Focus();
                return false;
            }

            // Validar Teléfono (si no está vacío)
            string telefonoTexto = txtTelefono.Text.Trim();
            if (!string.IsNullOrWhiteSpace(telefonoTexto))
            {
                if (!Validaciones.Validaciones.ValidarTelefonoArgentino(telefonoTexto))
                {
                    MessageBox.Show("El formato del teléfono no es válido.\nEjemplos válidos:\n• 3815551234\n• 011-5551-2345\n• 54 381 555-1234", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefono.Focus();
                    return false;
                }
            }

            // Validar Email (si no está vacío)
            string emailTexto = txtEmail.Text.Trim();
            if (!string.IsNullOrWhiteSpace(emailTexto))
            {
                if (!Validaciones.Validaciones.ValidarEmail(emailTexto))
                {
                    MessageBox.Show("El formato del email no es válido.\nEjemplo: usuario@correo.com", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return false;
                }
            }

            // Validar Dirección (solo letras, números y espacios)
            string direccionTexto = txtDireccion.Text.Trim();
            if (!string.IsNullOrWhiteSpace(direccionTexto))
            {
                if (!Validaciones.Validaciones.ValidarDireccion(direccionTexto))
                {
                    MessageBox.Show("La dirección solo debe contener letras, números y espacios", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDireccion.Focus();
                    return false;
                }
            }

            return true;
        }

        // Limpiar campos
        private void LimpiarCampos()
        {
            txtDNI.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            cboObraSocial.SelectedIndex = 0;
            dtpFechaNacimiento.Value = DateTime.Now;
        }

        // Bloquear campos
        private void BloquearCampos()
        {
            txtDNI.Enabled = false;
            txtNombre.Enabled = false;
            txtApellido.Enabled = false;
            txtTelefono.Enabled = false;
            txtEmail.Enabled = false;
            txtDireccion.Enabled = false;
            cboObraSocial.Enabled = false;
            dtpFechaNacimiento.Enabled = false;
        }

        // Desbloquear campos
        private void DesbloquearCampos()
        {
            txtDNI.Enabled = true;
            txtNombre.Enabled = true;
            txtApellido.Enabled = true;
            txtTelefono.Enabled = true;
            txtEmail.Enabled = true;
            txtDireccion.Enabled = true;
            cboObraSocial.Enabled = true;
            dtpFechaNacimiento.Enabled = true;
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