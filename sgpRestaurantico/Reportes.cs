using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sgpRestaurantico
{
    public partial class Reportes : Form
    {
        public Reportes()
        {
            InitializeComponent();
        }

        private void btn_regresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_pedidos_Click(object sender, EventArgs e)
        {
            RPPedidos nuevopedido = new RPPedidos(); 
            reporteI.ReportSource = nuevopedido; 
        }

        private void btn_facturas_Click(object sender, EventArgs e)
        {
            RPFacturas nuevopedido = new RPFacturas();
            reporteI.ReportSource = nuevopedido;
        }

        private void btn_productos_Click(object sender, EventArgs e)
        {
            RPProduto nuevopedido = new RPProduto();
            reporteI.ReportSource = nuevopedido;
        }
    }
}
