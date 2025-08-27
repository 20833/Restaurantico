namespace sgpRestaurantico
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            this.menu = new System.Windows.Forms.MenuStrip();
            this.archivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarProductoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pedidosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pedidosToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.modificarPedidosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.facturasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generarFacturasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.visualizarReportesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.O = new System.Windows.Forms.Label();
            this.C = new System.Windows.Forms.Label();
            this.I = new System.Windows.Forms.Label();
            this.T2 = new System.Windows.Forms.Label();
            this.Q2 = new System.Windows.Forms.Label();
            this.R2 = new System.Windows.Forms.Label();
            this.U = new System.Windows.Forms.Label();
            this.A = new System.Windows.Forms.Label();
            this.T = new System.Windows.Forms.Label();
            this.S = new System.Windows.Forms.Label();
            this.E = new System.Windows.Forms.Label();
            this.R = new System.Windows.Forms.Label();
            this.N = new System.Windows.Forms.Label();
            this.menu.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(108)))), ((int)(((byte)(91)))));
            this.menu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.archivoToolStripMenuItem,
            this.productoToolStripMenuItem,
            this.pedidosToolStripMenuItem,
            this.facturasToolStripMenuItem,
            this.reportesToolStripMenuItem});
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(512, 26);
            this.menu.TabIndex = 0;
            this.menu.Text = "menuPrincipal";
            // 
            // archivoToolStripMenuItem
            // 
            this.archivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salirToolStripMenuItem});
            this.archivoToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            this.archivoToolStripMenuItem.Size = new System.Drawing.Size(69, 22);
            this.archivoToolStripMenuItem.Text = "&Archivo";
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(156)))), ((int)(((byte)(107)))));
            this.salirToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(105, 22);
            this.salirToolStripMenuItem.Text = "&Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // productoToolStripMenuItem
            // 
            this.productoToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(108)))), ((int)(((byte)(91)))));
            this.productoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarProductoToolStripMenuItem});
            this.productoToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.productoToolStripMenuItem.Name = "productoToolStripMenuItem";
            this.productoToolStripMenuItem.Size = new System.Drawing.Size(89, 22);
            this.productoToolStripMenuItem.Text = "&Productos";
            // 
            // agregarProductoToolStripMenuItem
            // 
            this.agregarProductoToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(156)))), ((int)(((byte)(107)))));
            this.agregarProductoToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.agregarProductoToolStripMenuItem.Name = "agregarProductoToolStripMenuItem";
            this.agregarProductoToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
            this.agregarProductoToolStripMenuItem.Text = "&Agregar Producto";
            this.agregarProductoToolStripMenuItem.Click += new System.EventHandler(this.agregarProductoToolStripMenuItem_Click);
            // 
            // pedidosToolStripMenuItem
            // 
            this.pedidosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pedidosToolStripMenuItem1,
            this.modificarPedidosToolStripMenuItem});
            this.pedidosToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.pedidosToolStripMenuItem.Name = "pedidosToolStripMenuItem";
            this.pedidosToolStripMenuItem.Size = new System.Drawing.Size(74, 22);
            this.pedidosToolStripMenuItem.Text = "P&edidos";
            this.pedidosToolStripMenuItem.Click += new System.EventHandler(this.pedidosToolStripMenuItem_Click);
            // 
            // pedidosToolStripMenuItem1
            // 
            this.pedidosToolStripMenuItem1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(156)))), ((int)(((byte)(107)))));
            this.pedidosToolStripMenuItem1.ForeColor = System.Drawing.Color.White;
            this.pedidosToolStripMenuItem1.Name = "pedidosToolStripMenuItem1";
            this.pedidosToolStripMenuItem1.Size = new System.Drawing.Size(195, 22);
            this.pedidosToolStripMenuItem1.Text = "Agregar Pedidos";
            this.pedidosToolStripMenuItem1.Click += new System.EventHandler(this.pedidosToolStripMenuItem1_Click);
            // 
            // modificarPedidosToolStripMenuItem
            // 
            this.modificarPedidosToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(156)))), ((int)(((byte)(107)))));
            this.modificarPedidosToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.modificarPedidosToolStripMenuItem.Name = "modificarPedidosToolStripMenuItem";
            this.modificarPedidosToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.modificarPedidosToolStripMenuItem.Text = "Modificar Pedidos";
            this.modificarPedidosToolStripMenuItem.Click += new System.EventHandler(this.modificarPedidosToolStripMenuItem_Click);
            // 
            // facturasToolStripMenuItem
            // 
            this.facturasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.generarFacturasToolStripMenuItem});
            this.facturasToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.facturasToolStripMenuItem.Name = "facturasToolStripMenuItem";
            this.facturasToolStripMenuItem.Size = new System.Drawing.Size(78, 22);
            this.facturasToolStripMenuItem.Text = "&Facturas";
            // 
            // generarFacturasToolStripMenuItem
            // 
            this.generarFacturasToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(156)))), ((int)(((byte)(107)))));
            this.generarFacturasToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.generarFacturasToolStripMenuItem.Name = "generarFacturasToolStripMenuItem";
            this.generarFacturasToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
            this.generarFacturasToolStripMenuItem.Text = "Generar Facturas";
            this.generarFacturasToolStripMenuItem.Click += new System.EventHandler(this.generarFacturasToolStripMenuItem_Click);
            // 
            // reportesToolStripMenuItem
            // 
            this.reportesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.visualizarReportesToolStripMenuItem});
            this.reportesToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            this.reportesToolStripMenuItem.Size = new System.Drawing.Size(81, 22);
            this.reportesToolStripMenuItem.Text = "&Reportes";
            this.reportesToolStripMenuItem.Click += new System.EventHandler(this.reportesToolStripMenuItem_Click);
            // 
            // visualizarReportesToolStripMenuItem
            // 
            this.visualizarReportesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(156)))), ((int)(((byte)(107)))));
            this.visualizarReportesToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.visualizarReportesToolStripMenuItem.Name = "visualizarReportesToolStripMenuItem";
            this.visualizarReportesToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.visualizarReportesToolStripMenuItem.Text = "Visualizar Reportes";
            this.visualizarReportesToolStripMenuItem.Click += new System.EventHandler(this.visualizarReportesToolStripMenuItem_Click);
            // 
            // O
            // 
            this.O.AutoSize = true;
            this.O.BackColor = System.Drawing.Color.Transparent;
            this.O.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.O.ForeColor = System.Drawing.Color.Red;
            this.O.Location = new System.Drawing.Point(390, 82);
            this.O.Name = "O";
            this.O.Size = new System.Drawing.Size(41, 38);
            this.O.TabIndex = 43;
            this.O.Text = "O";
            // 
            // C
            // 
            this.C.AutoSize = true;
            this.C.BackColor = System.Drawing.Color.Transparent;
            this.C.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C.ForeColor = System.Drawing.Color.Blue;
            this.C.Location = new System.Drawing.Point(347, 82);
            this.C.Name = "C";
            this.C.Size = new System.Drawing.Size(39, 38);
            this.C.TabIndex = 42;
            this.C.Text = "C";
            // 
            // I
            // 
            this.I.AutoSize = true;
            this.I.BackColor = System.Drawing.Color.Transparent;
            this.I.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.I.ForeColor = System.Drawing.Color.White;
            this.I.Location = new System.Drawing.Point(304, 82);
            this.I.Name = "I";
            this.I.Size = new System.Drawing.Size(27, 38);
            this.I.TabIndex = 41;
            this.I.Text = "I";
            // 
            // T2
            // 
            this.T2.AutoSize = true;
            this.T2.BackColor = System.Drawing.Color.Transparent;
            this.T2.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.T2.ForeColor = System.Drawing.Color.Red;
            this.T2.Location = new System.Drawing.Point(261, 82);
            this.T2.Name = "T2";
            this.T2.Size = new System.Drawing.Size(37, 38);
            this.T2.TabIndex = 40;
            this.T2.Text = "T";
            // 
            // Q2
            // 
            this.Q2.AutoSize = true;
            this.Q2.BackColor = System.Drawing.Color.Transparent;
            this.Q2.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Q2.ForeColor = System.Drawing.Color.Blue;
            this.Q2.Location = new System.Drawing.Point(304, 44);
            this.Q2.Name = "Q2";
            this.Q2.Size = new System.Drawing.Size(41, 38);
            this.Q2.TabIndex = 39;
            this.Q2.Text = "A";
            // 
            // R2
            // 
            this.R2.AutoSize = true;
            this.R2.BackColor = System.Drawing.Color.Transparent;
            this.R2.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.R2.ForeColor = System.Drawing.Color.White;
            this.R2.Location = new System.Drawing.Point(261, 44);
            this.R2.Name = "R2";
            this.R2.Size = new System.Drawing.Size(37, 38);
            this.R2.TabIndex = 38;
            this.R2.Text = "R";
            // 
            // U
            // 
            this.U.AutoSize = true;
            this.U.BackColor = System.Drawing.Color.Transparent;
            this.U.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.U.ForeColor = System.Drawing.Color.Red;
            this.U.Location = new System.Drawing.Point(227, 44);
            this.U.Name = "U";
            this.U.Size = new System.Drawing.Size(39, 38);
            this.U.TabIndex = 37;
            this.U.Text = "U";
            // 
            // A
            // 
            this.A.AutoSize = true;
            this.A.BackColor = System.Drawing.Color.Transparent;
            this.A.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.A.ForeColor = System.Drawing.Color.Blue;
            this.A.Location = new System.Drawing.Point(184, 44);
            this.A.Name = "A";
            this.A.Size = new System.Drawing.Size(41, 38);
            this.A.TabIndex = 36;
            this.A.Text = "A";
            // 
            // T
            // 
            this.T.AutoSize = true;
            this.T.BackColor = System.Drawing.Color.Transparent;
            this.T.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.T.ForeColor = System.Drawing.Color.White;
            this.T.Location = new System.Drawing.Point(141, 44);
            this.T.Name = "T";
            this.T.Size = new System.Drawing.Size(37, 38);
            this.T.TabIndex = 35;
            this.T.Text = "T";
            // 
            // S
            // 
            this.S.AutoSize = true;
            this.S.BackColor = System.Drawing.Color.Transparent;
            this.S.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.S.ForeColor = System.Drawing.Color.Red;
            this.S.Location = new System.Drawing.Point(98, 44);
            this.S.Name = "S";
            this.S.Size = new System.Drawing.Size(33, 38);
            this.S.TabIndex = 34;
            this.S.Text = "S";
            // 
            // E
            // 
            this.E.AutoSize = true;
            this.E.BackColor = System.Drawing.Color.Transparent;
            this.E.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.E.ForeColor = System.Drawing.Color.Blue;
            this.E.Location = new System.Drawing.Point(55, 44);
            this.E.Name = "E";
            this.E.Size = new System.Drawing.Size(36, 38);
            this.E.TabIndex = 33;
            this.E.Text = "E";
            // 
            // R
            // 
            this.R.AutoSize = true;
            this.R.BackColor = System.Drawing.Color.Transparent;
            this.R.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.R.ForeColor = System.Drawing.Color.White;
            this.R.Location = new System.Drawing.Point(12, 44);
            this.R.Name = "R";
            this.R.Size = new System.Drawing.Size(37, 38);
            this.R.TabIndex = 32;
            this.R.Text = "R";
            // 
            // N
            // 
            this.N.AutoSize = true;
            this.N.BackColor = System.Drawing.Color.Transparent;
            this.N.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.N.ForeColor = System.Drawing.Color.White;
            this.N.Location = new System.Drawing.Point(345, 44);
            this.N.Name = "N";
            this.N.Size = new System.Drawing.Size(41, 38);
            this.N.TabIndex = 44;
            this.N.Text = "N";
            // 
            // frmPrincipal
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.ClientSize = new System.Drawing.Size(512, 261);
            this.ControlBox = false;
            this.Controls.Add(this.N);
            this.Controls.Add(this.O);
            this.Controls.Add(this.C);
            this.Controls.Add(this.I);
            this.Controls.Add(this.T2);
            this.Controls.Add(this.Q2);
            this.Controls.Add(this.R2);
            this.Controls.Add(this.U);
            this.Controls.Add(this.A);
            this.Controls.Add(this.T);
            this.Controls.Add(this.S);
            this.Controls.Add(this.E);
            this.Controls.Add(this.R);
            this.Controls.Add(this.menu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menu;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPrincipal";
            this.Text = "RestauraTico";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem archivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarProductoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pedidosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem facturasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportesToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem pedidosToolStripMenuItem1;
		private System.Windows.Forms.ToolStripMenuItem modificarPedidosToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem generarFacturasToolStripMenuItem;
        private System.Windows.Forms.Label O;
        private System.Windows.Forms.Label C;
        private System.Windows.Forms.Label I;
        private System.Windows.Forms.Label T2;
        private System.Windows.Forms.Label Q2;
        private System.Windows.Forms.Label R2;
        private System.Windows.Forms.Label U;
        private System.Windows.Forms.Label A;
        private System.Windows.Forms.Label T;
        private System.Windows.Forms.Label S;
        private System.Windows.Forms.Label E;
        private System.Windows.Forms.Label R;
        private System.Windows.Forms.Label N;
        private System.Windows.Forms.ToolStripMenuItem visualizarReportesToolStripMenuItem;
    }
}

