using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Data.Sql;

namespace Capa_Datos
{
    public class conexiondb
    {
        public static string cadenaConexion = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\programacion 2\MINIMARKET\MINIMARKET\Capa Datos\Minimarkk.mdf;Integrated Security=True";

        public SqlConnection dbconexion = new SqlConnection(cadenaConexion);

        protected SqlConnection AbrirConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }
    }
}
