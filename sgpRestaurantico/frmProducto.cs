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
using logicaNegocio;

namespace sgpRestaurantico
{
    public partial class frmProducto : Form
    {
        String nombreFormulario = "Registro de Productos - " + Properties.Resources.Empresa;

        public frmProducto()
        {
            InitializeComponent();
        }

        private void frmProducto_Load(object sender, EventArgs e)
        {
            this.Text = nombreFormulario;
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtNombre.Text.Equals("") || txtPrecioUnidad.Text.Equals(""))
                {
                    
                    MessageBox.Show(this,
                        "Faltan datos.\nTodos los datos son requeridos.",
                        "¡Error! - " + Properties.Resources.Empresa,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                }
                else
                {

                    int precioUnidad = int.Parse(txtPrecioUnidad.Text);

                    if(precioUnidad > 0)
                    {
                        
                        Producto oProducto = new Producto(txtNombre.Text, precioUnidad);

                        if (oProducto.crearProducto(oProducto))
                        {

                            MessageBox.Show(this,
                            "Producto creado con exito.",
                            "¡Información! - " + Properties.Resources.Empresa,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                            txtNombre.Text = "";
                            txtPrecioUnidad.Text = "0";

                        }
                        else
                        {

                            MessageBox.Show(this,
                            "El producto no se ha creado.\n" + SqlServerDAO.getInstance().DescripcionErrorSQL,
                            "¡Error! - " + Properties.Resources.Empresa,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        }

                    }
                    else
                    {

                        MessageBox.Show(this,
                        "El precio por unidad debe ser mayor a 0.",
                        "¡Error! - " + Properties.Resources.Empresa,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    }

                }

            }
            catch(FormatException e1)
            {
                MessageBox.Show(this,
                        "Error al digitar el precio por unidad.\nSe requiere digitar un número mayor a 0.",
                        "¡Error! - " + Properties.Resources.Empresa,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
            }

        }

        private void btn_regresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
