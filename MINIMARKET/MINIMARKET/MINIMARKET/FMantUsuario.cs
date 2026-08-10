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
    public partial class FMantUsuario : Form
    {
        public string accion = "NUEVO";

        public int idUsuario = 0;
        public string nombre = "";
        public string correo = "";
        public string password = "";
        public DateTime fechaRegistro = DateTime.Now;
        public int idEmpleado = 0;

        public FMantUsuario()
        {
            InitializeComponent();
        }

        private void FMantUsuario_Load(object sender, EventArgs e)
        {
            // 1. PRIMERO llenamos la lista de empleados
            CargarEmpleados();

            // 2. LUEGO asignamos los valores dependiendo de la acción
            if (accion == "NUEVO")
            {
                txtId.Text = "0";
                dtpFechaRegistro.Value = DateTime.Now;
            }
            else if (accion == "EDITAR")
            {
                txtId.Text = idUsuario.ToString();
                txtNombre.Text = nombre;
                txtCorreo.Text = correo;
                txtPassword.Text = password;
                dtpFechaRegistro.Value = fechaRegistro;

                // Ahora sí seleccionará correctamente al empleado
                cboEmpleado.SelectedValue = idEmpleado;
            }
        }

        private void CargarEmpleados()
        {
            // Asumiendo que ya tienes tu clase CNEmpleado estructurada
            CNEmpleado objNegocioEmp = new CNEmpleado();
            DataTable dt = objNegocioEmp.ListarEmpleados();

            if (dt != null && dt.Rows.Count > 0)
            {
                cboEmpleado.DataSource = dt;
                // Usamos el alias que creamos en el procedimiento almacenado
                cboEmpleado.DisplayMember = "NombreCompleto";
                // El ID de tu tabla Empleados
                cboEmpleado.ValueMember = "ID_Empleado";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Parseo seguro del ID
                int id = 0;
                int.TryParse(txtId.Text, out id);

                string vNombre = txtNombre.Text;
                string vCorreo = txtCorreo.Text;
                string vPassword = txtPassword.Text;
                DateTime vFecha = dtpFechaRegistro.Value;

                // Validación de seguridad para el ComboBox
                if (cboEmpleado.SelectedValue == null)
                {
                    MessageBox.Show("Por favor seleccione el Empleado al que se le asignará el usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboEmpleado.Focus();
                    return; // Cancela el guardado si está vacío
                }

                // Extracción segura del ID
                int vEmpleadoId = Convert.ToInt32(cboEmpleado.SelectedValue);

                // Llamamos a tu método en la Capa de Negocio
                string respuesta = CNUsuario.Guardar(id, vNombre, vCorreo, vPassword, vFecha, vEmpleadoId, accion);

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