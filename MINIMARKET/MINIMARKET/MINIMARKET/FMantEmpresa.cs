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
    public partial class FMantEmpresa : Form
    {
        public string accion = "NUEVO";

       
        public int idEmpresa = 0;
        public string rnc = "";
        public string nombre = "";
        public string telefono = "";
        public string direccion = "";
        public string email = "";

        public FMantEmpresa()
        {
            InitializeComponent();
        }

        private void FMantEmpresa_Load(object sender, EventArgs e)
        {
            if (accion == "NUEVO")
            {
                txtId.Text = "0";
            }
            else if (accion == "EDITAR")
            {
                txtId.Text = idEmpresa.ToString();
                txtRnc.Text = rnc;
                txtNombre.Text = nombre;
                txtTelefono.Text = telefono;
                txtDireccion.Text = direccion;
                txtEmail.Text = email;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtId.Text);
                string vRnc = txtRnc.Text;
                string vNombre = txtNombre.Text;

                // Manejamos los valores que permiten NULL según tu imagen SQL
                string vTelefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text;
                string vDireccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text;
                string vEmail = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text;

                string respuesta = CNEmpresa.Guardar(id, vRnc, vNombre, vTelefono, vDireccion, vEmail, accion);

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
