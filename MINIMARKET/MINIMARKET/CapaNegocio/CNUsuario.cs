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
    public class CNUsuario
    {
        public static string Guardar(int pUsuarioID, string pNombre, string pCorreo, string pPassword, DateTime pFechaRegistro, int pID_Empleado, string paccion)
        {
            CEUsuario obj = new CEUsuario
            {
                UsuarioID = pUsuarioID,
                Nombre = pNombre,
                Correo = pCorreo,
                Password = pPassword,
                FechaRegistro = pFechaRegistro,
                ID_Empleado = pID_Empleado
            };

            Validar(obj);
            return new CD_Usuario().Guardar(obj, paccion);
        }

        private static void Validar(CEUsuario obj)
        {
            if (string.IsNullOrWhiteSpace(obj.Nombre))
                throw new Exception("Error: Debe indicar el Nombre de Usuario!");

            if (string.IsNullOrWhiteSpace(obj.Correo) || !obj.Correo.Contains("@"))
                throw new Exception("Error: Debe indicar un Correo electrónico válido!");

            if (string.IsNullOrWhiteSpace(obj.Password) || obj.Password.Length < 4)
                throw new Exception("Error: La contraseña debe tener al menos 4 caracteres!");

            if (obj.ID_Empleado <= 0)
                throw new Exception("Error: Debe asociar el usuario a un Empleado válido!");
        }

        public static string Eliminar(int pUsuarioID)
        {
            return new CD_Usuario().Eliminar(pUsuarioID);
        }

        public DataTable ObtenerUsuarios()
        {
            return new CD_Usuario().Consultar();
        }

        // NUEVO MÉTODO: Se comunica con la capa de datos para enviar la información al ComboBox
        public DataTable ListarUsuarios()
        {
            return new CD_Usuario().ListarParaCombo();
        }
    }
}