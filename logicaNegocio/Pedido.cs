using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicaNegocio
{
    public class Pedido
    {
        private int idPeido;
        private DateTime fecha;
        private int numMesa;
        private int estado;
        // Variables

        #region Encapsuladitos
        public int IdPeido
        {
            get
            {
                return idPeido;
            }

            set
            {
                idPeido = value;
            }
        }

        public DateTime Fecha
        {
            get
            {
                return fecha;
            }

            set
            {
                fecha = value;
            }
        }

        public int NumMesa
        {
            get
            {
                return numMesa;
            }

            set
            {
                numMesa = value;
            }
        }

        public int Estado
        {
            get
            {
                return estado;
            }

            set
            {
                estado = value;
            }
        }
        #endregion
        public Pedido(int idPeido, DateTime fecha, int numMesa, int estado)
        {
            this.IdPeido = idPeido;
            this.Fecha = fecha;
            this.NumMesa = numMesa;
            this.Estado = estado;
        }
        public Boolean crearPedido(Pedido opedido)
        {
            string SQline = "";
            SQline += "insert into tPedido(fecha, numMesa, estado)" + " values (" + "'" + fecha.ToString("dd/MM/yyyy H:mm:ss") + "'" + "" + ", " + numMesa + "" + ", " + estado + ")";

            Int32 registrosafectados = 0;
            registrosafectados = baseDAO.SqlServerDAO.getInstance().EjecutarSQL(SQline);
            if (registrosafectados > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public Boolean actualizarPedido(Pedido opedido)
        {
            string SQline = "";
            SQline += "update tPedido set ";
            SQline += " numMesa ='" + numMesa + "',";
            SQline += " estado ='" + estado + "'";
            SQline += " where idPedido= " + idPeido;
            Int32 registrosAfectados = 0;

            registrosAfectados = baseDAO.SqlServerDAO.getInstance().EjecutarSQL(SQline);

            if (registrosAfectados > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public DataTable selectPedidos()
        {
            String oSQL = "";
            oSQL += "select idPedido, Fecha, numMesa, estado";
            oSQL += " from tPedido ";
            return baseDAO.SqlServerDAO.getInstance().EjecutarSQLDataTable(oSQL);

        }

        public DataTable selectPedidoConcatenado()
        {
            string Sqline = "Select CONCAT('Pedido: ', idPedido,' Mesa # ', numMesa) AS 'Mensaje', idPedido, fecha, numMesa, estado from tPedido";
            DataTable datos = baseDAO.SqlServerDAO.getInstance().EjecutarSQLDataTable(Sqline);
            return baseDAO.SqlServerDAO.getInstance().EjecutarSQLDataTable(Sqline);

        }

        public DataTable selectunPedido(int id)
        {
            String oSQL = "";
            oSQL += "select idPedido, Fecha, numMesa, estado";
            oSQL += " from tPedido where idPedido = " + id;
            return baseDAO.SqlServerDAO.getInstance().EjecutarSQLDataTable(oSQL);

        }


    }
}
