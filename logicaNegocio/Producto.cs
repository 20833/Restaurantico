using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using baseDAO;
using System.Data;
using System.Collections;

namespace logicaNegocio
{
    public class Producto
    {

        #region Atributos
        private int idProducto;
        private String nombre;
        private int precioUnidad;

        #region GET & SET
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

        public string Nombre
        {
            get
            {
                return nombre;
            }

            set
            {
                nombre = value;
            }
        }

        public int PrecioUnidad
        {
            get
            {
                return precioUnidad;
            }

            set
            {
                precioUnidad = value;
            }
        }
        #endregion
        #endregion

        #region Constructor
        /// <summary>
        /// Método constructo
        /// </summary>
        /// <param name="nombre">Nombre del producto.</param>
        /// <param name="precioUnidad">Precio por unidad del producto.</param>
        public Producto(String nombre, int precioUnidad)
        {
            this.Nombre = nombre;
            this.PrecioUnidad = precioUnidad;
        }
        #endregion

        #region Crear Producto
        /// <summary>
        /// Método para insertar Productos en la base de datos.
        /// </summary>
        /// <param name="oProducto">Se debe recibir como parámetro una clase Producto instanciada.</param>
        /// <returns>True : se ha agregado. / False : no se ha agregado.</returns>
        public Boolean crearProducto(Producto oProducto)
        {
            String pSQL = "";
            pSQL += "insert into tProducto (nombre, precioUnidad)";
            pSQL += " values ('" + oProducto.Nombre + "',";
            pSQL += "" + oProducto.PrecioUnidad + ")";

            Int32 registrosAfectados = 0;

            registrosAfectados = SqlServerDAO.getInstance().EjecutarSQL(pSQL);

            if (registrosAfectados > 0)
                return true;
            else
                return false;
        }
        #endregion

        #region Lista de Productos
        /// <summary>
        /// Método para obtener todos los Productos existentes en la base de datos.
        /// </summary>
        /// <returns>Un objeto ArrayList<Producto> para asignarlo a un combo o lista.</returns>
        public ArrayList listarProductos()
        {
            ArrayList lista = new ArrayList();
            String pSQL = "";
            pSQL += "select idProducto, nombre, precioUnidad from tProducto";
            DataTable oDataTable = SqlServerDAO.getInstance().EjecutarSQLDataTable(pSQL);

            foreach (DataRow fila in oDataTable.Rows)
            {
                int idProducto = int.Parse(fila["idProducto"].ToString());
                String nombre = fila["nombre"].ToString();
                int precioUnidad = int.Parse(fila["precioUnidad"].ToString());

                Producto oProducto = new Producto(nombre, precioUnidad);
                oProducto.IdProducto = idProducto;

                lista.Add(oProducto);
            }

            return lista;
        }
        #endregion

        public String toString()
        {
            return nombre + " _ " + precioUnidad;
        }
    }
}
