namespace GestionCentroMedico.Formularios
{
    partial class FormGestionUsuarios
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
            groupBoxDatos = new GroupBox();
            chkActivo = new CheckBox();
            cboRol = new ComboBox();
            txtNombreCompleto = new TextBox();
            txtContrasena = new TextBox();
            txtNombreUsuario = new TextBox();
            lblRol = new Label();
            lblNombreCompleto = new Label();
            lblContrasena = new Label();
            lblNombreUsuario = new Label();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            btnCerrar = new Button();
            dgvUsuarios = new DataGridView();
            groupBoxDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // groupBoxDatos
            // 
            groupBoxDatos.Controls.Add(chkActivo);
            groupBoxDatos.Controls.Add(cboRol);
            groupBoxDatos.Controls.Add(txtNombreCompleto);
            groupBoxDatos.Controls.Add(txtContrasena);
            groupBoxDatos.Controls.Add(txtNombreUsuario);
            groupBoxDatos.Controls.Add(lblRol);
            groupBoxDatos.Controls.Add(lblNombreCompleto);
            groupBoxDatos.Controls.Add(lblContrasena);
            groupBoxDatos.Controls.Add(lblNombreUsuario);
            groupBoxDatos.Location = new Point(12, 12);
            groupBoxDatos.Name = "groupBoxDatos";
            groupBoxDatos.Size = new Size(400, 220);
            groupBoxDatos.TabIndex = 0;
            groupBoxDatos.TabStop = false;
            groupBoxDatos.Text = "Datos del Usuario";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(321, 178);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(73, 24);
            chkActivo.TabIndex = 8;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // cboRol
            // 
            cboRol.FormattingEnabled = true;
            cboRol.Location = new Point(171, 130);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(223, 28);
            cboRol.TabIndex = 7;
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(171, 97);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(223, 27);
            txtNombreCompleto.TabIndex = 6;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(171, 64);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '*';
            txtContrasena.Size = new Size(223, 27);
            txtContrasena.TabIndex = 5;
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(171, 31);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(223, 27);
            txtNombreUsuario.TabIndex = 4;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(6, 133);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(34, 20);
            lblRol.TabIndex = 3;
            lblRol.Text = "Rol:";
            // 
            // lblNombreCompleto
            // 
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Location = new Point(6, 100);
            lblNombreCompleto.Name = "lblNombreCompleto";
            lblNombreCompleto.Size = new Size(137, 20);
            lblNombreCompleto.TabIndex = 2;
            lblNombreCompleto.Text = "Nombre Completo:";
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(6, 67);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(86, 20);
            lblContrasena.TabIndex = 1;
            lblContrasena.Text = "Contraseña:";
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Location = new Point(6, 34);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(142, 20);
            lblNombreUsuario.TabIndex = 0;
            lblNombreUsuario.Text = "Nombre de Usuario:";
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(12, 250);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(114, 47);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(154, 250);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(114, 47);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(298, 250);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(114, 47);
            btnModificar.TabIndex = 3;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(12, 303);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(114, 47);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(154, 303);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(114, 47);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(298, 303);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(114, 47);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(418, 23);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(452, 518);
            dgvUsuarios.TabIndex = 7;
            // 
            // FormGestionUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 553);
            Controls.Add(dgvUsuarios);
            Controls.Add(btnCerrar);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(groupBoxDatos);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormGestionUsuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Usuarios";
            Load += FormGestionUsuarios_Load;
            groupBoxDatos.ResumeLayout(false);
            groupBoxDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxDatos;
        private TextBox txtNombreCompleto;
        private TextBox txtContrasena;
        private TextBox txtNombreUsuario;
        private Label lblRol;
        private Label lblNombreCompleto;
        private Label lblContrasena;
        private Label lblNombreUsuario;
        private ComboBox cboRol;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnCerrar;
        private DataGridView dgvUsuarios;
        private CheckBox chkActivo;
    }
}