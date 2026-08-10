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
    public class CNCategoria
    {
        private CD_Categoria objDatosCategoria = new CD_Categoria();

        public static string Guardar(int pCategoriaID, string pNombreCategoria, bool pEstado, string paccion)
        {
            CECategoria obj = new CECategoria
            {
                CategoriaID = pCategoriaID,
                NombreCategoria = pNombreCategoria,
                Estado = pEstado
            };

            Validar(obj);
            return new CD_Categoria().Guardar(obj, paccion);
        }

        private static void Validar(CECategoria obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreCategoria))
                throw new Exception("Error: Debe indicar el Nombre de la Categoría!");
        }

        public DataTable ObtenerCategorias()
        {
            return new CD_Categoria().Consultar();
        }

        public DataTable ListarCategorias()
        {
            return objDatosCategoria.Consultar();
        }

        public string Eliminar(int pCategoriaID)
        {
            // Llamamos a la capa de datos
            return new CD_Categoria().Eliminar(pCategoriaID);
        }
    }
}
