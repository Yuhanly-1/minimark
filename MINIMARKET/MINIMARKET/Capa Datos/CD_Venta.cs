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
    public class CD_Venta : conexiondb
    {
        public string Guardar(CEVenta objVenta, string paccion)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = null;

                if (paccion.ToUpper() == "NUEVO")
                {
                    micomando = new SqlCommand("sp_InsertarVenta", sqlCon);
                }
                else
                {
                    micomando = new SqlCommand("sp_ActualizarVenta", sqlCon);
                }

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;

                if (paccion.ToUpper() != "NUEVO")
                {
                    micomando.Parameters.AddWithValue("@VentaID", objVenta.VentaID);
                }
                micomando.Parameters.AddWithValue("@UsuarioID", objVenta.UsuarioID);
                micomando.Parameters.AddWithValue("@ID_Empleado", (object)objVenta.ID_Empleado ?? DBNull.Value);
                micomando.Parameters.AddWithValue("@FechaVenta", objVenta.FechaVenta);
                micomando.Parameters.AddWithValue("@TipoFactura", objVenta.TipoFactura);
                micomando.Parameters.AddWithValue("@CondicionDias", objVenta.CondicionDias);
                micomando.Parameters.AddWithValue("@Estado", objVenta.Estado);
                micomando.Parameters.AddWithValue("@Observacion", (object)objVenta.Observacion ?? DBNull.Value);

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
        public string Anular(int pVentaID)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = new SqlCommand("sp_AnularVenta", sqlCon);
                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;
                micomando.Parameters.AddWithValue("@VentaID", pVentaID);
                mensaje = micomando.ExecuteNonQuery() == 1 ? "Venta anulada correctamente!" : "No se pudo anular la venta.";
            }
            catch (Exception ex) { mensaje = ex.Message; }
            finally { if (sqlCon.State == ConnectionState.Open) sqlCon.Close(); }
            return mensaje;
        }

        public int ObtenerUltimaVentaID()
        {
            int ultimoID = 0;
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = new SqlCommand("SELECT ISNULL(MAX(VentaID), 0) FROM Ventas", sqlCon);
                sqlCon.Open();
                micomando.CommandType = CommandType.Text;
                ultimoID = Convert.ToInt32(micomando.ExecuteScalar());
            }
            catch (Exception) { ultimoID = 0; }
            finally { if (sqlCon.State == ConnectionState.Open) sqlCon.Close(); }
            return ultimoID;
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
                    CommandText = "sp_ConsultarVentas",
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