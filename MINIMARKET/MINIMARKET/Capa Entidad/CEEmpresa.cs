using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidad
{
    public class CEEmpresa
    {
        private int dEmpresaID;
        private string dRNC;
        private string dNombreEmpresa;
        private string dTelefono;
        private string dDireccion;
        private string dEmail;

        public CEEmpresa() { }

        public CEEmpresa(int pEmpresaID, string pRNC, string pNombreEmpresa, string pTelefono, string pDireccion, string pEmail)
        {
            this.dEmpresaID = pEmpresaID;
            this.dRNC = pRNC;
            this.dNombreEmpresa = pNombreEmpresa;
            this.dTelefono = pTelefono;
            this.dDireccion = pDireccion;
            this.dEmail = pEmail;
        }

        #region Propiedades de Acceso
        public int EmpresaID
        {
            get { return dEmpresaID; }
            set { dEmpresaID = value; }
        }

        public string RNC
        {
            get { return dRNC; }
            set { dRNC = value; }
        }

        public string NombreEmpresa
        {
            get { return dNombreEmpresa; }
            set { dNombreEmpresa = value; }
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

        public string Email
        {
            get { return dEmail; }
            set { dEmail = value; }
        }
        #endregion
    }
}
