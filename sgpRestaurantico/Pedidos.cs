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
using baseDAO;

namespace sgpRestaurantico
{
    public partial class Pedidos : Form
    {
        Pedido opedido;
        int dato = 0;
        bool peidocreado = false;
        public Pedidos()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_aceptarI_Click(object sender, EventArgs e)
        {

        }

        private void Pedidos_Load(object sender, EventArgs e)
        {
            cargaCombo();
            
        }
        private void cargaCombo()
        {
           
            string Sqline = "Select idProducto, nombre, precioUnidad from tProducto";
            DataTable datos = baseDAO.SqlServerDAO.getInstance().EjecutarSQLDataTable(Sqline);

            combo_productos.DisplayMember = "nombre";
            combo_productos.ValueMember = "idProducto";
            combo_productos.DataSource = datos;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (peidocreado)
            {
                try
                {
                    if (combo_productos.SelectedIndex >= 0)
                    {
                        int cantidad = int.Parse(txt_cantidad.Text);
                        dato = SqlServerDAO.getInstance().ObtenerUltimoIDAutogenerado();
                        opedido = new Pedido(0, DateTime.Now, 0, 0);
                        DataTable oDatatable = opedido.selectunPedido(dato);
                        Carrito oCarrito;
                        foreach (DataRow fila in oDatatable.Rows)
                        {
                            int idproducto = int.Parse(fila[0].ToString());
                            String nombre = fila[1].ToString();
                            int precioUnidad = int.Parse(fila[2].ToString());
                            Producto nuevoProducto = new Producto(nombre, precioUnidad);
                            nuevoProducto.IdProducto = int.Parse(combo_productos.SelectedValue.ToString());
                            oCarrito = new Carrito(dato, nuevoProducto.IdProducto, cantidad, precioUnidad);
                            oCarrito.agregarProductoAlPedido(oCarrito);
                        }


                        MessageBox.Show(this, "Productos Añadidos a la orden", "RestauranTico", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        combo_orden.Items.Add(combo_productos.Text + " x " + cantidad);
                        combo_orden.ValueMember = combo_productos.ValueMember;
                    }
                    else
                    {
                        MessageBox.Show(this, "No ha seleccionado productos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show(this, "Error de Formato, Olvido agregar algún dato?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            else
            {
                MessageBox.Show(this, "Error de Formato, Ya Creo el Pedido?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btn_regresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_leis_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                int Mesa = int.Parse(txt_numeroMesa.Text);
                if (Mesa <= 0)
                {
                    MessageBox.Show(this, "La mesa Parece inexistente, Reintente con otra Mesa","Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {

                    Pedido NuevoPedido = new Pedido(0, baseDAO.SqlServerDAO.getInstance().TraerFechaHoraBD(), Mesa, 0);
                    bool Insersion = NuevoPedido.crearPedido(NuevoPedido);
                    if (Insersion)
                    {
                        MessageBox.Show(this, "Pedido Creado con Exito", "Conexión SQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        peidocreado = true;
                        combo_orden.Items.Clear();
                        txt_cantidad.Text = "";
                    }
                    else
                    {
                        MessageBox.Show(this, "Pedido No creado " + baseDAO.SqlServerDAO.getInstance().DescripcionErrorSQL, "Conexión SQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception)
            {

                MessageBox.Show(this, "No existen Mesas con Letras","Error", MessageBoxButtons.OK, MessageBoxIcon.Error); ;
            }
           

        }
    }
}
