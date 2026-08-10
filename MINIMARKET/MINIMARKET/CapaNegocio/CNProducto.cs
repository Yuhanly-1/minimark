using Capa_Datos;
using Capa_Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data.Sql;

namespace CapaNegocio
{
    public class CNProducto
    {
        public static string Guardar(int pProductoID, string pCodigoBarra, string pNombreProducto, int pCategoriaID, decimal pPrecioCompra, decimal pPrecioVenta, int pStock, int pStockMinimo, bool pPagaITBIS, string paccion)
        {
            CEProducto obj = new CEProducto
            {
                ProductoID = pProductoID,
                CodigoBarra = pCodigoBarra,
                NombreProducto = pNombreProducto,
                CategoriaID = pCategoriaID,
                PrecioCompra = pPrecioCompra,
                PrecioVenta = pPrecioVenta,
                Stock = pStock,
                StockMinimo = pStockMinimo,
                PagaITBIS = pPagaITBIS
            };

            Validar(obj);
            return new CD_Producto().Guardar(obj, paccion);
        }

        private static void Validar(CEProducto obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreProducto))
                throw new Exception("Error: Debe indicar el Nombre del Producto!");
            if (obj.CategoriaID <= 0)
                throw new Exception("Error: Debe indicar una Categoría válida!");
            if (obj.PrecioCompra < 0 || obj.PrecioVenta < 0)
                throw new Exception("Error: Los precios no pueden ser valores negativos!");
            if (obj.PrecioVenta < obj.PrecioCompra)
                throw new Exception("Error: El precio de venta no puede ser menor al precio de compra!");
        }

        public static string Eliminar(int pProductoID)
        {
            return new CD_Producto().Eliminar(pProductoID);
        }

        public DataTable ObtenerProductos()
        {
            return new CD_Producto().Consultar();
        }

        // NUEVO MÉTODO: Se comunica con la capa de datos para el ComboBox de Ventas
        public DataTable ListarProductos()
        {
            return new CD_Producto().ListarParaCombo();
        }
    }
}