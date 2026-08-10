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
    public partial class FMantCargo : Form
    {
        public string accion = "NUEVO";
        public int idCargo = 0;
        public string nombreCargo = "";
        public bool estado = true;

        public FMantCargo()
        {
            InitializeComponent();
        }

        private void FMantCargo_Load(object sender, EventArgs e)
        {
            if (accion == "NUEVO")
            {
                txtId.Text = "0";
                cboEstado.SelectedIndex = 0;
            }
            else if (accion == "EDITAR")
            {
                txtId.Text = idCargo.ToString();
                txtNombreCargo.Text = nombreCargo;
                cboEstado.Text = estado ? "Activo" : "Inactivo";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtId.Text);
                string vNombre = txtNombreCargo.Text;
                bool vEstado = (cboEstado.Text == "Activo");

                string respuesta = CNCargo.Guardar(id, vNombre, vEstado, accion);

                MessageBox.Show(respuesta, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (respuesta.Contains("correctamente"))
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
