using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;


namespace Capa_Datos
{
    public class DashboardDatos : conexiondb
    {// Estructuras para los gráficos
        public struct VentasIngresos
        {
            public string Fecha { get; set; }
            public decimal Ingreso { get; set; }
        }

        public struct ProductosMasVendidos
        {
            public string Producto { get; set; }
            public int Cantidad { get; set; }
        }

        // Propiedades para los contadores
        public int NumVentas { get; private set; }
        public decimal IngresosTotales { get; private set; }
        public decimal GananciasTotales { get; private set; }
        public int NumClientes { get; private set; }
        public int NumProductos { get; private set; }
        public int NumProveedores { get; private set; }

        public List<VentasIngresos> GraficoIngresos { get; private set; }
        public List<ProductosMasVendidos> GraficoProductos { get; private set; }
        public DataTable TablaBajoStock { get; private set; }

        public void CargarDatosDashboard(DateTime fechaInicio, DateTime fechaFin)
        {
            // Ajustar las horas para cubrir el día completo
            fechaInicio = new DateTime(fechaInicio.Year, fechaInicio.Month, fechaInicio.Day, 0, 0, 0);
            fechaFin = new DateTime(fechaFin.Year, fechaFin.Month, fechaFin.Day, 23, 59, 59);

            using (var conexion = AbrirConexion())
            {
                // 1. Contadores Principales (Ventas, Ingresos, Ganancias)
                using (var comando = new SqlCommand())
                {
                    comando.Connection = conexion;
                    comando.CommandText = @"
                        SELECT 
                            COUNT(v.VentaID) as NumVentas,
                            ISNULL(SUM(d.Cantidad * d.PrecioUnitario), 0) as Ingresos,
                            ISNULL(SUM(d.Cantidad * (d.PrecioUnitario - p.PrecioCompra)), 0) as Ganancias
                        FROM Ventas v
                        INNER JOIN DetalleVentas d ON v.VentaID = d.VentaID
                        INNER JOIN Productos p ON d.ProductoID = p.ProductoID
                        WHERE v.FechaVenta BETWEEN @inicio AND @fin AND v.Estado = 'Activo'";

                    comando.Parameters.AddWithValue("@inicio", fechaInicio);
                    comando.Parameters.AddWithValue("@fin", fechaFin);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            NumVentas = Convert.ToInt32(reader["NumVentas"]);
                            IngresosTotales = Convert.ToDecimal(reader["Ingresos"]);
                            GananciasTotales = Convert.ToDecimal(reader["Ganancias"]);
                        }
                    }
                }

                // 2. Contadores Generales (Clientes, Productos, Proveedores)
                using (var comando = new SqlCommand("SELECT COUNT(*) FROM Usuarios", conexion))
                    NumClientes = (int)comando.ExecuteScalar();

                using (var comando = new SqlCommand("SELECT COUNT(*) FROM Productos", conexion))
                    NumProductos = (int)comando.ExecuteScalar();

                using (var comando = new SqlCommand("SELECT COUNT(*) FROM Empresa", conexion))
                    NumProveedores = (int)comando.ExecuteScalar();

                // 3. Gráfico de Ingresos por Fecha (Bar Chart)
                GraficoIngresos = new List<VentasIngresos>();
                using (var comando = new SqlCommand())
                {
                    comando.Connection = conexion;
                    comando.CommandText = @"
                        SELECT CAST(v.FechaVenta AS DATE) as Fecha, ISNULL(SUM(d.Cantidad * d.PrecioUnitario), 0) as Ingreso
                        FROM Ventas v
                        INNER JOIN DetalleVentas d ON v.VentaID = d.VentaID
                        WHERE v.FechaVenta BETWEEN @inicio AND @fin AND v.Estado = 'Activo'
                        GROUP BY CAST(v.FechaVenta AS DATE)";
                    comando.Parameters.AddWithValue("@inicio", fechaInicio);
                    comando.Parameters.AddWithValue("@fin", fechaFin);

                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GraficoIngresos.Add(new VentasIngresos
                            {
                                Fecha = Convert.ToDateTime(reader["Fecha"]).ToString("dd MMM"),
                                Ingreso = Convert.ToDecimal(reader["Ingreso"])
                            });
                        }
                    }
                }

                // 4. Gráfico Top 5 Productos (Pie Chart)
                GraficoProductos = new List<ProductosMasVendidos>();
                using (var comando = new SqlCommand())
                {
                    comando.Connection = conexion;
                    comando.CommandText = @"
                        SELECT TOP 5 p.NombreProducto, SUM(d.Cantidad) as CantidadVendida
                        FROM DetalleVentas d
                        INNER JOIN Ventas v ON d.VentaID = v.VentaID
                        INNER JOIN Productos p ON d.ProductoID = p.ProductoID
                        WHERE v.FechaVenta BETWEEN @inicio AND @fin AND v.Estado = 'Activo'
                        GROUP BY p.NombreProducto
                        ORDER BY CantidadVendida DESC";
                    comando.Parameters.AddWithValue("@inicio", fechaInicio);
                    comando.Parameters.AddWithValue("@fin", fechaFin);

                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GraficoProductos.Add(new ProductosMasVendidos
                            {
                                Producto = reader["NombreProducto"].ToString(),
                                Cantidad = Convert.ToInt32(reader["CantidadVendida"])
                            });
                        }
                    }
                }

                // 5. Productos con Bajo Stock (DataGrid)
                using (var comando = new SqlCommand())
                {
                    comando.Connection = conexion;
                    comando.CommandText = @"
                        SELECT NombreProducto as 'Producto', Stock, StockMinimo as 'Stock Mínimo'
                        FROM Productos 
                        WHERE Stock <= StockMinimo";

                    using (var reader = comando.ExecuteReader())
                    {
                        TablaBajoStock = new DataTable();
                        TablaBajoStock.Load(reader);
                    }
                }
            }
        }
    }
}