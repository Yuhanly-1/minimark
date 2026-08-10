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
    public class CNVenta
    {
        public static string Guardar(int pVentaID, int pUsuarioID, int? pID_Empleado, DateTime pFechaVenta, string pTipoFactura, int pCondicionDias, string pEstado, string pObservacion, string paccion)
        {
            CEVenta obj = new CEVenta
            {
                VentaID = pVentaID,
                UsuarioID = pUsuarioID,
                ID_Empleado = pID_Empleado,
                FechaVenta = pFechaVenta,
                TipoFactura = pTipoFactura,
                CondicionDias = pCondicionDias,
                Estado = pEstado,
                Observacion = pObservacion
            };

            Validar(obj);
            return new CD_Venta().Guardar(obj, paccion);
        }
        public static string Anular(int pVentaID)
        {
            return new CD_Venta().Anular(pVentaID);
        }

        public static int ObtenerUltimaVentaID()
        {
            return new CD_Venta().ObtenerUltimaVentaID();
        }
        private static void Validar(CEVenta obj)
        {
            if (obj.UsuarioID <= 0)
                throw new Exception("Error: Debe registrar el código del Usuario que realiza la venta!");
            if (obj.TipoFactura != "Contado" && obj.TipoFactura != "Crédito")
                throw new Exception("Error: Tipo de factura inválido. Debe ser 'Contado' o 'Crédito'!");
            if (obj.TipoFactura == "Crédito" && obj.CondicionDias <= 0)
                throw new Exception("Error: Para facturas a Crédito, debe especificar una condición de días mayor a 0!");
        }

        public DataTable ObtenerVentas()
        {
            return new CD_Venta().Consultar();
        }
    }
}
