using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Entidad
{
    public class CECargo
    {
        private int dCargoID;
        private string dNombreCargo;
        private bool dEstado;

        public CECargo() { }

        public CECargo(int pCargoID, string pNombreCargo, bool pEstado)
        {
            this.dCargoID = pCargoID;
            this.dNombreCargo = pNombreCargo;
            this.dEstado = pEstado;
        }

        #region Propiedades de Acceso
        public int CargoID
        {
            get { return dCargoID; }
            set { dCargoID = value; }
        }

        public string NombreCargo
        {
            get { return dNombreCargo; }
            set { dNombreCargo = value; }
        }

        public bool Estado
        {
            get { return dEstado; }
            set { dEstado = value; }
        }
        #endregion
    }
}
