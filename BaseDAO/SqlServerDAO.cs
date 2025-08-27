using System;

using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace baseDAO
{
    public class SqlServerDAO
    {
        #region Atributos
        private SqlConnection oConexion;

        private String codigoUsuario = "";

        private String claveUsuario = "";

        private String servidorBaseDatos = "";

        private String baseDatos = "";

        private static SqlServerDAO instance = null;

        private static Boolean errorSQL = false;

        private static String descripcionErrorSQL;

        private static String descripcionEstadoConexion;
        #endregion

        #region GET & SET
        public string CodigoUsuario
        {
            get
            {
                return codigoUsuario;
            }

            set
            {
                codigoUsuario = value;
            }
        }

        public string ClaveUsuario
        {
            get
            {
                return claveUsuario;
            }

            set
            {
                claveUsuario = value;
            }
        }

        public string ServidorBaseDatos
        {
            get
            {
                return servidorBaseDatos;
            }

            set
            {
                servidorBaseDatos = value;
            }
        }

        public string BaseDatos
        {
            get
            {
                return baseDatos;
            }

            set
            {
                baseDatos = value;
            }
        }

        public bool ErrorSQL
        {
            get
            {
                return errorSQL;
            }

            set
            {
                errorSQL = value;
            }
        }

        public string DescripcionErrorSQL
        {
            get
            {
                return descripcionErrorSQL;
            }

            set
            {
                descripcionErrorSQL = value;
            }
        }

        public string DescripcionEstadoConexion
        {
            get
            {
                return descripcionEstadoConexion;
            }

            set
            {
                descripcionEstadoConexion = value;
            }
        }
        #endregion

        private SqlServerDAO(String pServidorBD,
                                String pBaseDatos,
                                String pUsuario,
                                String pClaveUsuario)
        {
            this.ServidorBaseDatos = pServidorBD;
            this.BaseDatos = pBaseDatos;
            this.CodigoUsuario = pUsuario;
            this.ClaveUsuario = pClaveUsuario;
        }

        private SqlServerDAO()
        {
            this.ServidorBaseDatos = "";
            this.BaseDatos = "";
            this.CodigoUsuario = "";
            this.ClaveUsuario = "";
        }

        ~SqlServerDAO()
        {
            try
            {
                ErrorSQL = false;
                oConexion.Close();
            }
            catch (SqlException errorConexion)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error al cerrar la conexión con la Base de Datos:\n\n";
                DescripcionErrorSQL += errorConexion.Message;
            }
            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error al cerrar la conexión con la Base de Datos:\n\n";
                DescripcionErrorSQL += error.Message;
            }
        }


        public static SqlServerDAO getInstance(String pServidorBD,
                                                String pBaseDatos,
                                                String pUsuario,
                                                String pClaveUsuario
            )
        {
            if (instance == null)
            {
                instance = new SqlServerDAO(pServidorBD,
                    pBaseDatos, pUsuario, pClaveUsuario);
            }
            return instance;
        }

        public static SqlServerDAO getInstance()
        {
            if (instance == null)
            {
                instance = new SqlServerDAO();
            }
            return instance;
        }

        public Boolean AbrirConexion()
        {
            SqlConnectionStringBuilder oAyudante
                = new SqlConnectionStringBuilder();

            Boolean resultado = false;

            ErrorSQL = false;

            oAyudante.UserID = codigoUsuario;
            oAyudante.Password = claveUsuario;
            oAyudante.DataSource = servidorBaseDatos;
            oAyudante.InitialCatalog = baseDatos;

            if (instance.oConexion != null)
            {
                if (instance.EstadoConexion())
                {
                    ErrorSQL = true;
                    descripcionErrorSQL = "Ya hay una conexión Activa con un servidor de Base de Datos SQL Server.";
                    return false;
                }
            }

            oConexion = new SqlConnection(oAyudante.ToString());

            try
            {
                oConexion.Open();
                resultado = true;

                EjecutarSQL("set dateformat dmy");
            }

            catch (SqlException errorConexion)
            {
                ErrorSQL = true;
                instance = null;
                DescripcionErrorSQL = "Error al conectarse a la Base de Datos SQL Server:\n\n";
                DescripcionErrorSQL += errorConexion.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                instance = null;
                DescripcionErrorSQL = "Error al conectarse a la Base de Datos SQL Server:\n\n";
                DescripcionErrorSQL += error.Message;
            }

            oAyudante = null;
            return resultado;
        }

        public Boolean EstadoConexion()
        {
            String mensaje = "";

            switch (oConexion.State)
            {
                case ConnectionState.Broken:
                    mensaje = "Conexión Quebrada";
                    break;
                case ConnectionState.Closed:
                    mensaje = "Conexión Cerrada";
                    break;
                case ConnectionState.Connecting:
                    mensaje = "Conectandose...";
                    break;
                case ConnectionState.Executing:
                    mensaje = "Ejecutando sentencia SQL";
                    break;
                case ConnectionState.Fetching:
                    mensaje = "Extrayendo tuplas";
                    break;
                case ConnectionState.Open:
                    mensaje = "Conexión Abierta";
                    break;
            }

            this.DescripcionEstadoConexion = mensaje;

            if (
                    (oConexion.State == ConnectionState.Open) ||
                    (oConexion.State == ConnectionState.Executing) ||
                    (oConexion.State == ConnectionState.Fetching)
                )
            {
                return true;
            }
            else
                return false;

        }

        #region EjecutarSQL

        public Int32 EjecutarSQL(String pSQL)
        {
            Int32 registrosAfectado = 0;

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = pSQL;
                oCommand.CommandType = CommandType.Text;

                registrosAfectado = oCommand.ExecuteNonQuery();

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return registrosAfectado;
        }

        public Int32 EjecutarSQL(DbCommand oCommand)
        {
            Int32 registrosAfectado = 0;

            try
            {
                ErrorSQL = false;

                oCommand.Connection = oConexion;

                registrosAfectado = oCommand.ExecuteNonQuery();

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return registrosAfectado;
        }

        #endregion

        #region EjecutarSQLConsultas
        public DbDataReader EjecutarSQLDataReader(String pSQL)
        {
            SqlDataReader oSQLDataReader = null;

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = pSQL;
                oCommand.CommandType = CommandType.Text;

                oSQLDataReader = oCommand.ExecuteReader();

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return oSQLDataReader;
        }

        public DataTable EjecutarSQLDataTable(String pSQL)
        {
            SqlDataAdapter oSQLDataAdapter = new SqlDataAdapter();
            DataTable oDataTable = new DataTable();

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = pSQL;
                oCommand.CommandType = CommandType.Text;

                oSQLDataAdapter.SelectCommand = oCommand;
                oSQLDataAdapter.Fill(oDataTable);

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return oDataTable;
        }

        public DataSet EjecutarSQLDataSet(String pSQL)
        {
            SqlDataAdapter oSQLDataAdapter = new SqlDataAdapter();
            DataSet oDataSet = new DataSet();

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = pSQL;
                oCommand.CommandType = CommandType.Text;

                oSQLDataAdapter.SelectCommand = oCommand;
                oSQLDataAdapter.Fill(oDataSet);

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return oDataSet;
        }
        #endregion

        #region SQL Escalar

        public Int32 EjecutarSQLScalarInt(String pSQL)
        {
            Int32 resultadoScalar = 0;

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = pSQL;
                oCommand.CommandType = CommandType.Text;

                resultadoScalar = (Int32)oCommand.ExecuteScalar();

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return resultadoScalar;
        }

        public String EjecutarSQLScalarString(String pSQL)
        {
            String resultadoScalar = "";

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = pSQL;
                oCommand.CommandType = CommandType.Text;

                resultadoScalar = (String)oCommand.ExecuteScalar();

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return resultadoScalar;
        }


        public Double EjecutarSQLScalarDouble(String pSQL)
        {
            Double resultadoScalar = 0;

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = pSQL;
                oCommand.CommandType = CommandType.Text;

                resultadoScalar = (Double)oCommand.ExecuteScalar();

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return resultadoScalar;
        }

        public DateTime EjecutarSQLScalarDateTime(String pSQL)
        {
            DateTime resultadoScalar = new DateTime();

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = pSQL;
                oCommand.CommandType = CommandType.Text;

                resultadoScalar = Convert.ToDateTime(oCommand.ExecuteScalar());

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return resultadoScalar;
        }

        public DateTime TraerFechaHoraBD()
        {
            DateTime resultadoScalar = DateTime.Now;

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = "select GetDate()";
                oCommand.CommandType = CommandType.Text;

                resultadoScalar = Convert.ToDateTime(oCommand.ExecuteScalar());

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en EjecutarSQL\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return resultadoScalar;
        }
        #endregion

        #region Otros
        /// <summary>
        /// Leer la fecha y hora del servidor de Base de Datos
        /// </summary>
        /// <returns>Fecha Hora del servidor de Base de Datos</returns>
        public DateTime TraerFechaHoraBaseDatos()
        {

            //Declaración de Variables locales
            DateTime oFecha = DateTime.Now;
            SqlCommand oCommand = new SqlCommand();

            try
            {
                oCommand.Connection = oConexion;
                oCommand.CommandText = "select GetDate()";
                oCommand.CommandType = CommandType.Text;

                ErrorSQL = false;
                oFecha = (DateTime)oCommand.ExecuteScalar();
            }

            catch (SqlException errorSql)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en TraerFechaHoraBaseDatos:\n";
                DescripcionErrorSQL += errorSql.Message;
            }
            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error General en TraerFechaHoraBaseDatos:\n";
                DescripcionErrorSQL += error.Message;
            }

            return oFecha;
        }

        /// <summary>
        /// Método para obtener el último ID Autogenerado de Base de Datos
        /// </summary>
        /// <returns>Un int32 que representa el último ID autogenerado de cualquier tabla de la Base de Datos</returns>
        public Int32 ObtenerUltimoIDAutogenerado()
        {
            Int32 id = 0;

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = "select max(idPedido) from tPedido;";
                oCommand.CommandType = CommandType.Text;

                id = (int) oCommand.ExecuteScalar();

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en ObtenerUltimoIDAutogenerado\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en ObtenerUltimoIDAutogenerado\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return id;
        }
        public Int32 ObtenerUltimoIDAutogeneradoFactura()
        {
            Int32 id = 0;

            try
            {
                ErrorSQL = false;
                SqlCommand oCommand = new SqlCommand();

                oCommand.Connection = oConexion;
                oCommand.CommandText = "select max(idFactura) from tFactura;";
                oCommand.CommandType = CommandType.Text;

                id = (int)oCommand.ExecuteScalar();

            }
            catch (SqlException errorSQL)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en ObtenerUltimoIDAutogenerado\n\n";
                DescripcionErrorSQL += errorSQL.Message;
            }

            catch (Exception error)
            {
                ErrorSQL = true;
                DescripcionErrorSQL = "Error de SQL en ObtenerUltimoIDAutogenerado\n\n";
                DescripcionErrorSQL += error.Message;
            }

            return id;
        }
        #endregion
    }
}