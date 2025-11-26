namespace GestionCentroMedico.Formularios
{
    partial class FormAgregarConsulta
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            cboMedico = new ComboBox();
            lblMedico = new Label();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            txtDiagnostico = new TextBox();
            lblDiagnostico = new Label();
            txtTratamiento = new TextBox();
            lblTratamiento = new Label();
            txtObservaciones = new TextBox();
            lblObservaciones = new Label();
            btnAceptar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(12, 20);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(126, 15);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(344, 27);
            dtpFecha.TabIndex = 1;
            // 
            // cboMedico
            // 
            cboMedico.FormattingEnabled = true;
            cboMedico.Location = new Point(126, 48);
            cboMedico.Name = "cboMedico";
            cboMedico.Size = new Size(344, 28);
            cboMedico.TabIndex = 2;
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(12, 51);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(62, 20);
            lblMedico.TabIndex = 3;
            lblMedico.Text = "Médico:";
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(12, 85);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(59, 20);
            lblMotivo.TabIndex = 4;
            lblMotivo.Text = "Motivo:";
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(126, 82);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(344, 27);
            txtMotivo.TabIndex = 5;
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.Location = new Point(126, 115);
            txtDiagnostico.Multiline = true;
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.Size = new Size(344, 80);
            txtDiagnostico.TabIndex = 6;
            // 
            // lblDiagnostico
            // 
            lblDiagnostico.AutoSize = true;
            lblDiagnostico.Location = new Point(12, 118);
            lblDiagnostico.Name = "lblDiagnostico";
            lblDiagnostico.Size = new Size(92, 20);
            lblDiagnostico.TabIndex = 7;
            lblDiagnostico.Text = "Diagnostico:";
            // 
            // txtTratamiento
            // 
            txtTratamiento.Location = new Point(126, 201);
            txtTratamiento.Multiline = true;
            txtTratamiento.Name = "txtTratamiento";
            txtTratamiento.Size = new Size(344, 80);
            txtTratamiento.TabIndex = 8;
            // 
            // lblTratamiento
            // 
            lblTratamiento.AutoSize = true;
            lblTratamiento.Location = new Point(12, 204);
            lblTratamiento.Name = "lblTratamiento";
            lblTratamiento.Size = new Size(92, 20);
            lblTratamiento.TabIndex = 9;
            lblTratamiento.Text = "Tratamiento:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(126, 287);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(344, 60);
            txtObservaciones.TabIndex = 10;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(12, 290);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(108, 20);
            lblObservaciones.TabIndex = 11;
            lblObservaciones.Text = "Observaciones:";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(12, 365);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(114, 47);
            btnAceptar.TabIndex = 12;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(356, 365);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(114, 47);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FormAgregarConsulta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 424);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(lblObservaciones);
            Controls.Add(txtObservaciones);
            Controls.Add(lblTratamiento);
            Controls.Add(txtTratamiento);
            Controls.Add(lblDiagnostico);
            Controls.Add(txtDiagnostico);
            Controls.Add(txtMotivo);
            Controls.Add(lblMotivo);
            Controls.Add(lblMedico);
            Controls.Add(cboMedico);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAgregarConsulta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agregar Consulta";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private ComboBox cboMedico;
        private Label lblMedico;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private TextBox txtDiagnostico;
        private Label lblDiagnostico;
        private TextBox txtTratamiento;
        private Label lblTratamiento;
        private TextBox txtObservaciones;
        private Label lblObservaciones;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}