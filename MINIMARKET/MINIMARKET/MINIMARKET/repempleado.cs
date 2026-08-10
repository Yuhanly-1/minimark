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
    public partial class repempleado : Form
    {
        public repempleado()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            crystalReportViewer1.ReportSource = null;
            crystalReportViewer1.Refresh();
        }

        private void Mempleado_Click(object sender, EventArgs e)
        {
            string cadenaConexion = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\programacion 2\MINIMARKET\MINIMARKET\Capa Datos\Minimarkk.mdf"";Integrated Security=True";

            // 2. La consulta a tu tabla
            string consulta = "SELECT * FROM empleados";

            using (System.Data.SqlClient.SqlConnection conexion = new System.Data.SqlClient.SqlConnection(cadenaConexion))
            {
                try
                {
                    // 3. Obtenemos los datos frescos de la base de datos
                    System.Data.SqlClient.SqlDataAdapter adaptador = new System.Data.SqlClient.SqlDataAdapter(consulta, conexion);
                    System.Data.DataTable dtEmpleados = new System.Data.DataTable();
                    adaptador.Fill(dtEmpleados);

                    // 4. Le pasamos los datos a tu reporte (que ya se llama empleado1 en tu diseño)
                    empleado1.SetDataSource(dtEmpleados);

                    // 5. Mostramos el reporte en el visor de tu panel
                    crystalReportViewer1.ReportSource = empleado1;
                    crystalReportViewer1.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hubo un error al cargar el reporte: " + ex.Message);
                }
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            string cadenaConexion = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\programacion 2\MINIMARKET\MINIMARKET\Capa Datos\Minimarkk.mdf"";Integrated Security=True";

            // 2. La consulta a tu tabla
            string consulta = "SELECT * FROM cargos";

            using (System.Data.SqlClient.SqlConnection conexion = new System.Data.SqlClient.SqlConnection(cadenaConexion))
            {
                try
                {
                    // 3. Obtenemos los datos frescos de la base de datos
                    System.Data.SqlClient.SqlDataAdapter adaptador = new System.Data.SqlClient.SqlDataAdapter(consulta, conexion);
                    System.Data.DataTable dtcargos = new System.Data.DataTable();
                    adaptador.Fill(dtcargos);

                    // 4. Le pasamos los datos a tu reporte (que ya se llama cargo   en tu diseño)
                    cargo1.SetDataSource(dtcargos); 
                    // 5. Mostramos el reporte en el visor de tu panel
                    crystalReportViewer1.ReportSource = cargo1;
                    crystalReportViewer1.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hubo un error al cargar el reporte: " + ex.Message);
                }
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            string cadenaConexion = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\programacion 2\MINIMARKET\MINIMARKET\Capa Datos\Minimarkk.mdf"";Integrated Security=True";

            // 2. La consulta a tu tabla
            string consulta = "SELECT * FROM categorias";

            using (System.Data.SqlClient.SqlConnection conexion = new System.Data.SqlClient.SqlConnection(cadenaConexion))
            {
                try
                {
                    // 3. Obtenemos los datos frescos de la base de datos
                    System.Data.SqlClient.SqlDataAdapter adaptador = new System.Data.SqlClient.SqlDataAdapter(consulta, conexion);
                    System.Data.DataTable dtcategorias = new System.Data.DataTable();
                    adaptador.Fill(dtcategorias);

                    // 4. Le pasamos los datos a tu reporte (que ya se llama empleado1 en tu diseño)
                    categoria1.SetDataSource(dtcategorias);

                    // 5. Mostramos el reporte en el visor de tu panel
                    crystalReportViewer1.ReportSource = categoria1;
                    crystalReportViewer1.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hubo un error al cargar el reporte: " + ex.Message);
                }
            }
        }
    }
}
