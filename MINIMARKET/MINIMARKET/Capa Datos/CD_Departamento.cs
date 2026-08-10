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
    public class CD_Departamento : conexiondb
    {
       

        public string Guardar(CEDepartamento objDepartamento, string paccion)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = null;

                if (paccion.ToUpper() == "NUEVO")
                {
                    micomando = new SqlCommand("sp_InsertarDepartamento", sqlCon);
                }
                else
                {
                    micomando = new SqlCommand("sp_ActualizarDepartamento", sqlCon);
                }

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;

                if (paccion.ToUpper() != "NUEVO")
                {
                    micomando.Parameters.AddWithValue("@DepartamentoID", objDepartamento.DepartamentoID);
                }
                micomando.Parameters.AddWithValue("@NombreDepartamento", objDepartamento.NombreDepartamento);
                micomando.Parameters.AddWithValue("@Estado", objDepartamento.Estado);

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

        public string Eliminar(int pDepartamentoID)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = new SqlCommand("sp_EliminarDepartamento", sqlCon);

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;
                micomando.Parameters.AddWithValue("@DepartamentoID", pDepartamentoID);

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
                    CommandText = "sp_ConsultarDepartamentos",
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