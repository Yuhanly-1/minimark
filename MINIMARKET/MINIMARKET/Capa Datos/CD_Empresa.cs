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
    public class CD_Empresa : conexiondb
    {
        public string Guardar(CEEmpresa objEmpresa, string paccion)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = null;

                if (paccion.ToUpper() == "NUEVO")
                {
                    micomando = new SqlCommand("sp_InsertarEmpresa", sqlCon);
                }
                else
                {
                    micomando = new SqlCommand("sp_ActualizarEmpresa", sqlCon);
                }

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;

                if (paccion.ToUpper() != "NUEVO")
                {
                    micomando.Parameters.AddWithValue("@EmpresaID", objEmpresa.EmpresaID);
                }
                micomando.Parameters.AddWithValue("@RNC", objEmpresa.RNC);
                micomando.Parameters.AddWithValue("@NombreEmpresa", objEmpresa.NombreEmpresa);
                micomando.Parameters.AddWithValue("@Telefono", (object)objEmpresa.Telefono ?? DBNull.Value);
                micomando.Parameters.AddWithValue("@Direccion", (object)objEmpresa.Direccion ?? DBNull.Value);
                micomando.Parameters.AddWithValue("@Email", (object)objEmpresa.Email ?? DBNull.Value);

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
        public string Eliminar(int pEmpresaID)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = new SqlCommand("sp_EliminarEmpresa", sqlCon);

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;
                micomando.Parameters.AddWithValue("@EmpresaID", pEmpresaID);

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
        public DataTable Consultar()
        {
            DataTable dt = new DataTable();
            SqlDataReader leerDatos;
            try
            {
                SqlCommand sqlCmd = new SqlCommand
                {
                    Connection = AbrirConexion(),
                    CommandText = "sp_ConsultarEmpresa",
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