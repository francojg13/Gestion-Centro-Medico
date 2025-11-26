using System;
using System.Windows.Forms;
using GestionCentroMedico.Datos;
using GestionCentroMedico.Modelos;
using GestionCentroMedico.Validaciones;

namespace GestionCentroMedico.Formularios
{
    public partial class FormMedicos : Form
    {
        private RepositorioDatos repositorio;
        private bool modoEdicion = false;
        private string matriculaOriginal = "";
        private bool cargandoDatos = false; // Flag para evitar bucle infinito

        public FormMedicos()
        {
            InitializeComponent();
            repositorio = RepositorioDatos.ObtenerInstancia();

            // Configurar eventos
            this.Load += FormMedicos_Load;
            btnNuevo.Click += BtnNuevo_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += BtnCancelar_Click;
            btnCerrar.Click += BtnCerrar_Click;
            btnBuscar.Click += BtnBuscar_Click;
            dgvMedicos.CellClick += DgvMedicos_CellClick;
            txtBuscar.KeyPress += TxtBuscar_KeyPress;

            // Cargar especialidades
            CargarEspecialidades();
        }

        // Cargar lista de especialidades médicas
        private void CargarEspecialidades()
        {
            cboEspecialidad.Items.Clear();
            cboEspecialidad.Items.Add("Cardiología");
            cboEspecialidad.Items.Add("Clínica Médica");
            cboEspecialidad.Items.Add("Dermatología");
            cboEspecialidad.Items.Add("Endocrinología");
            cboEspecialidad.Items.Add("Gastroenterología");
            cboEspecialidad.Items.Add("Ginecología");
            cboEspecialidad.Items.Add("Neurología");
            cboEspecialidad.Items.Add("Nutrición");
            cboEspecialidad.Items.Add("Oftalmología");
            cboEspecialidad.Items.Add("Oncología");
            cboEspecialidad.Items.Add("Otorrinolaringología");
            cboEspecialidad.Items.Add("Pediatría");
            cboEspecialidad.Items.Add("Psiquiatría");
            cboEspecialidad.Items.Add("Traumatología");
            cboEspecialidad.Items.Add("Urología");
            cboEspecialidad.Items.Add("Kinesiología");
            cboEspecialidad.Items.Add("Odontología");
            cboEspecialidad.Items.Add("Otra");

            // Seleccionar el primero por defecto
            if (cboEspecialidad.Items.Count > 0)
                cboEspecialidad.SelectedIndex = 0;
        }

        // Evento al cargar el formulario
        private void FormMedicos_Load(object sender, EventArgs e)
        {
            CargarGrilla();
            LimpiarCampos();
            BloquearCampos();
            ConfigurarBotones(false);
        }

        // Cargar datos en la grilla
        private void CargarGrilla()
        {
            dgvMedicos.DataSource = null;

            // Usar BindingSource para estabilizar CurrencyManager
            var bs = new BindingSource();
            bs.DataSource = repositorio.ObtenerMedicos();
            dgvMedicos.DataSource = bs;

            // Ocultar columnas innecesarias
            if (dgvMedicos.Columns["FechaAlta"] != null)
                dgvMedicos.Columns["FechaAlta"].Visible = false;

            // Evitar que el DataGridView tenga una celda actual inmediatamente
            try
            {
                dgvMedicos.ClearSelection();
                if (dgvMedicos.Rows.Count > 0)
                {
                    dgvMedicos.CurrentCell = null;
                }
            }
            catch
            {
                // Ignorar errores si el control no está listo
            }
        }

        // Buscar médicos
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string termino = txtBuscar.Text.Trim();
            dgvMedicos.DataSource = null;

            var bs = new BindingSource();
            bs.DataSource = repositorio.BuscarMedicos(termino);
            dgvMedicos.DataSource = bs;

            // Ocultar columna si existe
            if (dgvMedicos.Columns["FechaAlta"] != null)
                dgvMedicos.Columns["FechaAlta"].Visible = false;

            try
            {
                dgvMedicos.ClearSelection();
                if (dgvMedicos.Rows.Count > 0)
                    dgvMedicos.CurrentCell = null;
            }
            catch { }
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
            chkActivo.Checked = true; // Por defecto activo
            txtMatricula.Focus();
        }

        // Botón Guardar
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Medico medico = new Medico
                {
                    Matricula = txtMatricula.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Especialidad = cboEspecialidad.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Activo = chkActivo.Checked
                };

                bool exito = repositorio.AgregarMedico(medico);

