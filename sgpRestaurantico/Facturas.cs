using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using logicaNegocio;

namespace sgpRestaurantico
{
    public partial class Facturas : Form
    {
        Pedido unPedido;
        Carrito unCarrito;
        Factura unFactura;
        static int dato;
        public Facturas()
        {
            InitializeComponent();
        }

        private void btn_regresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Facturas_Load(object sender, EventArgs e)
        {
            
            unPedido = new Pedido(1, DateTime.Now, 0, 0);
            DataTable datos = unPedido.selectPedidoConcatenado();

            combo_mesa.DisplayMember = "Mensaje";
            combo_mesa.ValueMember = "idPedido";
            combo_mesa.DataSource = datos;
            if (combo_mesa.SelectedValue == null)
            {
                MessageBox.Show("No existen Pedidos");
                this.Close();
            }
        }

        private void btn_aceptarI_Click(object sender, EventArgs e)
        {
            try
            {
                int valorA = int.Parse(txt_Pago.Text);
                int valorB = int.Parse(lbl_dinero.Text);
                int dato = (int)combo_mesa.SelectedValue;
                string cliente = txt_cliente.Text;
                
                unFactura = new Factura(int.Parse(combo_mesa.SelectedValue.ToString()), cliente);
                bool facturado = unFactura.crearFactura(unFactura, valorB);
                if (facturado)
                {
                    int total = unFactura.CalcularVuelto(valorB, valorA);

                    if (total < 0)
                    {
                        MessageBox.Show("No es Suficiente para pagar la cuenta", "RestauranTico quiere su dinero", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }

                    else
                    {
                        if (cliente == "")
                        {
                            MessageBox.Show("Su Factura Imprimira :  [NO NAME] \n En el campo del Cliente", "RestauranTico", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        MessageBox.Show("Gracias por su Compra, Su vuelto es : " + (total) + "\n" + " Su factura se imprimira", "RestauranTico Factura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        unFactura.ImprimirFactura(valorB, valorA, total);
                        MessageBox.Show("Factura Generada\n", "RestauranTico", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Factura mal Generada\n"+baseDAO.SqlServerDAO.getInstance().DescripcionErrorSQL, "RestauranTico", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                
            }
            catch (Exception ex)
            {

                MessageBox.Show("Cantidad no valida, Es demasiado o no es un digito valido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); ;
            }
            
        }

        private void combo_mesa_SelectedIndexChanged(object sender, EventArgs e)
        {
            int dato = (int)combo_mesa.SelectedValue;
            unCarrito = new Carrito(0, 0, 0, 0);
            unFactura = new Factura(0,"");
        
            DataTable datos = unCarrito.obtenerInformacionCarrito(dato);
            dgv_Factura.DataSource = datos;
           
            int total = unFactura.calcularTotalPagar(datos);
            if (total <= 0)
            {
                MessageBox.Show("El Pedido parece no poseer productos, Quería Desactivarlo?", "RestauranTico", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
            lbl_dinero.Text = "" + total;
            
        }
    }
}
