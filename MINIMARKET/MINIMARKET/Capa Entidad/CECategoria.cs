using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidad
{
    public class CECategoria
    {
        private int dCategoriaID;
        private string dNombreCategoria;
        private bool dEstado;

        public CECategoria() { }

        public CECategoria(int pCategoriaID, string pNombreCategoria, bool pEstado)
        {
            this.dCategoriaID = pCategoriaID;
            this.dNombreCategoria = pNombreCategoria;
            this.dEstado = pEstado;
        }

        #region Propiedades de Acceso
        public int CategoriaID
        {
            get { return dCategoriaID; }
            set { dCategoriaID = value; }
        }

        public string NombreCategoria
        {
            get { return dNombreCategoria; }
            set { dNombreCategoria = value; }
        }

        public bool Estado
        {
            get { return dEstado; }
            set { dEstado = value; }
        }
        #endregion
    }
}
