using CapaNegocio;
using DocumentFormat.OpenXml.Wordprocessing;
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
    public partial class FMantDepartamento : Form
    {
        public string accion = "NUEVO";

        public int idDepartamento = 0;
        public string nombreDepartamento = "";
        public bool estado = true;
        public FMantDepartamento()
        {
            InitializeComponent();
        }

        private void FMantDepartamento_Load(object sender, EventArgs e)
        {
            if (accion == "NUEVO")
            {
                txtId.Text = "0";
                cboEstado.SelectedIndex = 0;
            }
            else if (accion == "EDITAR")
            {
                txtId.Text = idDepartamento.ToString();
                txtNombreDepartamento.Text = nombreDepartamento;
                cboEstado.Text = estado ? "Activo" : "Inactivo";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtId.Text);
                string vNombre = txtNombreDepartamento.Text;
                bool vEstado = (cboEstado.Text == "Activo");

                // Asegúrate de que el método Guardar en CNDepartamento coincida con los parámetros.
                string respuesta = CNDepartamento.Guardar(id, vNombre, vEstado, accion);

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
