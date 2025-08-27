using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using baseDAO;
using System.Collections;
using System.Data;

namespace logicaNegocio
{
    public class Carrito
    {

        #region Atributos
        private int idCarrito;
        private int idPedido;
        private int idProducto;
        private int cantidad;
        private int precio;

        #region GET & SET
        public int IdPedido
        {
            get
            {
                return idPedido;
            }

            set
            {
                idPedido = value;
            }
        }

        public int IdProducto
        {
            get
            {
                return idProducto;
            }

            set
            {
                idProducto = value;
            }
        }

        public int Cantidad
        {
            get
            {
                return cantidad;
            }

            set
            {
                cantidad = value;
            }
        }

        public int Precio
        {
            get
            {
                return precio;
            }

            set
            {
                precio = value;
            }
        }

        public int IdCarrito
        {
            get
            {
                return idCarrito;
            }

            set
            {
                idCarrito = value;
            }
        }
        #endregion
        #endregion

        #region Constructor
        /// <summary>
        /// Método Cosntructor
        /// </summary>
        /// <param name="idPedido">Identificación del pedido.</param>
        /// <param name="idProducto">Identificación del producto.</param>
        /// <param name="cantidad">Cantidad elegida del mismo producto.</param>
        /// <param name="precioUnidad">Precio por unidad del producto.</param>
        public Carrito(int idPedido, int idProducto, int cantidad, int precioUnidad)
        {
            this.IdPedido = idPedido;
            this.IdProducto = idProducto;
            this.Cantidad = cantidad;
            int aux = precioUnidad * cantidad;
            this.Precio = aux;
        }
        #endregion

        #region Método Agregar Producto a un Pedido
        /// <summary>
        /// Método para agregar un producto a un pedido especifico.
        /// </summary>
        /// <param name="oCarrito">Se debe recibir como parámetro una clase Producto instanciada.</param>
        /// <returns>True : se ha agregado. / False : no se ha agregado.</returns>
        public Boolean agregarProductoAlPedido(Carrito oCarrito)
        {
            String pSQL = "";
            pSQL += "insert into tCarrito (idPedido, idProducto, cantidad, precio)";
            pSQL += " values (" + oCarrito.IdPedido + ",";
            pSQL += "" + oCarrito.IdProducto + ",";
            pSQL += "" + oCarrito.Cantidad + ",";
            pSQL += "" + oCarrito.Precio + ")";

            Int32 registrosAfectados = 0;

            registrosAfectados = SqlServerDAO.getInstance().EjecutarSQL(pSQL);

            if (registrosAfectados > 0)
                return true;
            else
                return false;
        }
        #endregion

        #region Obtener toda la información del carrito de un Pedido especifico.
        /// <summary>
        /// Método para obtener toda la información de un pedido especifico.
        /// </summary>
        /// <param name="idPedido">Número de pedido del que se quiere obtener los productos asignados.</param>
        /// <returns>Retorna un DataSet que contiene información detallada de los productos pedidos.</returns>
        public DataTable obtenerInformacionCarrito(int idPedido)
        {
            String pSQL = "";
            pSQL += "select p.nombre as 'Producto', p.precioUnidad as  'Precio Unitario', c.cantidad as 'Cantidad', c.precio as 'Total'";
            pSQL += " from tProducto p inner join tCarrito c on c.idProducto = p.idProducto";
            pSQL += " where c.idPedido = " + idPedido;
            return SqlServerDAO.getInstance().EjecutarSQLDataTable(pSQL);
        }
        #endregion

    }
}
