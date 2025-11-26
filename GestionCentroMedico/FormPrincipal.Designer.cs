namespace GestionCentroMedico
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnPacientes = new Button();
            btnSalir = new Button();
            btnMedicos = new Button();
            btnUsuarios = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(42, 25);
            label1.Name = "label1";
            label1.Size = new Size(700, 40);
            label1.TabIndex = 0;
            label1.Text = "Sistema de Gestión - Centro Médico";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPacientes
            // 
            btnPacientes.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPacientes.Location = new Point(174, 238);
            btnPacientes.Name = "btnPacientes";
            btnPacientes.Size = new Size(200, 50);
            btnPacientes.TabIndex = 1;
            btnPacientes.Text = "Gestión de Pacientes";
            btnPacientes.UseVisualStyleBackColor = true;
            btnPacientes.Click += btnPacientes_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(559, 476);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(200, 50);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnMedicos
            // 
            btnMedicos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMedicos.Location = new Point(403, 238);
            btnMedicos.Name = "btnMedicos";
            btnMedicos.Size = new Size(200, 50);
            btnMedicos.TabIndex = 3;
            btnMedicos.Text = "Gestión de Médicos";
            btnMedicos.UseVisualStyleBackColor = true;
            btnMedicos.Click += btnMedicos_Click;
            // 
            // btnUsuarios
            // 
            btnUsuarios.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUsuarios.Location = new Point(286, 317);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(200, 50);
            btnUsuarios.TabIndex = 4;
            btnUsuarios.Text = " Gestión de Usuarios";
            btnUsuarios.UseVisualStyleBackColor = true;
            btnUsuarios.Visible = false;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 553);
            Controls.Add(btnUsuarios);
            Controls.Add(btnMedicos);
            Controls.Add(btnSalir);
            Controls.Add(btnPacientes);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión Centro Médico";
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnPacientes;
        private Button btnSalir;
        private Button btnMedicos;
        private Button btnUsuarios;
    }
}
