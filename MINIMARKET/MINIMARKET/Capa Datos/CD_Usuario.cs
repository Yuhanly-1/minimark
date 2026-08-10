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
    public class CD_Usuario : conexiondb
    {
        public string Guardar(CEUsuario objUsuario, string paccion)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = null;

                if (paccion.ToUpper() == "NUEVO")
                {
                    micomando = new SqlCommand("sp_InsertarUsuario", sqlCon);
                }
                else
                {
                    micomando = new SqlCommand("sp_ActualizarUsuario", sqlCon);
                }

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;

                if (paccion.ToUpper() != "NUEVO")
                {
                    micomando.Parameters.AddWithValue("@UsuarioID", objUsuario.UsuarioID);
                }
                micomando.Parameters.AddWithValue("@Nombre", objUsuario.Nombre);
                micomando.Parameters.AddWithValue("@Correo", objUsuario.Correo);
                micomando.Parameters.AddWithValue("@password", objUsuario.Password);
                micomando.Parameters.AddWithValue("@FechaRegistro", objUsuario.FechaRegistro);
                micomando.Parameters.AddWithValue("@ID_Empleado", objUsuario.ID_Empleado);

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

        public string Eliminar(int pUsuarioID)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = new SqlCommand("sp_EliminarUsuario", sqlCon);

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;
                micomando.Parameters.AddWithValue("@UsuarioID", pUsuarioID);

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
                    CommandText = "sp_ConsultarUsuarios",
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

        // NUEVO MÉTODO: Exclusivo para llenar tu ComboBox en el Mantenimiento de Ventas
        public DataTable ListarParaCombo()
        {
            DataTable dt = new DataTable();
            SqlDataReader leerDatos;
            try
            {
                SqlCommand sqlCmd = new SqlCommand
                {
                    Connection = AbrirConexion(),
                    CommandText = "sp_listar_usuarios_combo", // El SP que creamos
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
        public DataTable Login(string usuario, string password)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conexion = AbrirConexion())
                {
                    using (SqlCommand comando = new SqlCommand())
                    {
                        comando.Connection = conexion;
                        // La consulta verifica si el texto ingresado coincide con el Nombre o con el Correo
                        comando.CommandText = @"
                    SELECT UsuarioID, Nombre, Correo, ID_Empleado 
                    FROM Usuarios 
                    WHERE (Nombre = @user OR Correo = @user) AND password = @pass";

                        comando.Parameters.AddWithValue("@user", usuario);
                        comando.Parameters.AddWithValue("@pass", password);

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception)
            {
                dt = null;
            }
            return dt;
        }
    }
}