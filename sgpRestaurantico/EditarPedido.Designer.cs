namespace sgpRestaurantico
{
    partial class EditarPedido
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditarPedido));
            this.lbl_Pedido = new System.Windows.Forms.Label();
            this.Lbl_Titulo1 = new System.Windows.Forms.Label();
            this.btn_aceptarI = new System.Windows.Forms.Button();
            this.btn_regresar = new System.Windows.Forms.Button();
            this.panel_Crear = new System.Windows.Forms.Panel();
            this.btn_cargar = new System.Windows.Forms.Button();
            this.check_pedido = new System.Windows.Forms.CheckBox();
            this.combo_mesa = new System.Windows.Forms.ComboBox();
            this.lista_productos = new System.Windows.Forms.ListBox();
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
            this.SuspendLayout();
            // 
            // lbl_Pedido
            // 
            this.lbl_Pedido.AutoSize = true;
            this.lbl_Pedido.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Pedido.ForeColor = System.Drawing.Color.White;
            this.lbl_Pedido.Location = new System.Drawing.Point(4, 44);
            this.lbl_Pedido.Name = "lbl_Pedido";
            this.lbl_Pedido.Size = new System.Drawing.Size(142, 18);
            this.lbl_Pedido.TabIndex = 34;
            this.lbl_Pedido.Text = "Número de Pedido";
            // 
            // Lbl_Titulo1
            // 
            this.Lbl_Titulo1.AutoSize = true;
            this.Lbl_Titulo1.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Titulo1.ForeColor = System.Drawing.Color.White;
            this.Lbl_Titulo1.Location = new System.Drawing.Point(83, 10);
            this.Lbl_Titulo1.Name = "Lbl_Titulo1";
            this.Lbl_Titulo1.Size = new System.Drawing.Size(107, 18);
            this.Lbl_Titulo1.TabIndex = 32;
            this.Lbl_Titulo1.Text = "Editar Pedido";
            // 
            // btn_aceptarI
            // 
            this.btn_aceptarI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(108)))), ((int)(((byte)(91)))));
            this.btn_aceptarI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_aceptarI.Font = new System.Drawing.Font("Linux Libertine G", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_aceptarI.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.btn_aceptarI.Location = new System.Drawing.Point(326, 294);
            this.btn_aceptarI.Name = "btn_aceptarI";
            this.btn_aceptarI.Size = new System.Drawing.Size(83, 52);
            this.btn_aceptarI.TabIndex = 1;
            this.btn_aceptarI.Text = "Aceptar";
            this.btn_aceptarI.UseVisualStyleBackColor = false;
            this.btn_aceptarI.Click += new System.EventHandler(this.btn_aceptarI_Click);
            // 
            // btn_regresar
            // 
            this.btn_regresar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(108)))), ((int)(((byte)(91)))));
            this.btn_regresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_regresar.Font = new System.Drawing.Font("Linux Libertine G", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_regresar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.btn_regresar.Location = new System.Drawing.Point(19, 50);
            this.btn_regresar.Name = "btn_regresar";
            this.btn_regresar.Size = new System.Drawing.Size(87, 42);
            this.btn_regresar.TabIndex = 45;
            this.btn_regresar.Text = "Regresar ";
            this.btn_regresar.UseVisualStyleBackColor = false;
            this.btn_regresar.Click += new System.EventHandler(this.btn_regresar_Click);
            // 
            // panel_Crear
            // 
            this.panel_Crear.Controls.Add(this.btn_cargar);
            this.panel_Crear.Controls.Add(this.check_pedido);
            this.panel_Crear.Controls.Add(this.combo_mesa);
            this.panel_Crear.Controls.Add(this.lista_productos);
            this.panel_Crear.Controls.Add(this.lbl_Pedido);
            this.panel_Crear.Controls.Add(this.Lbl_Titulo1);
            this.panel_Crear.Controls.Add(this.btn_aceptarI);
            this.panel_Crear.Location = new System.Drawing.Point(19, 96);
            this.panel_Crear.Name = "panel_Crear";
            this.panel_Crear.Size = new System.Drawing.Size(420, 349);
            this.panel_Crear.TabIndex = 44;
            // 
            // btn_cargar
            // 
            this.btn_cargar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(108)))), ((int)(((byte)(91)))));
            this.btn_cargar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cargar.Font = new System.Drawing.Font("Linux Libertine G", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cargar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.btn_cargar.Location = new System.Drawing.Point(249, 88);
            this.btn_cargar.Name = "btn_cargar";
            this.btn_cargar.Size = new System.Drawing.Size(145, 52);
            this.btn_cargar.TabIndex = 40;
            this.btn_cargar.Text = "Cargar Pedido";
            this.btn_cargar.UseVisualStyleBackColor = false;
            this.btn_cargar.Click += new System.EventHandler(this.btn_cargar_Click);
            // 
            // check_pedido
            // 
            this.check_pedido.AutoSize = true;
            this.check_pedido.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold);
            this.check_pedido.ForeColor = System.Drawing.Color.White;
            this.check_pedido.Location = new System.Drawing.Point(249, 193);
            this.check_pedido.Name = "check_pedido";
            this.check_pedido.Size = new System.Drawing.Size(167, 22);
            this.check_pedido.TabIndex = 39;
            this.check_pedido.Text = "Desactivar Pedido?";
            this.check_pedido.UseVisualStyleBackColor = true;
            // 
            // combo_mesa
            // 
            this.combo_mesa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_mesa.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold);
            this.combo_mesa.FormattingEnabled = true;
            this.combo_mesa.Location = new System.Drawing.Point(160, 41);
            this.combo_mesa.Name = "combo_mesa";
            this.combo_mesa.Size = new System.Drawing.Size(234, 26);
            this.combo_mesa.TabIndex = 36;
            // 
            // lista_productos
            // 
            this.lista_productos.Font = new System.Drawing.Font("Linux Libertine Display G", 12F, System.Drawing.FontStyle.Bold);
            this.lista_productos.FormattingEnabled = true;
            this.lista_productos.ItemHeight = 18;
            this.lista_productos.Location = new System.Drawing.Point(7, 88);
            this.lista_productos.Name = "lista_productos";
            this.lista_productos.Size = new System.Drawing.Size(221, 202);
            this.lista_productos.TabIndex = 35;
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
            this.O.TabIndex = 43;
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
            this.C.TabIndex = 42;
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
            this.I.TabIndex = 41;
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
            this.T2.TabIndex = 40;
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
            this.Q2.TabIndex = 39;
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
            this.R2.TabIndex = 38;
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
            this.U.TabIndex = 37;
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
            this.A.TabIndex = 36;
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
            this.T.TabIndex = 35;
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
            this.S.TabIndex = 34;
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
            this.E.TabIndex = 33;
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
            this.R.TabIndex = 32;
            this.R.Text = "R";
            // 
            // N
            // 
            this.N.AutoSize = true;
            this.N.BackColor = System.Drawing.Color.Transparent;
            this.N.Font = new System.Drawing.Font("Linux Libertine G", 25.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.N.ForeColor = System.Drawing.Color.White;
            this.N.Location = new System.Drawing.Point(343, 9);
            this.N.Name = "N";
            this.N.Size = new System.Drawing.Size(41, 38);
            this.N.TabIndex = 46;
            this.N.Text = "N";
            // 
            // EditarPedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(161)))), ((int)(((byte)(140)))));
            this.ClientSize = new System.Drawing.Size(451, 464);
            this.ControlBox = false;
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
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "EditarPedido";
            this.Text = "EditarPedido";
            this.Load += new System.EventHandler(this.EditarPedido_Load);
            this.panel_Crear.ResumeLayout(false);
            this.panel_Crear.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbl_Pedido;
        private System.Windows.Forms.Label Lbl_Titulo1;
        private System.Windows.Forms.Button btn_aceptarI;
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
        private System.Windows.Forms.ComboBox combo_mesa;
        private System.Windows.Forms.ListBox lista_productos;
        private System.Windows.Forms.CheckBox check_pedido;
        private System.Windows.Forms.Label N;
        private System.Windows.Forms.Button btn_cargar;
    }
}