using System;
using System.Windows.Forms;
using GestionCentroMedico.Datos;
using GestionCentroMedico.Modelos;

namespace GestionCentroMedico.Formularios
{
    public partial class FormAgregarConsulta : Form
    {
        private RepositorioDatos repositorio;
        private Consulta consultaCreada;

        public FormAgregarConsulta()
        {
            InitializeComponent();
            repositorio = RepositorioDatos.ObtenerInstancia();

            // Configurar eventos
            this.Load += FormAgregarConsulta_Load;
            btnAceptar.Click += BtnAceptar_Click;
            btnCancelar.Click += BtnCancelar_Click;
        }

        // Al cargar el formulario
        private void FormAgregarConsulta_Load(object sender, EventArgs e)
        {
            CargarMedicos();
            dtpFecha.Value = DateTime.Now;
        }

        // Cargar lista de médicos activos
        private void CargarMedicos()
        {
            cboMedico.Items.Clear();

            var medicos = repositorio.ObtenerMedicosActivos();

            foreach (var medico in medicos)
            {
                cboMedico.Items.Add(medico);
            }

            cboMedico.DisplayMember = "NombreCompleto";

            if (cboMedico.Items.Count > 0)
                cboMedico.SelectedIndex = 0;
        }

        // Botón Aceptar
        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Medico medicoSeleccionado = (Medico)cboMedico.SelectedItem;

                consultaCreada = new Consulta
                {
                    Fecha = dtpFecha.Value,
                    MatriculaMedico = medicoSeleccionado.Matricula,
                    NombreMedico = medicoSeleccionado.NombreCompleto(),
                    Motivo = txtMotivo.Text.Trim(),
                    Diagnostico = txtDiagnostico.Text.Trim(),
                    Tratamiento = txtTratamiento.Text.Trim(),
                    Observaciones = txtObservaciones.Text.Trim()
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Cancelar
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Validar campos
        private bool ValidarCampos()
        {
            if (cboMedico.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un médico", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMedico.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("El motivo de la consulta es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMotivo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiagnostico.Text))
            {
                MessageBox.Show("El diagnóstico es obligatorio", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiagnostico.Focus();
                return false;
            }

            return true;
        }

        // Método público para obtener la consulta creada
        public Consulta ObtenerConsulta()
        {
            return consultaCreada;
        }
    }
}