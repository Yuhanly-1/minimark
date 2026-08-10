using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MINIMARKET
{
    public partial class FMantProducto : Form
    {
        public string accion = "NUEVO";

        public int idProducto = 0;
        public string codigoBarra = "";
        public string nombre = "";
        public int categoriaId = 0;
        public decimal precioCompra = 0;
        public decimal precioVenta = 0;
        public int stock = 0;
        public int stockMinimo = 0;
        public bool pagaITBIS = true;

        public FMantProducto()
        {
            InitializeComponent();
        }

        private void FMantProducto_Load(object sender, EventArgs e)
        {
            // 1. PRIMERO llenamos el ComboBox para que tenga datos
            CargarCategorias();

            // 2. LUEGO evaluamos la acción y asignamos los valores
            if (accion == "NUEVO")
            {
                txtId.Text = "0";
                cboPagaITBIS.SelectedIndex = 0; // Por defecto "Sí"
            }
            else if (accion == "EDITAR")
            {
                txtId.Text = idProducto.ToString();
                txtCodigoBarra.Text = codigoBarra;
                txtNombre.Text = nombre;

                // Como ya cargamos las categorías arriba, esto ahora sí funcionará:
                cboCategoria.SelectedValue = categoriaId;

                txtPrecioCompra.Text = precioCompra.ToString();
                txtPrecioVenta.Text = precioVenta.ToString();
                txtStock.Text = stock.ToString();
                txtStockMinimo.Text = stockMinimo.ToString();
                cboPagaITBIS.Text = pagaITBIS ? "Si" : "No";
            }
        }

        private void CargarCategorias()
        {
            CNCategoria objNegocioCat = new CNCategoria();
            DataTable dt = objNegocioCat.ListarCategorias();

            if (dt != null && dt.Rows.Count > 0)
            {
                cboCategoria.DataSource = dt;
                cboCategoria.DisplayMember = "NombreCategoria";
                cboCategoria.ValueMember = "CategoriaID";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Parseo seguro del ID por si el TextBox está vacío
                int id = 0;
                int.TryParse(txtId.Text, out id);

                string vCodigo = string.IsNullOrWhiteSpace(txtCodigoBarra.Text) ? null : txtCodigoBarra.Text;
                string vNombre = txtNombre.Text;

                // Validación de nulos para la Categoría
                if (cboCategoria.SelectedValue == null)
                {
                    MessageBox.Show("Por favor seleccione la Categoría del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboCategoria.Focus();
                    return; // Detenemos la ejecución aquí
                }
                int vCategoria = Convert.ToInt32(cboCategoria.SelectedValue);

                decimal vCompra = 0; decimal.TryParse(txtPrecioCompra.Text, out vCompra);
                decimal vVenta = 0; decimal.TryParse(txtPrecioVenta.Text, out vVenta);
                int vStock = 0; int.TryParse(txtStock.Text, out vStock);
                int vStockMin = 0; int.TryParse(txtStockMinimo.Text, out vStockMin);

                bool vITBIS = (cboPagaITBIS.Text == "Sí");

                // Llamamos a la Capa de Negocio
                string respuesta = CNProducto.Guardar(
                    id, vCodigo, vNombre, vCategoria, vCompra, vVenta, vStock, vStockMin, vITBIS, accion);

                MessageBox.Show(respuesta, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (respuesta.Contains("correctamente"))
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}