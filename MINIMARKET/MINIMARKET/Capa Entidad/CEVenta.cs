using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidad
{
    public class CEVenta
    {
        private int dVentaID, dUsuarioID, dCondicionDias;
        private int? dID_Empleado;
        private DateTime dFechaVenta;
        private string dTipoFactura, dEstado, dObservacion;

        public CEVenta() { }

        public CEVenta(int pVentaID, int pUsuarioID, int? pID_Empleado, DateTime pFechaVenta, string pTipoFactura, int pCondicionDias, string pEstado, string pObservacion)
        {
            this.dVentaID = pVentaID;
            this.dUsuarioID = pUsuarioID;
            this.dID_Empleado = pID_Empleado;
            this.dFechaVenta = pFechaVenta;
            this.dTipoFactura = pTipoFactura;
            this.dCondicionDias = pCondicionDias;
            this.dEstado = pEstado;
            this.dObservacion = pObservacion;
        }

        #region Propiedades de Acceso
        public int VentaID
        {
            get { return dVentaID; }
            set { dVentaID = value; }
        }

        public int UsuarioID
        {
            get { return dUsuarioID; }
            set { dUsuarioID = value; }
        }

        public int? ID_Empleado
        {
            get { return dID_Empleado; }
            set { dID_Empleado = value; }
        }

        public DateTime FechaVenta
        {
            get { return dFechaVenta; }
            set { dFechaVenta = value; }
        }

        public string TipoFactura
        {
            get { return dTipoFactura; }
            set { dTipoFactura = value; }
        }

        public int CondicionDias
        {
            get { return dCondicionDias; }
            set { dCondicionDias = value; }
        }

        public string Estado
        {
            get { return dEstado; }
            set { dEstado = value; }
        }

        public string Observacion
        {
            get { return dObservacion; }
            set { dObservacion = value; }
        }
        #endregion
    }
}
