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
using System.Windows.Forms.DataVisualization.Charting;

namespace MINIMARKET
{
    public partial class Dashboard : Form
    {
            private DashboardDatos datosDashboard;

            public Dashboard()
            {
                InitializeComponent();
                datosDashboard = new DashboardDatos();

                // Configurar fechas iniciales (Ejemplo: Últimos 7 días por defecto)
                dtpStartDate.Value = DateTime.Today.AddDays(-7);
                dtpEndDate.Value = DateTime.Now;
            }

            private void Dashboard_Load(object sender, EventArgs e)
            {
                CargarDatosDashboard();
            }

            private void CargarDatosDashboard()
        {
            // Validar que la fecha inicial no sea mayor a la final
            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                MessageBox.Show("La fecha de inicio no puede ser mayor a la fecha final.");
                return;
            }

            // Ejecutar las consultas pasando las fechas de los DateTimePickers
            datosDashboard.CargarDatosDashboard(dtpStartDate.Value, dtpEndDate.Value);

            // Asignar Valores a los Labels
            lblNumOrders.Text = datosDashboard.NumVentas.ToString();
            lblTotalRevenue.Text = "$" + datosDashboard.IngresosTotales.ToString("N2");
            lblTotalProfit.Text = "$" + datosDashboard.GananciasTotales.ToString("N2");
            
            lblNumCustomers.Text = datosDashboard.NumClientes.ToString();
            lblNumProducts.Text = datosDashboard.NumProductos.ToString();
            lblNumSuppliers.Text = datosDashboard.NumProveedores.ToString();

            // Cargar Gráfico de Barras (Ingresos)
            Graficodebarra.Series[0].Points.Clear(); // Cambia 'chartIngresos' por el Name de tu gráfico de barras
            foreach (var item in datosDashboard.GraficoIngresos)
            {
                Graficodebarra.Series[0].Points.AddXY(item.Fecha, item.Ingreso);
            }

            // Cargar Gráfico de Pastel (Top Productos)
            Graficocircular.Series[0].Points.Clear(); // Cambia 'chartProductos' por el Name de tu gráfico circular
            foreach (var item in datosDashboard.GraficoProductos)
            {
                Graficocircular.Series[0].Points.AddXY(item.Producto, item.Cantidad);
            }

           
            // Llenar el DataGridView de Bajo Stock
            dgvUnderstock.DataSource = datosDashboard.TablaBajoStock;
            dgvUnderstock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

            // ==========================================================
            // EVENTOS DE LOS BOTONES DE FECHA
            // ==========================================================

            private void btnToday_Click(object sender, EventArgs e)
            {
                dtpStartDate.Value = DateTime.Today;
                dtpEndDate.Value = DateTime.Now;
                DesactivarBotonesCustom();
                CargarDatosDashboard();
            }

            private void btnLast7Days_Click(object sender, EventArgs e)
            {
                dtpStartDate.Value = DateTime.Today.AddDays(-7);
                dtpEndDate.Value = DateTime.Now;
                DesactivarBotonesCustom();
                CargarDatosDashboard();
            }

            private void btnLast30Days_Click(object sender, EventArgs e)
            {
                dtpStartDate.Value = DateTime.Today.AddDays(-30);
                dtpEndDate.Value = DateTime.Now;
                DesactivarBotonesCustom();
                CargarDatosDashboard();
            }

            private void btnThisMonth_Click(object sender, EventArgs e)
            {
                dtpStartDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                dtpEndDate.Value = DateTime.Now;
                DesactivarBotonesCustom();
                CargarDatosDashboard();
            }

            private void btnCustomDate_Click(object sender, EventArgs e)
            {
                // Activa los calendarios y el botón OK para elegir fechas personalizadas
                dtpStartDate.Enabled = true;
                dtpEndDate.Enabled = true;
                btnOkCustomDate.Visible = true;
            }

            private void btnOkCustomDate_Click(object sender, EventArgs e)
            {
                CargarDatosDashboard();
            }

            // Método auxiliar para ocultar los controles personalizados cuando se usan filtros rápidos
            private void DesactivarBotonesCustom()
            {
                dtpStartDate.Enabled = false;
                dtpEndDate.Enabled = false;
                btnOkCustomDate.Visible = false;
            }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    }