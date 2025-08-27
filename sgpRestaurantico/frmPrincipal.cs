using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using baseDAO;

namespace sgpRestaurantico
{
    public partial class frmPrincipal : Form
    {
        String nombreFormulario = "Página Principal - " + Properties.Resources.Empresa;

        const String SERVER = @"E20-A08-Softwar\SQLEXPRESS";
        const String DATABASE = "GestionPedidosDB";
        const String USER = "sa";
        const String PASSWORD = "123456";
        

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            this.Text = nombreFormulario;

            SqlServerDAO.getInstance().ServidorBaseDatos = SERVER;
            SqlServerDAO.getInstance().BaseDatos = DATABASE;
            SqlServerDAO.getInstance().CodigoUsuario = USER;
            SqlServerDAO.getInstance().ClaveUsuario = PASSWORD;

            if (SqlServerDAO.getInstance().AbrirConexion())
            {
                MessageBox.Show(this,
                        "Bienvenid@",
                        "¡Ingreso al sistema exitoso! - " + Properties.Resources.Empresa,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this,
                        SqlServerDAO.getInstance().DescripcionErrorSQL,
                        "¡Error! - " + Properties.Resources.Empresa,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                Application.Exit();
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult resultado = new DialogResult();

            resultado = MessageBox.Show(this,
                "¿Está seguro que desea salir de la aplicación?"
                , "¡Aviso: Salida del programa! - " + Properties.Resources.Empresa
                , MessageBoxButtons.YesNo
                , MessageBoxIcon.Warning
                );

            if (resultado == DialogResult.Yes)
                Application.Exit();
        }

        private void agregarProductoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProducto formulario = new frmProducto();
            formulario.ShowDialog();
        }


		private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
		{

		}

        private void pedidosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Pedidos formulario = new Pedidos();
            formulario.ShowDialog();
        }

        private void modificarPedidosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditarPedido formulario = new EditarPedido();
            formulario.ShowDialog();
        }

        private void pedidosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void generarFacturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Facturas formulario = new Facturas();
            formulario.ShowDialog();
        }

        private void visualizarReportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reportes formulario = new Reportes();
            formulario.ShowDialog();
        }
    }
}
