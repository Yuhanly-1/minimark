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
    public class CD_DetalleVenta : conexiondb
    {
        public string Guardar(CEDetalleVenta objDetalle, string paccion)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = null;

                if (paccion.ToUpper() == "NUEVO")
                {
                    micomando = new SqlCommand("sp_InsertarDetalleVenta", sqlCon);
                }
                else
                {
                    micomando = new SqlCommand("sp_ActualizarDetalleVenta", sqlCon);
                }

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;

                if (paccion.ToUpper() != "NUEVO")
                {
                    micomando.Parameters.AddWithValue("@DetalleID", objDetalle.DetalleID);
                }
                micomando.Parameters.AddWithValue("@VentaID", objDetalle.VentaID);
                micomando.Parameters.AddWithValue("@ProductoID", objDetalle.ProductoID);
                micomando.Parameters.AddWithValue("@Cantidad", objDetalle.Cantidad);
                micomando.Parameters.AddWithValue("@PrecioUnitario", objDetalle.PrecioUnitario);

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

        public DataTable ConsultarPorVenta(int ventaID)
        {
            DataTable dt = new DataTable();
            SqlDataReader leerDatos;
            try
            {
                SqlCommand sqlCmd = new SqlCommand
                {
                    Connection = AbrirConexion(),
                    CommandText = "sp_ConsultarDetallesPorVenta",
                    CommandType = CommandType.StoredProcedure
                };

                sqlCmd.Parameters.AddWithValue("@VentaID", ventaID);

                leerDatos = sqlCmd.ExecuteReader();
                dt.Load(leerDatos);
                sqlCmd.Connection.Close();
            }
            catch (Exception )
            {
                dt = null;
            }
            return dt;
        }
    }
}