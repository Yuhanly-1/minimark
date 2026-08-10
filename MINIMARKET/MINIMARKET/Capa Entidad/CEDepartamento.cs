using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidad
{
    public class CEDepartamento
    {
        private int dDepartamentoID;
        private string dNombreDepartamento;
        private bool dEstado;

        public CEDepartamento() { }

        public CEDepartamento(int pDepartamentoID, string pNombreDepartamento, bool pEstado)
        {
            this.dDepartamentoID = pDepartamentoID;
            this.dNombreDepartamento = pNombreDepartamento;
            this.dEstado = pEstado;
        }

        #region Propiedades de Acceso
        public int DepartamentoID
        {
            get { return dDepartamentoID; }
            set { dDepartamentoID = value; }
        }

        public string NombreDepartamento
        {
            get { return dNombreDepartamento; }
            set { dNombreDepartamento = value; }
        }

        public bool Estado
        {
            get { return dEstado; }
            set { dEstado = value; }
        }
        #endregion
    }
}
