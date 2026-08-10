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
    public class CNCargo
    {
        private CD_Cargo objDatosCargo = new CD_Cargo();
        public static string Guardar(int pCargoID, string pNombreCargo, bool pEstado, string paccion)
        {
            CECargo obj = new CECargo
            {
                CargoID = pCargoID,
                NombreCargo = pNombreCargo,
                Estado = pEstado
            };

            Validar(obj);
            return new CD_Cargo().Guardar(obj, paccion);
        }


        public DataTable ListarCargos()
        {

            return objDatosCargo.Consultar();
        }

        private static void Validar(CECargo obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreCargo))
                throw new Exception("Error: Debe indicar el Nombre del Cargo!");
        }
        public static string Eliminar(int pCargoID)
        {
            return new CD_Cargo().Eliminar(pCargoID);
        }

        public DataTable ObtenerCargos()
        {
            return new CD_Cargo().Consultar();
        }
    }
}
