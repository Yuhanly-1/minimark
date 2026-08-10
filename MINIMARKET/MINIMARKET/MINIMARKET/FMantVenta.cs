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
    public partial class FMantVenta : Form
    {
        public string accion = "NUEVO";
        public int idVenta = 0;
        public int idUsuario = 0;
        public int? idEmpleado = null;
        public DateTime fechaVenta = DateTime.Now;
        public string tipoFactura = "Contado";
        public int condicionDias = 0;
        public string estado = "Activo";
        public string observacion = "";

        private DataTable dtDetallesLocal = new DataTable();

        public FMantVenta()
        {
            InitializeComponent();
            ConfigurarGridDetalle();
        }

        private void ConfigurarGridDetalle()
        {
            dtDetallesLocal.Columns.Clear();
            dtDetallesLocal.Columns.Add("ProductoID", typeof(int));
            dtDetallesLocal.Columns.Add("Cantidad", typeof(int));
            dtDetallesLocal.Columns.Add("PrecioUnitario", typeof(decimal));
            dtDetallesLocal.Columns.Add("SubTotal", typeof(decimal));

            dgvDetalles.DataSource = dtDetallesLocal;

            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.AllowUserToResizeRows = false;
            dgvDetalles.ReadOnly = true;
            dgvDetalles.MultiSelect = false;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.RowHeadersVisible = false;

            dgvDetalles.BackgroundColor = Color.White;
            dgvDetalles.BorderStyle = BorderStyle.None;
            dgvDetalles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetalles.GridColor = Color.Gainsboro;

            dgvDetalles.EnableHeadersVisualStyles = false;
            dgvDetalles.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDetalles.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvDetalles.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDetalles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvDetalles.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvDetalles.ColumnHeadersHeight = 40;

            dgvDetalles.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvDetalles.DefaultCellStyle.ForeColor = Color.Black;
            dgvDetalles.DefaultCellStyle.BackColor = Color.White;
            dgvDetalles.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvDetalles.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvDetalles.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvDetalles.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvDetalles.RowTemplate.Height = 35;

            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            // Formato de las columnas
            dgvDetalles.Columns["PrecioUnitario"].DefaultCellStyle.Format = "N2";
            dgvDetalles.Columns["SubTotal"].DefaultCellStyle.Format = "N2";

            // Encabezados más amigables
            dgvDetalles.Columns["ProductoID"].HeaderText = "Producto";
            dgvDetalles.Columns["Cantidad"].HeaderText = "Cantidad";
            dgvDetalles.Columns["PrecioUnitario"].HeaderText = "Precio";
            dgvDetalles.Columns["SubTotal"].HeaderText = "Subtotal";
        }

        private void FMantVenta_Load(object sender, EventArgs e)
        {
            // 1. CARGAMOS LOS COMBOBOX PRIMERO
            CargarUsuarios();
            CargarEmpleados();
            CargarProductos();

            if (accion == "NUEVO")
            {
                txtIdVenta.Text = "0";

                if (cboTipoFactura.Items.Count > 0)
                {
                    cboTipoFactura.SelectedIndex = 0;
                }
                else
                {
                    cboTipoFactura.Text = "Contado";
                }

                cboEstado.Text = "Activo";
                cboEstado.Enabled = false;
            }
            else if (accion == "VER")
            {
                txtIdVenta.Text = idVenta.ToString();

                // 2. ASIGNAMOS LOS VALORES DE LA BASE DE DATOS
                cboUsuario.SelectedValue = idUsuario;
                if (idEmpleado != null)
                {
                    cboEmpleado.SelectedValue = idEmpleado;
                }

                cboTipoFactura.Text = tipoFactura;
                txtCondicionDias.Text = condicionDias.ToString();
                cboEstado.Text = estado;
                txtObservacion.Text = observacion;
                dtpFechaVenta.Value = fechaVenta;

                btnGuardar.Visible = false;
                button1.Visible = false; // Botón Agregar

                CNDetalleVenta objDetalle = new CNDetalleVenta();
                dgvDetalles.DataSource = objDetalle.ObtenerDetallePorVenta(idVenta);
            }
        }

        // --- MÉTODOS PARA LLENAR LOS LISTADOS ---
        private void CargarUsuarios()
        {
            CNUsuario objNegocioUsuario = new CNUsuario();
            DataTable dt = objNegocioUsuario.ListarUsuarios(); // Usa tu método existente o crear uno similar al de listar combos
            if (dt != null && dt.Rows.Count > 0)
            {
                cboUsuario.DataSource = dt;
                cboUsuario.DisplayMember = "Nombre";
                cboUsuario.ValueMember = "UsuarioID";
            }
        }

        private void CargarEmpleados()
        {
            CNEmpleado objNegocioEmp = new CNEmpleado();
            DataTable dt = objNegocioEmp.ListarEmpleados(); // Apunta a sp_listar_empleados
            if (dt != null && dt.Rows.Count > 0)
            {
                cboEmpleado.DataSource = dt;
                cboEmpleado.DisplayMember = "NombreCompleto";
                cboEmpleado.ValueMember = "ID_Empleado";
            }
        }

        private void CargarProductos()
        {
            CNProducto objNegocioProd = new CNProducto();
            DataTable dt = objNegocioProd.ListarProductos();
            if (dt != null && dt.Rows.Count > 0)
            {
                cboProducto.DataSource = dt;
                cboProducto.DisplayMember = "NombreProducto";
                cboProducto.ValueMember = "ProductoID";
            }
        }
        // ----------------------------------------

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (dtDetallesLocal.Rows.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto a la venta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Validación de ComboBox Usuario
                if (cboUsuario.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un Usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboUsuario.Focus();
                    return;
                }
                int vUsuario = Convert.ToInt32(cboUsuario.SelectedValue);

                // Manejo seguro del Empleado (puede ser nulo dependiendo de tu lógica)
                int? vEmpleado = null;
                if (cboEmpleado.SelectedValue != null)
                {
                    vEmpleado = Convert.ToInt32(cboEmpleado.SelectedValue);
                }

                // CORRECCIÓN: Validar y ajustar el texto de cboTipoFactura
                string vTipo = cboTipoFactura.Text;
                if (vTipo.Equals("Credito", StringComparison.OrdinalIgnoreCase))
                {
                    vTipo = "Crédito"; // Asegura que se envía con tilde a la CapaNegocio
                }

                int vDias = string.IsNullOrWhiteSpace(txtCondicionDias.Text) ? 0 : Convert.ToInt32(txtCondicionDias.Text);
                string vObs = txtObservacion.Text;

                string resVenta = CNVenta.Guardar(0, vUsuario, vEmpleado, dtpFechaVenta.Value, vTipo, vDias, "Activo", vObs, "NUEVO");

                if (resVenta.Contains("correctamente"))
                {
                    int nuevoVentaID = CNVenta.ObtenerUltimaVentaID();

                    foreach (DataRow fila in dtDetallesLocal.Rows)
                    {
                        int dProd = Convert.ToInt32(fila["ProductoID"]);
                        int dCant = Convert.ToInt32(fila["Cantidad"]);
                        decimal dPre = Convert.ToDecimal(fila["PrecioUnitario"]);

                        CNDetalleVenta.Guardar(0, nuevoVentaID, dProd, dCant, dPre, "NUEVO");
                    }

                    MessageBox.Show("Venta y detalles registrados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(resVenta, "Error al guardar venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Evento del Botón Agregar Producto
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Validación para evitar agregar nulos
                if (cboProducto.SelectedValue == null)
                {
                    MessageBox.Show("Por favor seleccione un Producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboProducto.Focus();
                    return;
                }

                int prodId = Convert.ToInt32(cboProducto.SelectedValue);
                int cantidad = Convert.ToInt32(txtCantidad.Text);
                decimal precio = Convert.ToDecimal(txtPrecio.Text);
                decimal subtotal = cantidad * precio;

                dtDetallesLocal.Rows.Add(prodId, cantidad, precio, subtotal);

                // Limpiamos los campos para el siguiente producto
                cboProducto.SelectedIndex = -1; // Esto vuelve el combobox a blanco
                txtCantidad.Clear();
                txtPrecio.Clear();
                cboProducto.Focus();
            }
            catch (Exception)
            {
                MessageBox.Show("Asegúrese de ingresar Cantidad y Precio válidos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}