using Capa_Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_Entidad;

namespace MINIMARKET
{
    public partial class inicio : Form
    {
        public inicio()
        {
            InitializeComponent();
        }

        private void linkpass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Recuperar Contraseña corrreo de ayuda minimarYJKgmail.com");
        }

        private void inicio_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Capturar los datos de los TextBox (usando los nombres de tu diseño)
            string usuario = textuser.Text.Trim();
            string password = textcon.Text.Trim();

            // 2. Validar que los campos no estén vacíos
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor, ingrese su usuario/email y contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Consultar a la base de datos a través de la Capa Datos
            CD_Usuario cdUsuario = new CD_Usuario();
            DataTable dtUsuario = cdUsuario.Login(usuario, password);

            // 4. Verificar si se encontró el usuario en la base de datos
            if (dtUsuario != null && dtUsuario.Rows.Count > 0)
            {
                // ==========================================================
                // NUEVO: GUARDAR LOS DATOS EN LA SESIÓN GLOBAL DEL SISTEMA
                // ==========================================================
                SesionUsuario.UsuarioID = Convert.ToInt32(dtUsuario.Rows[0]["UsuarioID"]);
                SesionUsuario.Nombre = dtUsuario.Rows[0]["Nombre"].ToString();
                SesionUsuario.Correo = dtUsuario.Rows[0]["Correo"].ToString();

                // Login Exitoso: Saludar al usuario utilizando el nombre de la base de datos
                string nombreLogueado = SesionUsuario.Nombre;
                MessageBox.Show("¡Bienvenido al sistema, " + nombreLogueado + "!", "Acceso Concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Abrir el formulario principal (Menú con los submantenimientos)
                menu formPrincipal = new menu();
                formPrincipal.Show();

                // Ocultar el formulario de inicio de sesión actual
                this.Hide();
            }
            else
            {
                // Login Fallido: Limpiar el campo crítico y reenfocar
                MessageBox.Show("Usuario o contraseña incorrectos. Intente nuevamente.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textcon.Clear();  // Limpiar el campo de contraseña por seguridad
                textuser.Focus(); // Colocar el cursor de vuelta en el cuadro de texto del usuario
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textcon.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}