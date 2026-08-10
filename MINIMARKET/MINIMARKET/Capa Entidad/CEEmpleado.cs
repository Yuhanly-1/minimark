using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidad
{
    public class CEEmpleado
    {
        private int dID_Empleado, dCargoID, dDepartamentoID;
        private string dCedula, dNombre, dApellido, dTelefono, dDireccion;
        private DateTime dFecha_Contratacion;
        private decimal dSueldo_Base;
        private bool dActivo;

        public CEEmpleado() { }

        public CEEmpleado(int pID_Empleado, string pCedula, string pNombre, string pApellido, string pTelefono, string pDireccion, DateTime pFecha_Contratacion, decimal pSueldo_Base, bool pActivo, int pCargoID, int pDepartamentoID)
        {
            this.dID_Empleado = pID_Empleado;
            this.dCedula = pCedula;
            this.dNombre = pNombre;
            this.dApellido = pApellido;
            this.dTelefono = pTelefono;
            this.dDireccion = pDireccion;
            this.dFecha_Contratacion = pFecha_Contratacion;
            this.dSueldo_Base = pSueldo_Base;
            this.dActivo = pActivo;
            this.dCargoID = pCargoID;
            this.dDepartamentoID = pDepartamentoID;
        }

        #region Propiedades de Acceso
        public int ID_Empleado
        {
            get { return dID_Empleado; }
            set { dID_Empleado = value; }
        }

        public string Cedula
        {
            get { return dCedula; }
            set { dCedula = value; }
        }

        public string Nombre
        {
            get { return dNombre; }
            set { dNombre = value; }
        }

        public string Apellido
        {
            get { return dApellido; }
            set { dApellido = value; }
        }

        public string Telefono
        {
            get { return dTelefono; }
            set { dTelefono = value; }
        }

        public string Direccion
        {
            get { return dDireccion; }
            set { dDireccion = value; }
        }

        public DateTime Fecha_Contratacion
        {
            get { return dFecha_Contratacion; }
            set { dFecha_Contratacion = value; }
        }

        public decimal Sueldo_Base
        {
            get { return dSueldo_Base; }
            set { dSueldo_Base = value; }
        }

        public bool Activo
        {
            get { return dActivo; }
            set { dActivo = value; }
        }

        public int CargoID
        {
            get { return dCargoID; }
            set { dCargoID = value; }
        }

        public int DepartamentoID
        {
            get { return dDepartamentoID; }
            set { dDepartamentoID = value; }
        }
        #endregion
    }
}
