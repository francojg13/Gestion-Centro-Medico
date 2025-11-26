using System;
using System.Windows.Forms;
using GestionCentroMedico.Datos;
using GestionCentroMedico.Modelos;
using GestionCentroMedico.Validaciones;

namespace GestionCentroMedico.Formularios
{
    public partial class FormFichaMedica : Form
    {
        private RepositorioDatos repositorio;
        private Paciente paciente;
        private FichaMedica ficha;

        public FormFichaMedica(Paciente paciente)
        {
            InitializeComponent();
            repositorio = RepositorioDatos.ObtenerInstancia();
            this.paciente = paciente;

            // Configurar eventos
            this.Load += FormFichaMedica_Load;
            btnGuardarInfo.Click += BtnGuardarInfo_Click;
            btnAgregarConsulta.Click += BtnAgregarConsulta_Click;
            btnCerrar.Click += BtnCerrar_Click;
        }

        // Al cargar el formulario
        private void FormFichaMedica_Load(object sender, EventArgs e)
        {
            CargarDatosPaciente();
            CargarOCrearFicha();
            ConfigurarGrilla();
        }

        // Cargar datos del paciente (solo lectura)
        private void CargarDatosPaciente()
        {
            txtNombrePaciente.Text = paciente.NombreCompleto();
            txtDNIPaciente.Text = paciente.DNI;
            txtEdad.Text = $"{paciente.ObtenerEdad()} años";
        }

        // Cargar o crear la ficha médica
        private void CargarOCrearFicha()
        {
            ficha = repositorio.ObtenerFichaPorDNI(paciente.DNI);

            if (ficha == null)
            {
                // Crear nueva ficha
                ficha = new FichaMedica(paciente.DNI, paciente.NombreCompleto());
                bool exito = repositorio.CrearFichaMedica(ficha);

                if (exito)
                {
                    MessageBox.Show("Se ha creado una nueva ficha médica para este paciente",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            // Cargar datos de la ficha
            txtGrupoSanguineo.Text = ficha.GrupoSanguineo;
            txtAlergias.Text = ficha.Alergias;
            txtEnfermedadesCronicas.Text = ficha.EnfermedadesCronicas;
            txtObservaciones.Text = ficha.ObservacionesGenerales;

            // Cargar historial de consultas
            CargarHistorialConsultas();
        }

        // Configurar la grilla de consultas
        private void ConfigurarGrilla()
        {
            dgvConsultas.AutoGenerateColumns = false;
            dgvConsultas.Columns.Clear();

            dgvConsultas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Fecha",
                HeaderText = "Fecha",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dgvConsultas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NombreMedico",
                HeaderText = "Médico",
                Width = 150
            });

            dgvConsultas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Motivo",
                HeaderText = "Motivo",
                Width = 200
            });

            dgvConsultas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Diagnostico",
                HeaderText = "Diagnóstico",
                Width = 200
            });
        }

        // Cargar historial de consultas
        private void CargarHistorialConsultas()
        {
            try
            {
                dgvConsultas.DataSource = null;

                // Usar BindingSource para estabilizar CurrencyManager
                var bs = new BindingSource();
                bs.DataSource = ficha?.HistorialConsultas ?? new System.Collections.Generic.List<Consulta>();
                dgvConsultas.DataSource = bs;

                // Evitar selección/celda actual inválida que puede provocar CurrencyManager.Item(-1)
                try
                {
                    dgvConsultas.ClearSelection();
                    if (dgvConsultas.Rows.Count > 0)
                    {
                        dgvConsultas.CurrentCell = null;
                      }
                }
                catch
                {
                    // Ignorar errores de inicialización del control
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar historial de consultas: {ex.Message}");
            }
        }

        // Guardar información general
        private void BtnGuardarInfo_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones: grupo sanguíneo permite + y -, otros campos no permiten símbolos
                string grupo = txtGrupoSanguineo.Text.Trim();
                if (!Validaciones.Validaciones.ValidarGrupoSanguineo(grupo))
                {
                    MessageBox.Show("Grupo sanguíneo inválido. Formatos aceptados: A+, A-, B+, B-, AB+, AB-, O+, O-", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGrupoSanguineo.Focus();
                    return;
                }

                if (!Validaciones.Validaciones.ValidarCampoSinSimbolos(txtAlergias.Text.Trim()))
                {
                    MessageBox.Show("El campo Alergias no puede contener símbolos especiales", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAlergias.Focus();
                    return;
                }

                if (!Validaciones.Validaciones.ValidarCampoSinSimbolos(txtEnfermedadesCronicas.Text.Trim()))
                {
                    MessageBox.Show("El campo Enfermedades Crónicas no puede contener símbolos especiales", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEnfermedadesCronicas.Focus();
                    return;
                }

                if (!Validaciones.Validaciones.ValidarCampoSinSimbolos(txtObservaciones.Text.Trim()))
                {
                    MessageBox.Show("El campo Observaciones no puede contener símbolos especiales", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtObservaciones.Focus();
                    return;
                }

                ficha.GrupoSanguineo = grupo;
                ficha.Alergias = txtAlergias.Text.Trim();
                ficha.EnfermedadesCronicas = txtEnfermedadesCronicas.Text.Trim();
                ficha.ObservacionesGenerales = txtObservaciones.Text.Trim();

                bool exito = repositorio.ModificarFichaMedica(ficha);

                if (exito)
                {
                    MessageBox.Show("Información guardada correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al guardar la información", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Agregar nueva consulta
        private void BtnAgregarConsulta_Click(object sender, EventArgs e)
        {
            FormAgregarConsulta formConsulta = new FormAgregarConsulta();

            if (formConsulta.ShowDialog() == DialogResult.OK)
            {
                Consulta nuevaConsulta = formConsulta.ObtenerConsulta();

                bool exito = repositorio.AgregarConsulta(paciente.DNI, nuevaConsulta);

                if (exito)
                {
                    MessageBox.Show("Consulta agregada correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Recargar ficha y consultas
                    ficha = repositorio.ObtenerFichaPorDNI(paciente.DNI);
                    CargarHistorialConsultas();
                }
                else
                {
                    MessageBox.Show("Error al agregar la consulta", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Cerrar formulario
        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}