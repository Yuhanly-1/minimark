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
    public class CD_Producto : conexiondb
    {
        public string Guardar(CEProducto objProducto, string paccion)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = null;

                if (paccion.ToUpper() == "NUEVO")
                {
                    micomando = new SqlCommand("sp_InsertarProducto", sqlCon);
                }
                else
                {
                    micomando = new SqlCommand("sp_ActualizarProducto", sqlCon);
                }

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;

                if (paccion.ToUpper() != "NUEVO")
                {
                    micomando.Parameters.AddWithValue("@ProductoID", objProducto.ProductoID);
                }
                micomando.Parameters.AddWithValue("@CodigoBarra", (object)objProducto.CodigoBarra ?? DBNull.Value);
                micomando.Parameters.AddWithValue("@NombreProducto", objProducto.NombreProducto);
                micomando.Parameters.AddWithValue("@CategoriaID", objProducto.CategoriaID);
                micomando.Parameters.AddWithValue("@PrecioCompra", objProducto.PrecioCompra);
                micomando.Parameters.AddWithValue("@PrecioVenta", objProducto.PrecioVenta);
                micomando.Parameters.AddWithValue("@Stock", objProducto.Stock);
                micomando.Parameters.AddWithValue("@StockMinimo", objProducto.StockMinimo);
                micomando.Parameters.AddWithValue("@PagaITBIS", objProducto.PagaITBIS);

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

        public string Eliminar(int pProductoID)
        {
            string mensaje = "";
            SqlConnection sqlCon = new SqlConnection();
            try
            {
                sqlCon.ConnectionString = conexiondb.cadenaConexion;
                SqlCommand micomando = new SqlCommand("sp_EliminarProducto", sqlCon);

                sqlCon.Open();
                micomando.CommandType = CommandType.StoredProcedure;
                micomando.Parameters.AddWithValue("@ProductoID", pProductoID);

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
                    CommandText = "sp_ConsultarProductos",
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

       
        public DataTable ListarParaCombo()
        {
            DataTable dt = new DataTable();
            SqlDataReader leerDatos;
            try
            {
                SqlCommand sqlCmd = new SqlCommand
                {
                    Connection = AbrirConexion(),
                    CommandText = "sp_listar_productos_combo",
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