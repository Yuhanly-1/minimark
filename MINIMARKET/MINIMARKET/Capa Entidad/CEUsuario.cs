using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidad
{
    public class CEUsuario
    {
        private int dUsuarioID, dID_Empleado;
        private string dNombre, dCorreo, dPassword;
        private DateTime dFechaRegistro;

        public CEUsuario() { }

        public CEUsuario(int pUsuarioID, string pNombre, string pCorreo, string pPassword, DateTime pFechaRegistro, int pID_Empleado)
        {
            this.dUsuarioID = pUsuarioID;
            this.dNombre = pNombre;
            this.dCorreo = pCorreo;
            this.dPassword = pPassword;
            this.dFechaRegistro = pFechaRegistro;
            this.dID_Empleado = pID_Empleado;
        }

        #region Propiedades de Acceso
        public int UsuarioID
        {
            get { return dUsuarioID; }
            set { dUsuarioID = value; }
        }

        public string Nombre
        {
            get { return dNombre; }
            set { dNombre = value; }
        }

        public string Correo
        {
            get { return dCorreo; }
            set { dCorreo = value; }
        }

        public string Password
        {
            get { return dPassword; }
            set { dPassword = value; }
        }

        public DateTime FechaRegistro
        {
            get { return dFechaRegistro; }
            set { dFechaRegistro = value; }
        }

        public int ID_Empleado
        {
            get { return dID_Empleado; }
            set { dID_Empleado = value; }
        }
        #endregion
    }
}
