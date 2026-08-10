using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidad
{
    public class CEProducto
    {
        private int dProductoID, dCategoriaID, dStock, dStockMinimo;
        private string dCodigoBarra, dNombreProducto;
        private decimal dPrecioCompra, dPrecioVenta;
        private bool dPagaITBIS;

        public CEProducto() { }

        public CEProducto(int pProductoID, string pCodigoBarra, string pNombreProducto, int pCategoriaID, decimal pPrecioCompra, decimal pPrecioVenta, int pStock, int pStockMinimo, bool pPagaITBIS)
        {
            this.dProductoID = pProductoID;
            this.dCodigoBarra = pCodigoBarra;
            this.dNombreProducto = pNombreProducto;
            this.dCategoriaID = pCategoriaID;
            this.dPrecioCompra = pPrecioCompra;
            this.dPrecioVenta = pPrecioVenta;
            this.dStock = pStock;
            this.dStockMinimo = pStockMinimo;
            this.dPagaITBIS = pPagaITBIS;
        }

        #region Propiedades de Acceso
        public int ProductoID
        {
            get { return dProductoID; }
            set { dProductoID = value; }
        }

        public string CodigoBarra
        {
            get { return dCodigoBarra; }
            set { dCodigoBarra = value; }
        }

        public string NombreProducto
        {
            get { return dNombreProducto; }
            set { dNombreProducto = value; }
        }

        public int CategoriaID
        {
            get { return dCategoriaID; }
            set { dCategoriaID = value; }
        }

        public decimal PrecioCompra
        {
            get { return dPrecioCompra; }
            set { dPrecioCompra = value; }
        }

        public decimal PrecioVenta
        {
            get { return dPrecioVenta; }
            set { dPrecioVenta = value; }
        }

        public int Stock
        {
            get { return dStock; }
            set { dStock = value; }
        }

        public int StockMinimo
        {
            get { return dStockMinimo; }
            set { dStockMinimo = value; }
        }

        public bool PagaITBIS
        {
            get { return dPagaITBIS; }
            set { dPagaITBIS = value; }
        }
        #endregion
    }
}