using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace MINIMARKET
{
    public partial class FMantEmpleado : Form
    {
        public string accion = "NUEVO";
        public int idEmpleado = 0;
        public string cedula = "";
        public string nombre = "";
        public string apellido = "";
        public string telefono = "";
        public string direccion = "";
        public DateTime fechaContratacion = DateTime.Now;
        public decimal sueldoBase = 0;
        public bool activo = true;
        public int cargoId = 0;
        public int departamentoId = 0;

        public FMantEmpleado()
        {
            InitializeComponent();
        }

        private void BGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validar ID (Si está vacío en un registro "Nuevo", asignamos 0 de forma segura)
                int id = 0;
                int.TryParse(txtId.Text, out id);

                string vCedula = txtCedula.Text;
                string vNombre = txtNombre.Text;
                string vApellido = txtApellido.Text;
                string vTelefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text;
                string vDireccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text;
                DateTime vFecha = dtpFechaContratacion.Value;

                decimal vSueldo = 0;
                decimal.TryParse(txtSueldoBase.Text, out vSueldo);

                bool vActivo = (cboActivo.Text == "Activo");

                // 2. Validar selección de Cargo para evitar errores por valores nulos
                if (cboCargo.SelectedValue == null)
                {
                    MessageBox.Show("Por favor seleccione el Cargo del empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboCargo.Focus();
                    return; // Detiene la ejecución para que no intente guardar
                }
                int vCargo = Convert.ToInt32(cboCargo.SelectedValue);

                // 3. Validar selección de Departamento
                if (cboDepartamento.SelectedValue == null)
                {
                    MessageBox.Show("Por favor seleccione el Departamento del empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboDepartamento.Focus();
                    return;
                }
                int vDepto = Convert.ToInt32(cboDepartamento.SelectedValue);

                // 4. Enviar a la capa de negocio
                string respuesta = CNEmpleado.Guardar(
                    id, vCedula, vNombre, vApellido, vTelefono, vDireccion,
                    vFecha, vSueldo, vActivo, vCargo, vDepto, accion
                );

                MessageBox.Show(respuesta, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 5. Cerrar formulario solo si fue exitoso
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

        private void FMantEmpleado_Load(object sender, EventArgs e)
        {
            if (accion == "NUEVO")
            {
                txtId.Text = "0";
                cboActivo.SelectedIndex = 0;
                dtpFechaContratacion.Value = DateTime.Now;
            }
            else if (accion == "EDITAR")
            {
                txtId.Text = idEmpleado.ToString();
                txtCedula.Text = cedula;
                txtNombre.Text = nombre;
                txtApellido.Text = apellido;
                txtTelefono.Text = telefono;
                txtDireccion.Text = direccion;
                dtpFechaContratacion.Value = fechaContratacion;
                txtSueldoBase.Text = sueldoBase.ToString();
                cboActivo.Text = activo ? "Activo" : "Inactivo";
                cboCargo.Text = cargoId.ToString();
                cboDepartamento.Text = departamentoId.ToString();
            }
            CargarCargos();
            CargarDepartamentos();
        }

        private void CargarCargos()
        {
            CNCargo objNegocioCargo = new CNCargo();
            DataTable dt = objNegocioCargo.ListarCargos();

            if (dt != null && dt.Rows.Count > 0)
            {
                cboCargo.DataSource = dt;
                cboCargo.DisplayMember = "NombreCargo"; 
                cboCargo.ValueMember = "CargoID";       
            }
        }

        private void CargarDepartamentos()
        {
            CNDepartamento objNegocioDepto = new CNDepartamento();
            DataTable dt = objNegocioDepto.ListarDepartamentos();

            if (dt != null && dt.Rows.Count > 0)
            {
                cboDepartamento.DataSource = dt;
                cboDepartamento.DisplayMember = "NombreDepartamento"; 
                cboDepartamento.ValueMember = "DepartamentoID";      
            }
        }

        private void BCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbNombre_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                txtNombre.BackColor = Color.LightSalmon;
            else
                txtNombre.BackColor = Color.White;
        }

        private void FMantEmpleado_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}