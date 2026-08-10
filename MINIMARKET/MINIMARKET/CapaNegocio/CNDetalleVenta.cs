using Capa_Datos;
using Capa_Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data.Sql;

namespace CapaNegocio
{
    public class CNDetalleVenta
    {
        public static string Guardar(int pDetalleID, int pVentaID, int pProductoID, int pCantidad, decimal pPrecioUnitario, string paccion)
        {
            CEDetalleVenta obj = new CEDetalleVenta
            {
                DetalleID = pDetalleID,
                VentaID = pVentaID,
                ProductoID = pProductoID,
                Cantidad = pCantidad,
                PrecioUnitario = pPrecioUnitario
            };

            Validar(obj);
            return new CD_DetalleVenta().Guardar(obj, paccion);
        }

        private static void Validar(CEDetalleVenta obj)
        {
            if (obj.VentaID <= 0)
                throw new Exception("Error: El detalle debe estar asociado a un ID de Venta válido!");
            if (obj.ProductoID <= 0)
                throw new Exception("Error: Debe especificar un Producto válido!");
            if (obj.Cantidad <= 0)
                throw new Exception("Error: La cantidad vendida del producto debe ser mayor a 0!");
            if (obj.PrecioUnitario <= 0)
                throw new Exception("Error: El precio unitario debe ser mayor a 0!");
        }

        public DataTable ObtenerDetallePorVenta(int ventaID)
        {
            return new CD_DetalleVenta().ConsultarPorVenta(ventaID);
        }
    }
}
