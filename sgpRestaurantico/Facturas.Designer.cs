namespace sgpRestaurantico
{
    partial class Facturas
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Facturas));
            this.lbl_nombre = new System.Windows.Forms.Label();
            this.btn_pagar = new System.Windows.Forms.Button();
            this.btn_regresar = new System.Windows.Forms.Button();
            this.panel_Crear = new System.Windows.Forms.Panel();
            this.lbl_Cliente = new System.Windows.Forms.Label();
            this.txt_cliente = new System.Windows.Forms.TextBox();
            this.dgv_Factura = new System.Windows.Forms.DataGridView();
            this.Producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_Pago = new System.Windows.Forms.TextBox();
            this.lbl_pago = new System.Windows.Forms.Label();
            this.lbl_dinero = new System.Windows.Forms.Label();
            this.lbl_total = new System.Windows.Forms.Label();
            this.combo_mesa = new System.Windows.Forms.ComboBox();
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
            this.panel_Crear.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Factura)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_nombre
            // 
            this.lbl_nombre.AutoSize = true;
            this.lbl_nombre.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nombre.ForeColor = System.Drawing.Color.White;
            this.lbl_nombre.Location = new System.Drawing.Point(38, 91);
            this.lbl_nombre.Name = "lbl_nombre";
            this.lbl_nombre.Size = new System.Drawing.Size(138, 18);
            this.lbl_nombre.TabIndex = 34;
            this.lbl_nombre.Text = "Número de Orden";
            // 
            // btn_pagar
            // 
            this.btn_pagar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(108)))), ((int)(((byte)(91)))));
            this.btn_pagar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_pagar.Font = new System.Drawing.Font("Linux Libertine G", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_pagar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.btn_pagar.Location = new System.Drawing.Point(536, 238);
            this.btn_pagar.Name = "btn_pagar";
            this.btn_pagar.Size = new System.Drawing.Size(114, 62);
            this.btn_pagar.TabIndex = 1;
            this.btn_pagar.Text = "Pagar";
            this.btn_pagar.UseVisualStyleBackColor = false;
            this.btn_pagar.Click += new System.EventHandler(this.btn_aceptarI_Click);
            // 
            // btn_regresar
            // 
            this.btn_regresar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(108)))), ((int)(((byte)(91)))));
            this.btn_regresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_regresar.Font = new System.Drawing.Font("Linux Libertine G", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_regresar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.btn_regresar.Location = new System.Drawing.Point(548, 79);
            this.btn_regresar.Name = "btn_regresar";
            this.btn_regresar.Size = new System.Drawing.Size(132, 42);
            this.btn_regresar.TabIndex = 59;
            this.btn_regresar.Text = "Regresar ";
            this.btn_regresar.UseVisualStyleBackColor = false;
            this.btn_regresar.Click += new System.EventHandler(this.btn_regresar_Click);
            // 
            // panel_Crear
            // 
            this.panel_Crear.Controls.Add(this.lbl_Cliente);
            this.panel_Crear.Controls.Add(this.txt_cliente);
            this.panel_Crear.Controls.Add(this.dgv_Factura);
            this.panel_Crear.Controls.Add(this.txt_Pago);
            this.panel_Crear.Controls.Add(this.lbl_pago);
            this.panel_Crear.Controls.Add(this.lbl_dinero);
            this.panel_Crear.Controls.Add(this.lbl_total);
            this.panel_Crear.Controls.Add(this.btn_pagar);
            this.panel_Crear.Location = new System.Drawing.Point(12, 146);
            this.panel_Crear.Name = "panel_Crear";
            this.panel_Crear.Size = new System.Drawing.Size(668, 315);
            this.panel_Crear.TabIndex = 58;
            // 
            // lbl_Cliente
            // 
            this.lbl_Cliente.AutoSize = true;
            this.lbl_Cliente.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Cliente.ForeColor = System.Drawing.Color.White;
            this.lbl_Cliente.Location = new System.Drawing.Point(425, 118);
            this.lbl_Cliente.Name = "lbl_Cliente";
            this.lbl_Cliente.Size = new System.Drawing.Size(70, 18);
            this.lbl_Cliente.TabIndex = 41;
            this.lbl_Cliente.Text = "Cliente :";
            // 
            // txt_cliente
            // 
            this.txt_cliente.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold);
            this.txt_cliente.Location = new System.Drawing.Point(501, 115);
            this.txt_cliente.Name = "txt_cliente";
            this.txt_cliente.Size = new System.Drawing.Size(164, 26);
            this.txt_cliente.TabIndex = 40;
            this.txt_cliente.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // dgv_Factura
            // 
            this.dgv_Factura.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Factura.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Producto,
            this.Cantidad,
            this.Precio,
            this.Total});
            this.dgv_Factura.Location = new System.Drawing.Point(14, 13);
            this.dgv_Factura.Name = "dgv_Factura";
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_Factura.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Factura.Size = new System.Drawing.Size(405, 259);
            this.dgv_Factura.TabIndex = 39;
            // 
            // Producto
            // 
            this.Producto.DataPropertyName = "Producto";
            this.Producto.HeaderText = "Producto";
            this.Producto.Name = "Producto";
            // 
            // Cantidad
            // 
            this.Cantidad.DataPropertyName = "Cantidad";
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.Name = "Cantidad";
            // 
            // Precio
            // 
            this.Precio.DataPropertyName = "Precio Unitario";
            this.Precio.HeaderText = "Precio";
            this.Precio.Name = "Precio";
            // 
            // Total
            // 
            this.Total.DataPropertyName = "Total";
            this.Total.HeaderText = "Total";
            this.Total.Name = "Total";
            // 
            // txt_Pago
            // 
            this.txt_Pago.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold);
            this.txt_Pago.Location = new System.Drawing.Point(501, 49);
            this.txt_Pago.Name = "txt_Pago";
            this.txt_Pago.Size = new System.Drawing.Size(164, 26);
            this.txt_Pago.TabIndex = 38;
            this.txt_Pago.Text = "0";
            this.txt_Pago.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbl_pago
            // 
            this.lbl_pago.AutoSize = true;
            this.lbl_pago.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pago.ForeColor = System.Drawing.Color.White;
            this.lbl_pago.Location = new System.Drawing.Point(425, 52);
            this.lbl_pago.Name = "lbl_pago";
            this.lbl_pago.Size = new System.Drawing.Size(53, 18);
            this.lbl_pago.TabIndex = 37;
            this.lbl_pago.Text = "Pago :";
            // 
            // lbl_dinero
            // 
            this.lbl_dinero.AutoSize = true;
            this.lbl_dinero.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dinero.ForeColor = System.Drawing.Color.White;
            this.lbl_dinero.Location = new System.Drawing.Point(490, 13);
            this.lbl_dinero.Name = "lbl_dinero";
            this.lbl_dinero.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lbl_dinero.Size = new System.Drawing.Size(16, 18);
            this.lbl_dinero.TabIndex = 36;
            this.lbl_dinero.Text = "0";
            // 
            // lbl_total
            // 
            this.lbl_total.AutoSize = true;
            this.lbl_total.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_total.ForeColor = System.Drawing.Color.White;
            this.lbl_total.Location = new System.Drawing.Point(425, 13);
            this.lbl_total.Name = "lbl_total";
            this.lbl_total.Size = new System.Drawing.Size(56, 18);
            this.lbl_total.TabIndex = 35;
            this.lbl_total.Text = "Total :";
            // 
            // combo_mesa
            // 
            this.combo_mesa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_mesa.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_mesa.FormattingEnabled = true;
            this.combo_mesa.Location = new System.Drawing.Point(209, 88);
            this.combo_mesa.Name = "combo_mesa";
            this.combo_mesa.Size = new System.Drawing.Size(265, 26);
            this.combo_mesa.TabIndex = 37;
            this.combo_mesa.SelectedIndexChanged += new System.EventHandler(this.combo_mesa_SelectedIndexChanged);
            // 
            // O
            // 
            this.O.AutoSize = true;
            this.O.BackColor = System.Drawing.Color.Transparent;
            this.O.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.O.ForeColor = System.Drawing.Color.Red;
            this.O.Location = new System.Drawing.Point(390, 47);
            this.O.Name = "O";
            this.O.Size = new System.Drawing.Size(41, 38);
            this.O.TabIndex = 57;
            this.O.Text = "O";
            // 
            // C
            // 
            this.C.AutoSize = true;
            this.C.BackColor = System.Drawing.Color.Transparent;
            this.C.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C.ForeColor = System.Drawing.Color.Blue;
            this.C.Location = new System.Drawing.Point(347, 47);
            this.C.Name = "C";
            this.C.Size = new System.Drawing.Size(39, 38);
            this.C.TabIndex = 56;
            this.C.Text = "C";
            // 
            // I
            // 
            this.I.AutoSize = true;
            this.I.BackColor = System.Drawing.Color.Transparent;
            this.I.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.I.ForeColor = System.Drawing.Color.White;
            this.I.Location = new System.Drawing.Point(304, 47);
            this.I.Name = "I";
            this.I.Size = new System.Drawing.Size(27, 38);
            this.I.TabIndex = 55;
            this.I.Text = "I";
            // 
            // T2
            // 
            this.T2.AutoSize = true;
            this.T2.BackColor = System.Drawing.Color.Transparent;
            this.T2.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.T2.ForeColor = System.Drawing.Color.Red;
            this.T2.Location = new System.Drawing.Point(261, 47);
            this.T2.Name = "T2";
            this.T2.Size = new System.Drawing.Size(37, 38);
            this.T2.TabIndex = 54;
            this.T2.Text = "T";
            // 
            // Q2
            // 
            this.Q2.AutoSize = true;
            this.Q2.BackColor = System.Drawing.Color.Transparent;
            this.Q2.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Q2.ForeColor = System.Drawing.Color.Blue;
            this.Q2.Location = new System.Drawing.Point(304, 9);
            this.Q2.Name = "Q2";
            this.Q2.Size = new System.Drawing.Size(41, 38);
            this.Q2.TabIndex = 53;
            this.Q2.Text = "A";
            // 
            // R2
            // 
            this.R2.AutoSize = true;
            this.R2.BackColor = System.Drawing.Color.Transparent;
            this.R2.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.R2.ForeColor = System.Drawing.Color.White;
            this.R2.Location = new System.Drawing.Point(261, 9);
            this.R2.Name = "R2";
            this.R2.Size = new System.Drawing.Size(37, 38);
            this.R2.TabIndex = 52;
            this.R2.Text = "R";
            // 
            // U
            // 
            this.U.AutoSize = true;
            this.U.BackColor = System.Drawing.Color.Transparent;
            this.U.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.U.ForeColor = System.Drawing.Color.Red;
            this.U.Location = new System.Drawing.Point(227, 9);
            this.U.Name = "U";
            this.U.Size = new System.Drawing.Size(39, 38);
            this.U.TabIndex = 51;
            this.U.Text = "U";
            // 
            // A
            // 
            this.A.AutoSize = true;
            this.A.BackColor = System.Drawing.Color.Transparent;
            this.A.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.A.ForeColor = System.Drawing.Color.Blue;
            this.A.Location = new System.Drawing.Point(184, 9);
            this.A.Name = "A";
            this.A.Size = new System.Drawing.Size(41, 38);
            this.A.TabIndex = 50;
            this.A.Text = "A";
            // 
            // T
            // 
            this.T.AutoSize = true;
            this.T.BackColor = System.Drawing.Color.Transparent;
            this.T.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.T.ForeColor = System.Drawing.Color.White;
            this.T.Location = new System.Drawing.Point(141, 9);
            this.T.Name = "T";
            this.T.Size = new System.Drawing.Size(37, 38);
            this.T.TabIndex = 49;
            this.T.Text = "T";
            // 
            // S
            // 
            this.S.AutoSize = true;
            this.S.BackColor = System.Drawing.Color.Transparent;
            this.S.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.S.ForeColor = System.Drawing.Color.Red;
            this.S.Location = new System.Drawing.Point(98, 9);
            this.S.Name = "S";
            this.S.Size = new System.Drawing.Size(33, 38);
            this.S.TabIndex = 48;
            this.S.Text = "S";
            // 
            // E
            // 
            this.E.AutoSize = true;
            this.E.BackColor = System.Drawing.Color.Transparent;
            this.E.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.E.ForeColor = System.Drawing.Color.Blue;
            this.E.Location = new System.Drawing.Point(55, 9);
            this.E.Name = "E";
            this.E.Size = new System.Drawing.Size(36, 38);
            this.E.TabIndex = 47;
            this.E.Text = "E";
            // 
            // R
            // 
            this.R.AutoSize = true;
            this.R.BackColor = System.Drawing.Color.Transparent;
            this.R.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.R.ForeColor = System.Drawing.Color.White;
            this.R.Location = new System.Drawing.Point(12, 9);
            this.R.Name = "R";
            this.R.Size = new System.Drawing.Size(37, 38);
            this.R.TabIndex = 46;
            this.R.Text = "R";
            // 
            // N
            // 
            this.N.AutoSize = true;
            this.N.BackColor = System.Drawing.Color.Transparent;
            this.N.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.N.ForeColor = System.Drawing.Color.White;
            this.N.Location = new System.Drawing.Point(347, 9);
            this.N.Name = "N";
            this.N.Size = new System.Drawing.Size(41, 38);
            this.N.TabIndex = 60;
            this.N.Text = "N";
            // 
            // Facturas
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.ClientSize = new System.Drawing.Size(692, 473);
            this.ControlBox = false;
            this.Controls.Add(this.combo_mesa);
            this.Controls.Add(this.lbl_nombre);
            this.Controls.Add(this.N);
            this.Controls.Add(this.btn_regresar);
            this.Controls.Add(this.panel_Crear);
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
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("OCR A Extended", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Facturas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Facturas";
            this.Load += new System.EventHandler(this.Facturas_Load);
            this.panel_Crear.ResumeLayout(false);
            this.panel_Crear.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Factura)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbl_nombre;
        private System.Windows.Forms.Button btn_pagar;
        private System.Windows.Forms.Button btn_regresar;
        private System.Windows.Forms.Panel panel_Crear;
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
        private System.Windows.Forms.ComboBox combo_mesa;
        private System.Windows.Forms.Label lbl_dinero;
        private System.Windows.Forms.Label lbl_total;
        private System.Windows.Forms.Label lbl_pago;
        private System.Windows.Forms.TextBox txt_Pago;
        private System.Windows.Forms.DataGridView dgv_Factura;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.Label lbl_Cliente;
        private System.Windows.Forms.TextBox txt_cliente;
    }
}