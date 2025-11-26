namespace GestionCentroMedico.Formularios
{
    partial class FormMedicos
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
            txtEmail = new TextBox();
            txtTelefono = new TextBox();
            cboEspecialidad = new ComboBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            txtMatricula = new TextBox();
            lblEstado = new Label();
            lblEmail = new Label();
            lblTelefono = new Label();
            lblEspecialidad = new Label();
            lblApellido = new Label();
            lblNombre = new Label();
            lblMatricula = new Label();
            groupBoxBusqueda = new GroupBox();
            btnBuscar = new Button();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            dgvMedicos = new DataGridView();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            btnCerrar = new Button();
            groupBoxDatos.SuspendLayout();
            groupBoxBusqueda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).BeginInit();
            SuspendLayout();
            // 
            // groupBoxDatos
            // 
            groupBoxDatos.Controls.Add(chkActivo);
            groupBoxDatos.Controls.Add(txtEmail);
            groupBoxDatos.Controls.Add(txtTelefono);
            groupBoxDatos.Controls.Add(cboEspecialidad);
            groupBoxDatos.Controls.Add(txtApellido);
            groupBoxDatos.Controls.Add(txtNombre);
            groupBoxDatos.Controls.Add(txtMatricula);
            groupBoxDatos.Controls.Add(lblEstado);
            groupBoxDatos.Controls.Add(lblEmail);
            groupBoxDatos.Controls.Add(lblTelefono);
            groupBoxDatos.Controls.Add(lblEspecialidad);
            groupBoxDatos.Controls.Add(lblApellido);
            groupBoxDatos.Controls.Add(lblNombre);
            groupBoxDatos.Controls.Add(lblMatricula);
            groupBoxDatos.Location = new Point(12, 12);
            groupBoxDatos.Name = "groupBoxDatos";
            groupBoxDatos.Size = new Size(420, 250);
            groupBoxDatos.TabIndex = 0;
            groupBoxDatos.TabStop = false;
            groupBoxDatos.Text = "Datos del Médico";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(120, 207);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(73, 24);
            chkActivo.TabIndex = 13;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(120, 177);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(280, 27);
            txtEmail.TabIndex = 12;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(120, 147);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(280, 27);
            txtTelefono.TabIndex = 11;
            // 
            // cboEspecialidad
            // 
            cboEspecialidad.FormattingEnabled = true;
            cboEspecialidad.Location = new Point(120, 117);
            cboEspecialidad.Name = "cboEspecialidad";
            cboEspecialidad.Size = new Size(280, 28);
            cboEspecialidad.TabIndex = 10;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(120, 87);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(280, 27);
            txtApellido.TabIndex = 9;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(120, 57);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(280, 27);
            txtNombre.TabIndex = 8;
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(120, 27);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(280, 27);
            txtMatricula.TabIndex = 7;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(20, 210);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 6;
            lblEstado.Text = "Estado:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 180);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(20, 150);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(20, 120);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(96, 20);
            lblEspecialidad.TabIndex = 3;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(20, 90);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 2;
            lblApellido.Text = "Apellido:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 60);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(20, 30);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(74, 20);
            lblMatricula.TabIndex = 0;
            lblMatricula.Text = "Matrícula:";
            // 
            // groupBoxBusqueda
            // 
            groupBoxBusqueda.Controls.Add(btnBuscar);
            groupBoxBusqueda.Controls.Add(txtBuscar);
            groupBoxBusqueda.Controls.Add(lblBuscar);
            groupBoxBusqueda.Location = new Point(450, 12);
            groupBoxBusqueda.Name = "groupBoxBusqueda";
            groupBoxBusqueda.Size = new Size(520, 80);
            groupBoxBusqueda.TabIndex = 1;
            groupBoxBusqueda.TabStop = false;
            groupBoxBusqueda.Text = "Búsqueda";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(420, 27);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(80, 30);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(79, 28);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(334, 27);
            txtBuscar.TabIndex = 1;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(20, 33);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(55, 20);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // dgvMedicos
            // 
            dgvMedicos.AllowUserToAddRows = false;
            dgvMedicos.AllowUserToDeleteRows = false;
            dgvMedicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicos.Location = new Point(450, 98);
            dgvMedicos.MultiSelect = false;
            dgvMedicos.Name = "dgvMedicos";
            dgvMedicos.ReadOnly = true;
            dgvMedicos.RowHeadersWidth = 51;
            dgvMedicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicos.Size = new Size(520, 444);
            dgvMedicos.TabIndex = 2;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(12, 280);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(100, 47);
            btnNuevo.TabIndex = 3;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(118, 280);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 47);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(224, 280);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(100, 47);
            btnModificar.TabIndex = 5;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(330, 280);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 47);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(12, 333);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(206, 47);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(224, 333);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(206, 47);
            btnCerrar.TabIndex = 8;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // FormMedicos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 603);
            Controls.Add(btnCerrar);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvMedicos);
            Controls.Add(groupBoxBusqueda);
            Controls.Add(groupBoxDatos);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            Name = "FormMedicos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Médicos";
            groupBoxDatos.ResumeLayout(false);
            groupBoxDatos.PerformLayout();
            groupBoxBusqueda.ResumeLayout(false);
            groupBoxBusqueda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxDatos;
        private Label lblEstado;
        private Label lblEmail;
        private Label lblTelefono;
        private Label lblEspecialidad;
        private Label lblApellido;
        private Label lblNombre;
        private Label lblMatricula;
        private TextBox txtMatricula;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private CheckBox chkActivo;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private ComboBox cboEspecialidad;
        private GroupBox groupBoxBusqueda;
        private Button btnBuscar;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private DataGridView dgvMedicos;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnCerrar;
    }
}