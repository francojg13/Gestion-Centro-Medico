namespace GestionCentroMedico.Formularios
{
    partial class FormFichaMedica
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
            groupBoxDatosPaciente = new GroupBox();
            txtEdad = new TextBox();
            label3 = new Label();
            txtDNIPaciente = new TextBox();
            label2 = new Label();
            txtNombrePaciente = new TextBox();
            label1 = new Label();
            groupBoxInformacion = new GroupBox();
            txtObservaciones = new TextBox();
            label7 = new Label();
            txtEnfermedadesCronicas = new TextBox();
            label6 = new Label();
            txtAlergias = new TextBox();
            label5 = new Label();
            txtGrupoSanguineo = new TextBox();
            label4 = new Label();
            groupBoxHistorial = new GroupBox();
            dgvConsultas = new DataGridView();
            btnGuardarInfo = new Button();
            btnAgregarConsulta = new Button();
            btnCerrar = new Button();
            groupBoxDatosPaciente.SuspendLayout();
            groupBoxInformacion.SuspendLayout();
            groupBoxHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).BeginInit();
            SuspendLayout();
            // 
            // groupBoxDatosPaciente
            // 
            groupBoxDatosPaciente.Controls.Add(txtEdad);
            groupBoxDatosPaciente.Controls.Add(label3);
            groupBoxDatosPaciente.Controls.Add(txtDNIPaciente);
            groupBoxDatosPaciente.Controls.Add(label2);
            groupBoxDatosPaciente.Controls.Add(txtNombrePaciente);
            groupBoxDatosPaciente.Controls.Add(label1);
            groupBoxDatosPaciente.Location = new Point(12, 12);
            groupBoxDatosPaciente.Name = "groupBoxDatosPaciente";
            groupBoxDatosPaciente.Size = new Size(860, 80);
            groupBoxDatosPaciente.TabIndex = 0;
            groupBoxDatosPaciente.TabStop = false;
            groupBoxDatosPaciente.Text = "Datos del Paciente";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(729, 34);
            txtEdad.Name = "txtEdad";
            txtEdad.ReadOnly = true;
            txtEdad.Size = new Size(125, 27);
            txtEdad.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(677, 37);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 4;
            label3.Text = "Edad:";
            // 
            // txtDNIPaciente
            // 
            txtDNIPaciente.Location = new Point(295, 34);
            txtDNIPaciente.Name = "txtDNIPaciente";
            txtDNIPaciente.ReadOnly = true;
            txtDNIPaciente.Size = new Size(125, 27);
            txtDNIPaciente.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(251, 37);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 2;
            label2.Text = "DNI:";
            // 
            // txtNombrePaciente
            // 
            txtNombrePaciente.Location = new Point(87, 34);
            txtNombrePaciente.Name = "txtNombrePaciente";
            txtNombrePaciente.ReadOnly = true;
            txtNombrePaciente.Size = new Size(125, 27);
            txtNombrePaciente.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 37);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // groupBoxInformacion
            // 
            groupBoxInformacion.Controls.Add(txtObservaciones);
            groupBoxInformacion.Controls.Add(label7);
            groupBoxInformacion.Controls.Add(txtEnfermedadesCronicas);
            groupBoxInformacion.Controls.Add(label6);
            groupBoxInformacion.Controls.Add(txtAlergias);
            groupBoxInformacion.Controls.Add(label5);
            groupBoxInformacion.Controls.Add(txtGrupoSanguineo);
            groupBoxInformacion.Controls.Add(label4);
            groupBoxInformacion.Location = new Point(12, 98);
            groupBoxInformacion.Name = "groupBoxInformacion";
            groupBoxInformacion.Size = new Size(420, 200);
            groupBoxInformacion.TabIndex = 1;
            groupBoxInformacion.TabStop = false;
            groupBoxInformacion.Text = "Información General";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(187, 133);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(227, 60);
            txtObservaciones.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 136);
            label7.Name = "label7";
            label7.Size = new Size(108, 20);
            label7.TabIndex = 6;
            label7.Text = "Observaciones:";
            // 
            // txtEnfermedadesCronicas
            // 
            txtEnfermedadesCronicas.Location = new Point(187, 98);
            txtEnfermedadesCronicas.Name = "txtEnfermedadesCronicas";
            txtEnfermedadesCronicas.Size = new Size(227, 27);
            txtEnfermedadesCronicas.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 101);
            label6.Name = "label6";
            label6.Size = new Size(167, 20);
            label6.TabIndex = 4;
            label6.Text = "Enfermedades Crónicas:";
            // 
            // txtAlergias
            // 
            txtAlergias.Location = new Point(187, 65);
            txtAlergias.Name = "txtAlergias";
            txtAlergias.Size = new Size(227, 27);
            txtAlergias.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 68);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 2;
            label5.Text = "Alergias:";
            // 
            // txtGrupoSanguineo
            // 
            txtGrupoSanguineo.Location = new Point(187, 32);
            txtGrupoSanguineo.Name = "txtGrupoSanguineo";
            txtGrupoSanguineo.Size = new Size(227, 27);
            txtGrupoSanguineo.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 35);
            label4.Name = "label4";
            label4.Size = new Size(127, 20);
            label4.TabIndex = 0;
            label4.Text = "Grupo Sanguíneo:";
            // 
            // groupBoxHistorial
            // 
            groupBoxHistorial.Controls.Add(dgvConsultas);
            groupBoxHistorial.Location = new Point(450, 98);
            groupBoxHistorial.Name = "groupBoxHistorial";
            groupBoxHistorial.Size = new Size(422, 490);
            groupBoxHistorial.TabIndex = 2;
            groupBoxHistorial.TabStop = false;
            groupBoxHistorial.Text = "Historial de Consultas";
            // 
            // dgvConsultas
            // 
            dgvConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsultas.Dock = DockStyle.Fill;
            dgvConsultas.Location = new Point(3, 23);
            dgvConsultas.Name = "dgvConsultas";
            dgvConsultas.RowHeadersWidth = 51;
            dgvConsultas.Size = new Size(416, 464);
            dgvConsultas.TabIndex = 0;
            // 
            // btnGuardarInfo
            // 
            btnGuardarInfo.Location = new Point(12, 310);
            btnGuardarInfo.Name = "btnGuardarInfo";
            btnGuardarInfo.Size = new Size(420, 47);
            btnGuardarInfo.TabIndex = 3;
            btnGuardarInfo.Text = "Guardar Información";
            btnGuardarInfo.UseVisualStyleBackColor = true;
            // 
            // btnAgregarConsulta
            // 
            btnAgregarConsulta.Location = new Point(12, 363);
            btnAgregarConsulta.Name = "btnAgregarConsulta";
            btnAgregarConsulta.Size = new Size(420, 47);
            btnAgregarConsulta.TabIndex = 4;
            btnAgregarConsulta.Text = "Agregar Consulta";
            btnAgregarConsulta.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(12, 594);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(114, 47);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // FormFichaMedica
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 653);
            Controls.Add(btnCerrar);
            Controls.Add(btnAgregarConsulta);
            Controls.Add(btnGuardarInfo);
            Controls.Add(groupBoxHistorial);
            Controls.Add(groupBoxInformacion);
            Controls.Add(groupBoxDatosPaciente);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormFichaMedica";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ficha Médica del Paciente";
            groupBoxDatosPaciente.ResumeLayout(false);
            groupBoxDatosPaciente.PerformLayout();
            groupBoxInformacion.ResumeLayout(false);
            groupBoxInformacion.PerformLayout();
            groupBoxHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxDatosPaciente;
        private TextBox txtEdad;
        private Label label3;
        private TextBox txtDNIPaciente;
        private Label label2;
        private TextBox txtNombrePaciente;
        private Label label1;
        private GroupBox groupBoxInformacion;
        private TextBox txtObservaciones;
        private Label label7;
        private TextBox txtEnfermedadesCronicas;
        private Label label6;
        private TextBox txtAlergias;
        private Label label5;
        private TextBox txtGrupoSanguineo;
        private Label label4;
        private GroupBox groupBoxHistorial;
        private DataGridView dgvConsultas;
        private Button btnGuardarInfo;
        private Button btnAgregarConsulta;
        private Button btnCerrar;
    }
}