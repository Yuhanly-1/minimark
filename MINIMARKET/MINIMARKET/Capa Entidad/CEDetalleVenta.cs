using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidad
{
    public class CEDetalleVenta
    {
        private int dDetalleID, dVentaID, dProductoID, dCantidad;
        private decimal dPrecioUnitario;

        public CEDetalleVenta() { }

        public CEDetalleVenta(int pDetalleID, int pVentaID, int pProductoID, int pCantidad, decimal pPrecioUnitario)
        {
            this.dDetalleID = pDetalleID;
            this.dVentaID = pVentaID;
            this.dProductoID = pProductoID;
            this.dCantidad = pCantidad;
            this.dPrecioUnitario = pPrecioUnitario;
        }

        #region Propiedades de Acceso
        public int DetalleID
        {
            get { return dDetalleID; }
            set { dDetalleID = value; }
        }

        public int VentaID
        {
            get { return dVentaID; }
            set { dVentaID = value; }
        }

        public int ProductoID
        {
            get { return dProductoID; }
            set { dProductoID = value; }
        }

        public int Cantidad
        {
            get { return dCantidad; }
            set { dCantidad = value; }
        }

        public decimal PrecioUnitario
        {
            get { return dPrecioUnitario; }
            set { dPrecioUnitario = value; }
        }
        #endregion
    }
}
