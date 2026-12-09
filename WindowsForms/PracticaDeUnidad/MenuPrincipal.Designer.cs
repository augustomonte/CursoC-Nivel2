namespace PracticaDeUnidad
{
    partial class frmMenu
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.perfilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cargarNuevoPerfilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarPerfilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.empleadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cargarNuevoEmpleadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cargarNuevoVendedorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cargarNuevoClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.proveedoresToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cargarNuevoProveedorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarProveedorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.perfilToolStripMenuItem,
            this.empleadosToolStripMenuItem,
            this.clientesToolStripMenuItem,
            this.proveedoresToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1478, 33);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // perfilToolStripMenuItem
            // 
            this.perfilToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cargarNuevoPerfilToolStripMenuItem,
            this.buscarPerfilToolStripMenuItem});
            this.perfilToolStripMenuItem.Name = "perfilToolStripMenuItem";
            this.perfilToolStripMenuItem.Size = new System.Drawing.Size(66, 29);
            this.perfilToolStripMenuItem.Text = "Perfil";
            // 
            // cargarNuevoPerfilToolStripMenuItem
            // 
            this.cargarNuevoPerfilToolStripMenuItem.Name = "cargarNuevoPerfilToolStripMenuItem";
            this.cargarNuevoPerfilToolStripMenuItem.Size = new System.Drawing.Size(266, 34);
            this.cargarNuevoPerfilToolStripMenuItem.Text = "Cargar Nuevo Perfil";
            // 
            // buscarPerfilToolStripMenuItem
            // 
            this.buscarPerfilToolStripMenuItem.Name = "buscarPerfilToolStripMenuItem";
            this.buscarPerfilToolStripMenuItem.Size = new System.Drawing.Size(266, 34);
            this.buscarPerfilToolStripMenuItem.Text = "Buscar Perfil";
            // 
            // empleadosToolStripMenuItem
            // 
            this.empleadosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cargarNuevoEmpleadoToolStripMenuItem,
            this.cargarNuevoVendedorToolStripMenuItem});
            this.empleadosToolStripMenuItem.Name = "empleadosToolStripMenuItem";
            this.empleadosToolStripMenuItem.Size = new System.Drawing.Size(116, 29);
            this.empleadosToolStripMenuItem.Text = "Empleados";
            // 
            // cargarNuevoEmpleadoToolStripMenuItem
            // 
            this.cargarNuevoEmpleadoToolStripMenuItem.Name = "cargarNuevoEmpleadoToolStripMenuItem";
            this.cargarNuevoEmpleadoToolStripMenuItem.Size = new System.Drawing.Size(308, 34);
            this.cargarNuevoEmpleadoToolStripMenuItem.Text = "Cargar Nuevo Empleado";
            this.cargarNuevoEmpleadoToolStripMenuItem.Click += new System.EventHandler(this.cargarNuevoEmpleadoToolStripMenuItem_Click);
            // 
            // cargarNuevoVendedorToolStripMenuItem
            // 
            this.cargarNuevoVendedorToolStripMenuItem.Name = "cargarNuevoVendedorToolStripMenuItem";
            this.cargarNuevoVendedorToolStripMenuItem.Size = new System.Drawing.Size(308, 34);
            this.cargarNuevoVendedorToolStripMenuItem.Text = "Cargar Nuevo Vendedor";
            // 
            // clientesToolStripMenuItem
            // 
            this.clientesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cargarNuevoClienteToolStripMenuItem,
            this.buscarClienteToolStripMenuItem});
            this.clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            this.clientesToolStripMenuItem.Size = new System.Drawing.Size(89, 29);
            this.clientesToolStripMenuItem.Text = "Clientes";
            // 
            // cargarNuevoClienteToolStripMenuItem
            // 
            this.cargarNuevoClienteToolStripMenuItem.Name = "cargarNuevoClienteToolStripMenuItem";
            this.cargarNuevoClienteToolStripMenuItem.Size = new System.Drawing.Size(281, 34);
            this.cargarNuevoClienteToolStripMenuItem.Text = "Cargar Nuevo Cliente";
            // 
            // buscarClienteToolStripMenuItem
            // 
            this.buscarClienteToolStripMenuItem.Name = "buscarClienteToolStripMenuItem";
            this.buscarClienteToolStripMenuItem.Size = new System.Drawing.Size(281, 34);
            this.buscarClienteToolStripMenuItem.Text = "Buscar Cliente";
            // 
            // proveedoresToolStripMenuItem
            // 
            this.proveedoresToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cargarNuevoProveedorToolStripMenuItem,
            this.buscarProveedorToolStripMenuItem});
            this.proveedoresToolStripMenuItem.Name = "proveedoresToolStripMenuItem";
            this.proveedoresToolStripMenuItem.Size = new System.Drawing.Size(127, 29);
            this.proveedoresToolStripMenuItem.Text = "Proveedores";
            // 
            // cargarNuevoProveedorToolStripMenuItem
            // 
            this.cargarNuevoProveedorToolStripMenuItem.Name = "cargarNuevoProveedorToolStripMenuItem";
            this.cargarNuevoProveedorToolStripMenuItem.Size = new System.Drawing.Size(310, 34);
            this.cargarNuevoProveedorToolStripMenuItem.Text = "Cargar Nuevo Proveedor";
            // 
            // buscarProveedorToolStripMenuItem
            // 
            this.buscarProveedorToolStripMenuItem.Name = "buscarProveedorToolStripMenuItem";
            this.buscarProveedorToolStripMenuItem.Size = new System.Drawing.Size(310, 34);
            this.buscarProveedorToolStripMenuItem.Text = "Buscar Proveedor";
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1478, 844);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1500, 950);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1097, 686);
            this.Name = "frmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AM Sistemas |  Menu Principal";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMenu_FormClosed);
            this.Load += new System.EventHandler(this.frmMenu_Load);
            this.Click += new System.EventHandler(this.frmMenu_Click);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem perfilToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cargarNuevoPerfilToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarPerfilToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem empleadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cargarNuevoEmpleadoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cargarNuevoVendedorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cargarNuevoClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarClienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem proveedoresToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cargarNuevoProveedorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarProveedorToolStripMenuItem;
    }
}

