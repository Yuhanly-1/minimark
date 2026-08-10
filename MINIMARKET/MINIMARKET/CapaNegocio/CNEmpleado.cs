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
    public class CNEmpleado
    {
        
        public static string Guardar(int pID_Empleado, string pCedula, string pNombre, string pApellido, string pTelefono, string pDireccion, DateTime pFecha_Contratacion, decimal pSueldo_Base, bool pActivo, int pCargoID, int pDepartamentoID, string paccion)
        {
            CEEmpleado obj = new CEEmpleado
            {
                ID_Empleado = pID_Empleado,
                Cedula = pCedula,
                Nombre = pNombre,
                Apellido = pApellido,
                Telefono = pTelefono,
                Direccion = pDireccion,
                Fecha_Contratacion = pFecha_Contratacion,
                Sueldo_Base = pSueldo_Base,
                Activo = pActivo,
                CargoID = pCargoID,
                DepartamentoID = pDepartamentoID
            };

            Validar(obj);
            return new CD_Empleado().Guardar(obj, paccion);
        }

        private static void Validar(CEEmpleado obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Cedula))
                throw new Exception("Error: Debe indicar la Cédula del Empleado!");
            if (string.IsNullOrWhiteSpace(obj.Nombre))
                throw new Exception("Error: Debe indicar el Nombre del Empleado!");
            if (string.IsNullOrWhiteSpace(obj.Apellido))
                throw new Exception("Error: Debe indicar el Apellido del Empleado!");
            if (obj.Sueldo_Base <= 0)
                throw new Exception("Error: El sueldo base debe ser mayor a cero!");
            if (obj.CargoID <= 0)
                throw new Exception("Error: Debe indicar un Cargo válido!");
            if (obj.DepartamentoID <= 0)
                throw new Exception("Error: Debe indicar un Departamento válido!");
        }

        public static string Eliminar(int pID_Empleado)
        {
            return new CD_Empleado().Eliminar(pID_Empleado);
        }

        public DataTable ListarEmpleados()
        {
            return new CD_Empleado().ListarParaCombo();
        }

        public DataTable ObtenerEmpleados()
        {
            return new CD_Empleado().Consultar();
        }
    }
}
