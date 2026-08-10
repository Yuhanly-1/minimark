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
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
            AbrirFormInPanel(new MInicio(this));
            OcultarSubmenus();
        }
        public void AbrirFormInPanel(object formHijo)
        {
            // 1. Limpiar el panel por si ya hay otro formulario abierto adentro
            if (this.panelContenedor.Controls.Count > 0)
            {
                this.panelContenedor.Controls.RemoveAt(0);
            }

            // 2. Convertir el objeto recibido a tipo Form
            Form fh = formHijo as Form;

            // 3. Configurar el formulario para que no sea una ventana superior
            fh.TopLevel = false;

            // 4. Quitarle los bordes (opcional, pero recomendado para que se vea integrado)
            fh.FormBorderStyle = FormBorderStyle.None;

            // 5. Hacer que llene todo el espacio del panel
            fh.Dock = DockStyle.Fill;

            // 6. Agregar el formulario a la lista de controles del panel
            this.panelContenedor.Controls.Add(fh);
            this.panelContenedor.Tag = fh;

            // 7. Mostrar el formulario
            fh.Show();
        }
        private void button10_Click(object sender, EventArgs e)
        {
            DialogResult opcion = MessageBox.Show(
                "¿Qué acción desea realizar?\n\n" +
                "➔ Elija 'Sí' para CERRAR SESIÓN y volver al login.\n" +
                "➔ Elija 'No' para SALIR completamente del sistema.\n" +
                "➔ Elija 'Cancelar' para continuar en el menú.",
                "Opciones de Salida",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button3 
            );

          
            if (opcion == DialogResult.Yes)
            {
                
                this.Hide(); 

                inicio formInicio = new inicio();
                formInicio.Show(); 
            }
            else if (opcion == DialogResult.No)
            {

                Application.Exit(); 
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            MostrarSubmenu(menudemantenimiento);
        }

        private void button22_Click(object sender, EventArgs e)
        {
            MostrarSubmenu(menudeconsultas);
        }

        private void menu_Load(object sender, EventArgs e)
        {

        }
        // Método para ocultar los paneles al iniciar o al cambiar de menú
        private void OcultarSubmenus()
        {
            if (menudemantenimiento.Visible == true)
                menudemantenimiento.Visible = false;

            if (menudeconsultas.Visible == true)
                menudeconsultas.Visible = false;
        }

        // Método para alternar la visibilidad del panel seleccionado
        private void MostrarSubmenu(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                OcultarSubmenus(); // Cierra cualquier otro panel que esté abierto
                submenu.Visible = true; // Despliega el que seleccionaste
            }
            else
            {
                submenu.Visible = false; // Si ya estaba abierto, lo cierra
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            FMantEmpleado frm = new FMantEmpleado();
            frm.accion = "NUEVO";
            frm.ShowDialog();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            FMantCategoria frm = new FMantCategoria();
            frm.accion = "NUEVO";
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FConsEmpleado frm = new FConsEmpleado();
            frm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FConsCategoria frm = new FConsCategoria();
            frm.ShowDialog();
        }

        private void button22_Click_1(object sender, EventArgs e)
        {
            MostrarSubmenu(menudeconsultas);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FConsVenta());
        }

        private void button21_Click_1(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FMantEmpleado());
        }

        private void button20_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FMantCargo());
        }

        private void button19_Click_1(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FMantCategoria());
        }

        private void button18_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FMantDepartamento());
        }

        private void button17_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FMantEmpresa());
        }

        private void button16_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FMantProducto());
        }

        private void button15_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FMantUsuario());
        }

        private void button14_Click(object sender, EventArgs e)
        {
          
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FConsEmpleado());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FConsCargo());
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FConsCategoria());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FConsDepartamento());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FConsEmpresa());
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FConsProducto());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FConsUsuario());
        }

        private void reporte_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new repempleado());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OcultarSubmenus();
            AbrirFormInPanel(new MInicio(this));
        }

        private void Dashboard1_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new Dashboard());
        }

        private void acercad_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new Acercade());
        }

        private void bVenta_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FMantVenta());
        }
    }
}
