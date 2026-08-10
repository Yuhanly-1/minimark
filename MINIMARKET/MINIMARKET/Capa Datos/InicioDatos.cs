using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Capa_Datos
{
    public class InicioDatos : conexiondb
    {
        // Estructura para almacenar los puntos mensuales del gráfico
        public struct TendenciaVentas
        {
            public string Dia { get; set; } // Almacenará el nombre corto del mes
            public decimal Total { get; set; }
        }

        public decimal VentasTotalesHoy { get; private set; }
        public int CantidadTransaccionesHoy { get; private set; }
        public int UnidadesVendidasHoy { get; private set; }
        public DataTable TablaInventarioCritico { get; private set; }

        // Lista que alimentará el gráfico mensual
        public List<TendenciaVentas> VentasSemanal { get; private set; }

        public void CargarMétricasInicio()
        {
            DateTime hoyInicio = DateTime.Today;
            DateTime hoyFin = DateTime.Today.AddDays(1).AddTicks(-1);

            using (var conexion = AbrirConexion())
            {
                // 1. Obtener métricas del día actual
                using (var comando = new SqlCommand())
                {
                    comando.Connection = conexion;
                    comando.CommandText = @"
                        SELECT 
                            ISNULL(SUM(d.Cantidad * d.PrecioUnitario), 0) as Ventas,
                            COUNT(DISTINCT v.VentaID) as Transacciones,
                            ISNULL(SUM(d.Cantidad), 0) as ProductosVendidos
                        FROM Ventas v
                        INNER JOIN DetalleVentas d ON v.VentaID = d.VentaID
                        WHERE v.FechaVenta BETWEEN @inicio AND @fin AND v.Estado = 'Activo'";

                    comando.Parameters.AddWithValue("@inicio", hoyInicio);
                    comando.Parameters.AddWithValue("@fin", hoyFin);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            VentasTotalesHoy = Convert.ToDecimal(reader["Ventas"]);
                            CantidadTransaccionesHoy = Convert.ToInt32(reader["Transacciones"]);
                            UnidadesVendidasHoy = Convert.ToInt32(reader["ProductosVendidos"]);
                        }
                    }
                }

                // 2. CONSULTA MENSUAL: Agrupado por los meses del año actual
                VentasSemanal = new List<TendenciaVentas>();
                using (var comando = new SqlCommand())
                {
                    comando.Connection = conexion;
                    comando.CommandText = @"
                        SELECT 
                            MONTH(v.FechaVenta) as NumeroMes,
                            ISNULL(SUM(d.Cantidad * d.PrecioUnitario), 0) as Total
                        FROM Ventas v
                        INNER JOIN DetalleVentas d ON v.VentaID = d.VentaID
                        WHERE YEAR(v.FechaVenta) = YEAR(GETDATE()) AND v.Estado = 'Activo'
                        GROUP BY MONTH(v.FechaVenta)
                        ORDER BY NumeroMes ASC";

                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int numMes = Convert.ToInt32(reader["NumeroMes"]);
                            // CORREGIDO: Uso de GetAbbreviatedMonthName para evitar el error CS1061
                            string nombreMes = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(numMes);

                            VentasSemanal.Add(new TendenciaVentas
                            {
                                Dia = nombreMes,
                                Total = Convert.ToDecimal(reader["Total"])
                            });
                        }
                    }
                }

                // 3. Obtener los 5 artículos con stock más crítico
                using (var comando = new SqlCommand())
                {
                    comando.Connection = conexion;
                    comando.CommandText = @"
                        SELECT TOP 5 NombreProducto as [Producto], Stock as [Existencia]
                        FROM Productos 
                        ORDER BY Stock ASC";

                    using (var reader = comando.ExecuteReader())
                    {
                        TablaInventarioCritico = new DataTable();
                        TablaInventarioCritico.Load(reader);
                    }
                }
            }
        }
    }
}