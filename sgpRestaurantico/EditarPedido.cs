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
    public partial class EditarPedido : Form
    {
        static int id;
        Pedido unPedido;
        public EditarPedido()
        {
            InitializeComponent();
        }

        private void EditarPedido_Load(object sender, EventArgs e)
        {
            unPedido = new Pedido(1, DateTime.Now, 0, 0);
            DataTable datos = unPedido.selectPedidoConcatenado();

            combo_mesa.DisplayMember = "Mensaje";
            combo_mesa.ValueMember = "idPedido";
            combo_mesa.DataSource = datos;
          
        }

        private void btn_cargar_Click(object sender, EventArgs e)
        {
            lista_productos.Items.Clear();
            Carrito carrito1 = new Carrito(0,0, 0, 0);
            DataTable datos = carrito1.obtenerInformacionCarrito(int.Parse(combo_mesa.SelectedValue.ToString())); ;
            
            foreach (DataRow fila in datos.Rows)
            {
                lista_productos.Items.Add(fila[0].ToString() + " x " + fila[2].ToString());
            }
            if (lista_productos.Items.Count <= 0)
            {
                MessageBox.Show(this, "Pedido sin Productos, Su intención era desactivarlo?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_regresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_aceptarI_Click(object sender, EventArgs e)
        {
            lista_productos.Items.Clear();
            int identificador = 0;
            try {
               identificador = (int)combo_mesa.SelectedValue;
            }
            catch(Exception)
            {
                MessageBox.Show(this, "Pedido mal Cargado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
          
            Boolean error = false;
            if (check_pedido.Checked)
            {
                unPedido = new Pedido(0,DateTime.Now, 0, 0);
                DataTable Hola = unPedido.selectunPedido((int)combo_mesa.SelectedValue);
                foreach (DataRow fila in Hola.Rows)
                {
                    unPedido = new Pedido(int.Parse(fila[0].ToString()), DateTime.Parse(fila[1].ToString()), int.Parse(fila[2].ToString()), 1);
                }

                bool registrosafectados = unPedido.actualizarPedido(unPedido);
                if (registrosafectados)
                {
                    MessageBox.Show(this, "El Pedido fue Cancelado con exito","", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    error = true;
                }
            }
            else
            {
                unPedido = new Pedido(0, DateTime.Now, 0, 0);
                DataTable Hola = unPedido.selectunPedido((int)combo_mesa.SelectedValue);
                foreach (DataRow fila in Hola.Rows)
                { 
                    unPedido = new Pedido(int.Parse(fila[0].ToString()), ((DateTime)fila[1]), int.Parse(fila[2].ToString()), 0);
                }

                bool registrosafectados = unPedido.actualizarPedido(unPedido);
                if (registrosafectados)
                {
                    MessageBox.Show(this, "El Pedido fue Renovado con exito", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    error = true;
                }
            }
            if (error == true)
            {
                MessageBox.Show(this, "Error al actualizar base de datos, el pedido no fue modificado","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
