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
    public class CNDepartamento
    {
        private CD_Departamento objDatosDepto = new CD_Departamento();
        public static string Guardar(int pDepartamentoID, string pNombreDepartamento, bool pEstado, string paccion)
        {
            CEDepartamento obj = new CEDepartamento
            {
                DepartamentoID = pDepartamentoID,
                NombreDepartamento = pNombreDepartamento,
                Estado = pEstado
            };

            Validar(obj);
            return new CD_Departamento().Guardar(obj, paccion);
        }
        public static string Eliminar(int pDepartamentoID)
        {
            return new CD_Departamento().Eliminar(pDepartamentoID);
        }
        private static void Validar(CEDepartamento obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreDepartamento))
                throw new Exception("Error: Debe indicar el Nombre del Departamento!");
        }

        public DataTable ListarDepartamentos()
        {
            return objDatosDepto.Consultar();
        }

        public DataTable ObtenerDepartamentos()
        {
            return new CD_Departamento().Consultar();
        }
    }
}
