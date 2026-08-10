using CapaNegocio;
using iTextSharp.text.pdf.codec.wmf;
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
    public partial class FMantCategoria : Form
    {
        public int idCategoria = 0;
        public string nombreCategoria = "";
        public bool estado = true;
        public string accion = "NUEVO"; // Por defecto es nuevo, pero cambiará si vamos a editar
       
        public FMantCategoria()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Convertimos los valores de la pantalla a los tipos de datos que pide tu método Guardar
                int id = Convert.ToInt32(txtId.Text);
                string nombre = txtNombre.Text;
                bool estado = (cboEstado.Text == "Activo") ? true : false; // Si dice "Activo" es true, sino false

                // Llamamos a tu método estático de la capa negocio
                string respuesta = CNCategoria.Guardar(id, nombre, estado, accion);

                MessageBox.Show(respuesta, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (respuesta.Contains("correctamente"))
                {
                    this.DialogResult = DialogResult.OK; // Le dice al form padre que todo salió bien
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                // Aquí capturamos la validación que pusiste en CNCategoria (ej: "Error: Debe indicar el Nombre...")
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FMantCategoria_Load(object sender, EventArgs e)
        {
            if (accion == "NUEVO")
            {
                txtId.Text = "0";
                cboEstado.SelectedIndex = 0;
            }
            else if (accion == "EDITAR")
            {
                // Cargamos los datos que nos enviaron desde la consulta
                txtId.Text = idCategoria.ToString();
                txtNombre.Text = nombreCategoria;
                cboEstado.Text = estado ? "Activo" : "Inactivo";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
