namespace WindowsForms
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnIngreso = new System.Windows.Forms.Button();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lvElementos = new System.Windows.Forms.ListView();
            this.ckbDiscapacidad = new System.Windows.Forms.CheckBox();
            this.dtpFechaNacimiento = new System.Windows.Forms.DateTimePicker();
            this.lblNacimiento = new System.Windows.Forms.Label();
            this.rbCasado = new System.Windows.Forms.RadioButton();
            this.rbSoltero = new System.Windows.Forms.RadioButton();
            this.gbEstadoCivil = new System.Windows.Forms.GroupBox();
            this.cboHincha = new System.Windows.Forms.ComboBox();
            this.lblClub = new System.Windows.Forms.Label();
            this.btnVerPerfil = new System.Windows.Forms.Button();
            this.gbEstadoCivil.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnIngreso
            // 
            this.btnIngreso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIngreso.Location = new System.Drawing.Point(336, 634);
            this.btnIngreso.Name = "btnIngreso";
            this.btnIngreso.Size = new System.Drawing.Size(94, 35);
            this.btnIngreso.TabIndex = 0;
            this.btnIngreso.Text = "Agregar";
            this.btnIngreso.UseVisualStyleBackColor = true;
            this.btnIngreso.Click += new System.EventHandler(this.btnIngreso_Click);
            this.btnIngreso.MouseMove += new System.Windows.Forms.MouseEventHandler(this.btnSaludar_MouseMove);
            this.btnIngreso.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnSaludar_MouseUp);
            // 
            // lblNombre
            // 
            this.lblNombre.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblNombre.Location = new System.Drawing.Point(95, 62);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(82, 26);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblNombre.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtNombre
            // 
            this.txtNombre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombre.Location = new System.Drawing.Point(183, 62);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(165, 26);
            this.txtNombre.TabIndex = 2;
            // 
            // lblApellido
            // 
            this.lblApellido.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblApellido.Location = new System.Drawing.Point(95, 98);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(82, 23);
            this.lblApellido.TabIndex = 3;
            this.lblApellido.Text = "Apellido:";
            this.lblApellido.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtApellido
            // 
            this.txtApellido.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtApellido.Location = new System.Drawing.Point(183, 98);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(165, 26);
            this.txtApellido.TabIndex = 4;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblTitulo.Location = new System.Drawing.Point(91, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(143, 47);
            this.lblTitulo.TabIndex = 5;
            this.lblTitulo.Text = "Perfil";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lvElementos
            // 
            this.lvElementos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lvElementos.HideSelection = false;
            this.lvElementos.Location = new System.Drawing.Point(129, 334);
            this.lvElementos.Name = "lvElementos";
            this.lvElementos.Size = new System.Drawing.Size(301, 294);
            this.lvElementos.TabIndex = 6;
            this.lvElementos.UseCompatibleStateImageBehavior = false;
            // 
            // ckbDiscapacidad
            // 
            this.ckbDiscapacidad.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.ckbDiscapacidad.AutoSize = true;
            this.ckbDiscapacidad.Location = new System.Drawing.Point(336, 274);
            this.ckbDiscapacidad.Name = "ckbDiscapacidad";
            this.ckbDiscapacidad.Size = new System.Drawing.Size(145, 24);
            this.ckbDiscapacidad.TabIndex = 7;
            this.ckbDiscapacidad.Text = "Discapacitado?";
            this.ckbDiscapacidad.UseVisualStyleBackColor = true;
            // 
            // dtpFechaNacimiento
            // 
            this.dtpFechaNacimiento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFechaNacimiento.Location = new System.Drawing.Point(183, 144);
            this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            this.dtpFechaNacimiento.Size = new System.Drawing.Size(298, 26);
            this.dtpFechaNacimiento.TabIndex = 8;
            // 
            // lblNacimiento
            // 
            this.lblNacimiento.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblNacimiento.Location = new System.Drawing.Point(36, 144);
            this.lblNacimiento.Name = "lblNacimiento";
            this.lblNacimiento.Size = new System.Drawing.Size(141, 23);
            this.lblNacimiento.TabIndex = 9;
            this.lblNacimiento.Text = "Fecha Nacimiento:";
            this.lblNacimiento.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // rbCasado
            // 
            this.rbCasado.AutoSize = true;
            this.rbCasado.Location = new System.Drawing.Point(10, 43);
            this.rbCasado.Name = "rbCasado";
            this.rbCasado.Size = new System.Drawing.Size(89, 24);
            this.rbCasado.TabIndex = 10;
            this.rbCasado.TabStop = true;
            this.rbCasado.Text = "Casado";
            this.rbCasado.UseVisualStyleBackColor = true;
            // 
            // rbSoltero
            // 
            this.rbSoltero.AutoSize = true;
            this.rbSoltero.Location = new System.Drawing.Point(119, 43);
            this.rbSoltero.Name = "rbSoltero";
            this.rbSoltero.Size = new System.Drawing.Size(85, 24);
            this.rbSoltero.TabIndex = 11;
            this.rbSoltero.TabStop = true;
            this.rbSoltero.Text = "Soltero";
            this.rbSoltero.UseVisualStyleBackColor = true;
            // 
            // gbEstadoCivil
            // 
            this.gbEstadoCivil.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.gbEstadoCivil.Controls.Add(this.rbCasado);
            this.gbEstadoCivil.Controls.Add(this.rbSoltero);
            this.gbEstadoCivil.Location = new System.Drawing.Point(99, 230);
            this.gbEstadoCivil.Name = "gbEstadoCivil";
            this.gbEstadoCivil.Size = new System.Drawing.Size(231, 98);
            this.gbEstadoCivil.TabIndex = 13;
            this.gbEstadoCivil.TabStop = false;
            this.gbEstadoCivil.Text = "Estado Civil";
            // 
            // cboHincha
            // 
            this.cboHincha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboHincha.FormattingEnabled = true;
            this.cboHincha.Location = new System.Drawing.Point(183, 189);
            this.cboHincha.Name = "cboHincha";
            this.cboHincha.Size = new System.Drawing.Size(165, 28);
            this.cboHincha.TabIndex = 14;
            // 
            // lblClub
            // 
            this.lblClub.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblClub.Location = new System.Drawing.Point(94, 189);
            this.lblClub.Name = "lblClub";
            this.lblClub.Size = new System.Drawing.Size(83, 25);
            this.lblClub.TabIndex = 15;
            this.lblClub.Text = "Hicha de:";
            this.lblClub.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnVerPerfil
            // 
            this.btnVerPerfil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerPerfil.Location = new System.Drawing.Point(236, 634);
            this.btnVerPerfil.Name = "btnVerPerfil";
            this.btnVerPerfil.Size = new System.Drawing.Size(94, 35);
            this.btnVerPerfil.TabIndex = 16;
            this.btnVerPerfil.Text = "Ver Perfil";
            this.btnVerPerfil.UseVisualStyleBackColor = true;
            this.btnVerPerfil.Click += new System.EventHandler(this.btnVerPerfil_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(538, 678);
            this.Controls.Add(this.btnVerPerfil);
            this.Controls.Add(this.lblClub);
            this.Controls.Add(this.cboHincha);
            this.Controls.Add(this.gbEstadoCivil);
            this.Controls.Add(this.lblNacimiento);
            this.Controls.Add(this.dtpFechaNacimiento);
            this.Controls.Add(this.ckbDiscapacidad);
            this.Controls.Add(this.lvElementos);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.btnIngreso);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbEstadoCivil.ResumeLayout(false);
            this.gbEstadoCivil.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnIngreso;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.ListView lvElementos;
        private System.Windows.Forms.CheckBox ckbDiscapacidad;
        private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
        private System.Windows.Forms.Label lblNacimiento;
        private System.Windows.Forms.RadioButton rbCasado;
        private System.Windows.Forms.RadioButton rbSoltero;
        private System.Windows.Forms.GroupBox gbEstadoCivil;
        private System.Windows.Forms.ComboBox cboHincha;
        private System.Windows.Forms.Label lblClub;
        private System.Windows.Forms.Button btnVerPerfil;
    }
}

