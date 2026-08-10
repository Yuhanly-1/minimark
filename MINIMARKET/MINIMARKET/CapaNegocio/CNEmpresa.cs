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
    public class CNEmpresa
    {
        public static string Guardar(int pEmpresaID, string pRNC, string pNombreEmpresa, string pTelefono, string pDireccion, string pEmail, string paccion)
        {
            CEEmpresa obj = new CEEmpresa
            {
                EmpresaID = pEmpresaID,
                RNC = pRNC,
                NombreEmpresa = pNombreEmpresa,
                Telefono = pTelefono,
                Direccion = pDireccion,
                Email = pEmail
            };

            Validar(obj);
            return new CD_Empresa().Guardar(obj, paccion);
        }

        private static void Validar(CEEmpresa obj)
        {
            if (string.IsNullOrWhiteSpace(obj.RNC))
                throw new Exception("Error: Debe indicar el RNC de la Empresa!");
            if (string.IsNullOrWhiteSpace(obj.NombreEmpresa))
                throw new Exception("Error: Debe indicar el Nombre de la Empresa!");
        }

        public DataTable ObtenerEmpresa()
        {
            return new CD_Empresa().Consultar();
        }
        public static string Eliminar(int pEmpresaID)
        {
            return new CD_Empresa().Eliminar(pEmpresaID);
        }
    }
}