                if (exito)
                {
                    MessageBox.Show("Médico guardado correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarGrilla();
                    LimpiarCampos();
                    BloquearCampos();
                    ConfigurarBotones(false);
                }
                else
                {
                    MessageBox.Show("Ya existe un médico con esa matrícula", "Error",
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
            if (dgvMedicos.Rows.Count == 0)
            {
                MessageBox.Show("No hay médicos para modificar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvMedicos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un médico de la lista para modificar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que los campos tengan datos
            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                MessageBox.Show("Debe seleccionar un médico de la lista", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!modoEdicion)
            {
                // Modo edición activado
                modoEdicion = true;
                matriculaOriginal = txtMatricula.Text;
                DesbloquearCampos();
                txtMatricula.Enabled = false; // No permitir cambiar la matrícula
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
                    Medico medico = new Medico
                    {
                        Matricula = matriculaOriginal,
                        Nombre = txtNombre.Text.Trim(),
                        Apellido = txtApellido.Text.Trim(),
                        Especialidad = cboEspecialidad.Text.Trim(),
                        Telefono = txtTelefono.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Activo = chkActivo.Checked
                    };

                    bool exito = repositorio.ModificarMedico(medico);

                    if (exito)
                    {
                        MessageBox.Show("Médico modificado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarGrilla();
                        LimpiarCampos();
                        BloquearCampos();
                        ConfigurarBotones(false);
                        modoEdicion = false;
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar el médico", "Error",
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
            if (dgvMedicos.Rows.Count == 0)
            {
                MessageBox.Show("No hay médicos para eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvMedicos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un médico de la lista para eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que los campos tengan datos
            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                MessageBox.Show("Debe seleccionar un médico de la lista", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                $"¿Está seguro de eliminar al médico {txtNombre.Text} {txtApellido.Text}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    bool exito = repositorio.EliminarMedico(txtMatricula.Text);

                    if (exito)
                    {
                        MessageBox.Show("Médico eliminado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarGrilla();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el médico", "Error",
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
        private void DgvMedicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignorar clic en headers
            if (e.RowIndex < 0)
                return;

            // Seleccionar la fila clicada explícitamente
            dgvMedicos.ClearSelection();
            if (e.RowIndex < dgvMedicos.Rows.Count)
                dgvMedicos.Rows[e.RowIndex].Selected = true;

            CargarDatosMedicoSeleccionado(e.RowIndex);
        }

        // Método unificado para cargar datos del médico seleccionado (por índice)
        private void CargarDatosMedicoSeleccionado(int rowIndex = -1)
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

                DataGridViewRow fila = null;

                if (rowIndex >= 0 && rowIndex < dgvMedicos.Rows.Count)
                {
                    fila = dgvMedicos.Rows[rowIndex];
                }
                else if (dgvMedicos.SelectedRows.Count > 0)
                {
                    fila = dgvMedicos.SelectedRows[0];
                }

                if (fila == null)
                    return;

                // Verificar que la fila tenga las columnas necesarias y asignar con seguridad
                if (fila.Cells["Matricula"] != null)
                    txtMatricula.Text = fila.Cells["Matricula"].Value?.ToString() ?? "";

                if (fila.Cells["Nombre"] != null)
                    txtNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? "";

                if (fila.Cells["Apellido"] != null)
                    txtApellido.Text = fila.Cells["Apellido"].Value?.ToString() ?? "";

                if (fila.Cells["Especialidad"] != null)
                    cboEspecialidad.Text = fila.Cells["Especialidad"].Value?.ToString() ?? "";

                if (fila.Cells["Telefono"] != null)
                    txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString() ?? "";

                if (fila.Cells["Email"] != null)
                    txtEmail.Text = fila.Cells["Email"].Value?.ToString() ?? "";

                if (fila.Cells["Activo"] != null && fila.Cells["Activo"].Value != null)
                    chkActivo.Checked = Convert.ToBoolean(fila.Cells["Activo"].Value);
            }
            catch (Exception ex)
            {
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
            // Validar Matrícula
            if (!Validaciones.Validaciones.ValidarMatricula(txtMatricula.Text, out string mensajeMatricula))
            {
                MessageBox.Show(mensajeMatricula, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatricula.Focus();
                return false;
            }

            // Validar Nombre
            if (!Validaciones.Validaciones.ValidarNombre(txtNombre.Text))
            {
                MessageBox.Show("El nombre solo debe contener letras y espacios", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            // Validar Apellido
            if (!Validaciones.Validaciones.ValidarApellido(txtApellido.Text))
            {
                MessageBox.Show("El apellido solo debe contener letras y espacios", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return false;
            }

            // Validar Especialidad
            if (string.IsNullOrWhiteSpace(cboEspecialidad.Text))
            {
                MessageBox.Show("La especialidad es obligatoria", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboEspecialidad.Focus();
                return false;
            }

            // Validar Teléfono (si no está vacío)
            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                if (!Validaciones.Validaciones.ValidarTelefonoArgentino(txtTelefono.Text))
                {
                    MessageBox.Show("El formato del teléfono no es válido. Ej: 3815551234 o 011-5551-2345", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefono.Focus();
                    return false;
                }
            }

            // Validar Email (si no está vacío)
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!Validaciones.Validaciones.ValidarEmail(txtEmail.Text))
                {
                    MessageBox.Show("El formato del email no es válido. Ej: ejemplo@correo.com", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return false;
                }
            }

            return true;
        }

        // Limpiar campos
        private void LimpiarCampos()
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            cboEspecialidad.SelectedIndex = 0;
            chkActivo.Checked = true;
        }

        // Bloquear campos
        private void BloquearCampos()
        {
            txtMatricula.Enabled = false;
            txtNombre.Enabled = false;
            txtApellido.Enabled = false;
            cboEspecialidad.Enabled = false;
            txtTelefono.Enabled = false;
            txtEmail.Enabled = false;
            chkActivo.Enabled = false;
        }

        // Desbloquear campos
        private void DesbloquearCampos()
        {
            txtMatricula.Enabled = true;
            txtNombre.Enabled = true;
            txtApellido.Enabled = true;
            cboEspecialidad.Enabled = true;
            txtTelefono.Enabled = true;
            txtEmail.Enabled = true;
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