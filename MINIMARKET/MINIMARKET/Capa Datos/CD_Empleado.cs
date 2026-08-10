using Capa_Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class CD_Empleado : conexiondb
    {
        public string Guardar(CEEmpleado objEmpleado, string paccion)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = null;

                if (paccion.ToUpper() == "NUEVO")
                {
                    micomando = new SqlCommand("sp_InsertarEmpleado", sqlCon);
                }
                else
                {
                    micomando = new SqlCommand("sp_ActualizarEmpleado", sqlCon);
                }

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;

                if (paccion.ToUpper() != "NUEVO")
                {
                    micomando.Parameters.AddWithValue("@ID_Empleado", objEmpleado.ID_Empleado);
                }
                micomando.Parameters.AddWithValue("@Cedula", objEmpleado.Cedula);
                micomando.Parameters.AddWithValue("@Nombre", objEmpleado.Nombre);
                micomando.Parameters.AddWithValue("@Apellido", objEmpleado.Apellido);
                micomando.Parameters.AddWithValue("@Telefono", (object)objEmpleado.Telefono ?? DBNull.Value);
                micomando.Parameters.AddWithValue("@Direccion", (object)objEmpleado.Direccion ?? DBNull.Value);
                micomando.Parameters.AddWithValue("@Fecha_Contratacion", objEmpleado.Fecha_Contratacion);
                micomando.Parameters.AddWithValue("@Sueldo_Base", objEmpleado.Sueldo_Base);
                micomando.Parameters.AddWithValue("@Activo", objEmpleado.Activo);
                micomando.Parameters.AddWithValue("@CargoID", objEmpleado.CargoID);
                micomando.Parameters.AddWithValue("@DepartamentoID", objEmpleado.DepartamentoID);

                mensaje = micomando.ExecuteNonQuery() == 1 ? "Los datos se guardaron correctamente!" : "No se pudo guardar correctamente los datos!";
            }
            catch (Exception ex)
            {
                mensaje = ex.Message;
            }
            finally
            {
                if (sqlCon.State == ConnectionState.Open)
                    sqlCon.Close();
            }
            return mensaje;
        }
        public string Eliminar(int pID_Empleado)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;

                // Se asume que crearás este procedimiento en SQL Server
                SqlCommand micomando = new SqlCommand("sp_EliminarEmpleado", sqlCon);

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;
                micomando.Parameters.AddWithValue("@ID_Empleado", pID_Empleado);

                mensaje = micomando.ExecuteNonQuery() == 1 ? "Registro eliminado correctamente!" : "No se pudo eliminar el registro.";
            }
            catch (Exception ex)
            {
                mensaje = ex.Message;
            }
            finally
            {
                if (sqlCon.State == ConnectionState.Open) sqlCon.Close();
            }
            return mensaje;
        }

        // NUEVO MÉTODO: Exclusivo para llenar tu ComboBox en el Mantenimiento de Usuarios
        public DataTable ListarParaCombo()
        {
            DataTable dt = new DataTable();
            SqlDataReader leerDatos;
            try
            {
                SqlCommand sqlCmd = new SqlCommand
                {
                    Connection = AbrirConexion(),
                    CommandText = "sp_listar_empleados", // El SP que concatena Nombre y Apellido
                    CommandType = CommandType.StoredProcedure
                };

                leerDatos = sqlCmd.ExecuteReader();
                dt.Load(leerDatos);
                sqlCmd.Connection.Close();
            }
            catch (Exception)
            {
                dt = null;
            }
            return dt;
        }

        public DataTable Consultar()
        {
            DataTable dt = new DataTable();
            SqlDataReader leerDatos;
            try
            {
                SqlCommand sqlCmd = new SqlCommand
                {
                    Connection = AbrirConexion(),
                    CommandText = "sp_ConsultarEmpleados",
                    CommandType = CommandType.StoredProcedure
                };

                leerDatos = sqlCmd.ExecuteReader();
                dt.Load(leerDatos);
                sqlCmd.Connection.Close();
            }
            catch (Exception)
            {
                dt = null;
            }
            return dt;
        }
    }
}