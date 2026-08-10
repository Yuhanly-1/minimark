using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_Datos;
using Capa_Entidad;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;

namespace MINIMARKET
{
    public partial class MInicio : Form
    {
        private InicioDatos objetoDatos;
        private menu formPadre;

        // Constructor que recibe la referencia del formulario menú principal
        public MInicio(menu padre)
        {
            InitializeComponent();
            objetoDatos = new InicioDatos();
            this.formPadre = padre;
        }

        private void MInicio_Load(object sender, EventArgs e)
        {
            MostrarDatosSesion();
            CargarMetricasDelDia();
        }

        /// <summary>
        /// Muestra dinámicamente el nombre del usuario que ha iniciado sesión en el sistema.
        /// </summary>
        private void MostrarDatosSesion()
        {
            if (!string.IsNullOrEmpty(SesionUsuario.Nombre))
            {
                lblSaludo.Text = $"¡Hola, {SesionUsuario.Nombre}!";
                lblRol.Text = "Usuario Autenticado";
            }
            else
            {
                lblSaludo.Text = "¡Bienvenido al Sistema!";
                lblRol.Text = "Invitado";
            }
        }

        /// <summary>
        /// Consulta las métricas de base de datos e integra los estilos modernos a los componentes visuales.
        /// </summary>
        private void CargarMetricasDelDia()
        {
            // 1. Cargar la información desde las consultas SQL
            objetoDatos.CargarMétricasInicio();

            // 2. Asignar los valores del día a las tarjetas de resumen
            lblVentasHoy.Text = "RD$ " + objetoDatos.VentasTotalesHoy.ToString("N2");
            lblTransaccionesHoy.Text = objetoDatos.CantidadTransaccionesHoy.ToString();
            lblProductosHoy.Text = objetoDatos.UnidadesVendidasHoy.ToString();

            // 3. Llenar y renderizar los puntos del gráfico de líneas
            chartTendencia.Series[0].ChartType = SeriesChartType.Spline; // Suaviza la curva de la línea
            chartTendencia.Series[0].Points.Clear();

            foreach (var item in objetoDatos.VentasSemanal)
            {
                chartTendencia.Series[0].Points.AddXY(item.Dia, item.Total);
            }

            // ====================================================================
            // CONFIGURACIÓN DE ESTILOS MODERNOS Y ELEGANTES PARA EL CHART (MENSUAL)
            // ====================================================================

            // Fondo de los componentes del Chart
            chartTendencia.BackColor = Color.FromArgb(45, 57, 74);
            chartTendencia.ChartAreas[0].BackColor = Color.FromArgb(45, 57, 74);
            chartTendencia.Legends[0].Enabled = false;

            // MEJORA DEL TÍTULO EN BLANCO (TEXTO MENSUAL)
            if (chartTendencia.Titles.Count > 0)
            {
                chartTendencia.Titles[0].Text = "Tendencia de Ventas Mensual";
                chartTendencia.Titles[0].ForeColor = Color.White;
                chartTendencia.Titles[0].Font = new Font("Century Gothic", 12, FontStyle.Bold);
            }

            // Estilos de la línea principal y los nodos circulares
            chartTendencia.Series[0].Color = Color.FromArgb(174, 194, 217);
            chartTendencia.Series[0].BorderWidth = 4;
            chartTendencia.Series[0].MarkerStyle = MarkerStyle.Circle;
            chartTendencia.Series[0].MarkerSize = 10;
            chartTendencia.Series[0].MarkerColor = Color.FromArgb(231, 76, 60);
            chartTendencia.Series[0].MarkerBorderColor = Color.White;

            // CORREGIDO: Cambiado a entero '2' en lugar de '1.5f' para resolver el error CS0266
            chartTendencia.Series[0].MarkerBorderWidth = 2;

            // SUAVIZADO Y LIMPIEZA DE EJES
            // Eje X (Meses)
            chartTendencia.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.White;
            chartTendencia.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Century Gothic", 9, FontStyle.Regular);
            chartTendencia.ChartAreas[0].AxisX.LineColor = Color.FromArgb(70, 85, 105);
            chartTendencia.ChartAreas[0].AxisX.MajorGrid.LineWidth = 0;
            chartTendencia.ChartAreas[0].AxisX.MajorTickMark.LineColor = Color.FromArgb(70, 85, 105);

            // Eje Y (Montos de Ventas)
            chartTendencia.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.White;
            chartTendencia.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Century Gothic", 9, FontStyle.Regular);
            chartTendencia.ChartAreas[0].AxisY.LineColor = Color.Transparent;
            chartTendencia.ChartAreas[0].AxisY.MajorTickMark.Enabled = false;
            chartTendencia.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(60, 75, 95);
            chartTendencia.ChartAreas[0].AxisY.LabelStyle.Format = "RD${0:N0}";

            // ====================================================================
            // 4. CARGAR Y ESTILIZAR EL GRID DE INVENTARIO CRÍTICO
            // ====================================================================
            dgvCritico.DataSource = objetoDatos.TablaInventarioCritico;
            EstilizarGridCritico();
        }

        /// <summary>
        /// Aplica estilos visuales profesionales al DataGridView de inventario crítico.
        /// </summary>
        private void EstilizarGridCritico()
        {
            dgvCritico.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCritico.AllowUserToAddRows = false;
            dgvCritico.ReadOnly = true;
            dgvCritico.RowHeadersVisible = false;

            // Colores limpios integrados al diseño plano oscuro
            dgvCritico.BackgroundColor = Color.FromArgb(45, 57, 74);
            dgvCritico.BorderStyle = BorderStyle.None;
            dgvCritico.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Fuentes y estilos de celdas
            dgvCritico.DefaultCellStyle.BackColor = Color.FromArgb(45, 57, 74);
            dgvCritico.DefaultCellStyle.ForeColor = Color.White;
            dgvCritico.DefaultCellStyle.SelectionBackColor = Color.FromArgb(174, 194, 217);
            dgvCritico.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 43, 56);
        }

        // ACCIONES DE BOTONES DE ACCESO RÁPIDO
        private void button16_Click(object sender, EventArgs e)
        {
            this.formPadre.AbrirFormInPanel(new FMantProducto());
        }

        private void button14_Click(object sender, EventArgs e)
        {
            this.formPadre.AbrirFormInPanel(new FMantVenta());
        }

        private void button19_Click(object sender, EventArgs e)
        {
            this.formPadre.AbrirFormInPanel(new FMantCategoria());
        }

        // BOTÓN CERRAR SESIÓN / SALIR (ESQUINA SUPERIOR DERECHA)
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult opcion = MessageBox.Show(
                "¿Qué acción desea realizar?\n\n" +
                "Elija 'Sí' para CERRAR SESIÓN y volver al login.\n" +
                "Elija 'No' para SALIR completamente del sistema.\n" +
                "Elija 'Cancelar' para continuar en el menú.",
                "Opciones de Salida",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button3
            );

            if (opcion == DialogResult.Yes)
            {
                this.formPadre.Hide();
                inicio formInicio = new inicio();
                formInicio.Show();
            }
            else if (opcion == DialogResult.No)
            {
                Application.Exit();
            }
        }
    }
}