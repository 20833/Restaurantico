using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;

namespace logicaNegocio
{
    public class Factura
    {
        private int idFactura;
        private int idPedido;
        private DateTime fecha;
        private string cliente;
        #region CapsuleMon
 
        public int IdFactura
        {
            get
            {
                return idFactura;
            }

            set
            {
                idFactura = value;
            }
        }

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

        public string Cliente
        {
            get
            {
                return cliente;
            }

            set
            {
                cliente = value;
            }
        }
        #endregion
        public Factura(int idPedido, string cliente)
        {
            this.IdPedido = idPedido;
            this.Cliente = cliente;
            fecha = baseDAO.SqlServerDAO.getInstance().TraerFechaHoraBaseDatos();
        }
        public bool crearFactura(Factura oFactura, int totalpagar) 
            {
                string SQline = "";
                SQline += "insert into tFactura (idPedido, fecha, cliente, totalPagar)" + " values (" + oFactura.idPedido  + ",'" + oFactura.fecha.ToString("dd/MM/yyyy H:mm:ss") + "','" + oFactura.cliente + "', " + totalpagar + ")";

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
        public int calcularTotalPagar(DataTable carritoDatos)
        {
            int total = 0;
            foreach (DataRow item in carritoDatos.Rows)
            {
                total += Convert.ToInt16(item["Total"]);
            }
            return total;
        }
        public int CalcularVuelto(int deuda, int pago)
        {
            return pago - deuda;
        }
        public void ImprimirFactura(int deuda, int pago, int vuelto)
        {
            Carrito uncarrito = new Carrito(0, 0, 0, 0);
            string dato = "";
            DataTable CARRODATOS = uncarrito.obtenerInformacionCarrito(IdPedido);
            IdFactura = baseDAO.SqlServerDAO.getInstance().ObtenerUltimoIDAutogeneradoFactura();
            FileStream fileName = new FileStream(@"C:\\Factura_" + IdFactura + ".Pdf", FileMode.Append, FileAccess.Write);
            Document PDF = new Document(PageSize.LETTER);
            PdfWriter.GetInstance(PDF, fileName);
            PDF.Open();
            PDF.NewPage();
            PDF.Add(new Paragraph("RestauranTico"));
            PDF.Add(new Paragraph("Calle la Calle, Alajuela, Alajuela, Costa Rica"));
            PDF.Add(new Paragraph("Factura : " + IdFactura));
            PDF.Add(Chunk.NEWLINE);
            PDF.Add(new Paragraph("---------------------------------------------"));
            PDF.Add(Chunk.NEWLINE);
            
            PdfPTable unatabla = new PdfPTable(4);
            unatabla.WidthPercentage = 100;

            PdfPCell nombre = new PdfPCell (new Paragraph("Producto"));
            unatabla.AddCell(nombre);

            PdfPCell cantidad = new PdfPCell(new Paragraph("Cantidad"));
            unatabla.AddCell(cantidad);

            PdfPCell precio = new PdfPCell(new Paragraph("Precio"));
            unatabla.AddCell(precio);

            PdfPCell total = new PdfPCell(new Paragraph("Total"));
            unatabla.AddCell(total);

            foreach (DataRow item in CARRODATOS.Rows)
            {
                nombre = new PdfPCell(new Paragraph("" + item[0].ToString()));
                unatabla.AddCell(nombre);

                cantidad = new PdfPCell(new Paragraph("" + item[2].ToString()));
                unatabla.AddCell(cantidad);

                precio = new PdfPCell(new Paragraph("" + item[1].ToString()));
                unatabla.AddCell(precio);

                total = new PdfPCell(new Paragraph("" + item[3].ToString()));
                unatabla.AddCell(total);
            }
            PDF.Add(unatabla);

            PDF.Add(Chunk.NEWLINE);
            if (cliente != "")
            {
                PDF.Add(new Paragraph("Cliente : " + cliente));
            }
            else
            {
                PDF.Add(new Paragraph("Cliente : " + "[NO NAME]"));
            }

            PDF.Add(new Paragraph("Total : " + deuda));
            PDF.Add(new Paragraph("Monto : " + pago));
            PDF.Add(new Paragraph("Vuelto : " + vuelto));
            
            PDF.Close();
        }
    }
}
