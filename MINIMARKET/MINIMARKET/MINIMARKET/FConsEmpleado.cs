using CapaNegocio;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MINIMARKET
{
    public partial class FConsEmpleado : Form
    {
        private int rowToPrint = 0;
        public int vtieneparametro = 0, indice = 0;

        public FConsEmpleado()
        {
            InitializeComponent();
        }

        private void FConsEmpleado_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgvEmpleados.EnableHeadersVisualStyles = false;
            dgvEmpleados.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 75, 121);
            dgvEmpleados.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEmpleados.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            dgvEmpleados.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvEmpleados.BackgroundColor = Color.WhiteSmoke;
            dgvEmpleados.BorderStyle = BorderStyle.None;
            dgvEmpleados.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.MultiSelect = false;
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.AllowUserToAddRows = false;

            // Diseño Responsivo
            dgvEmpleados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Agregar columna de botón EDITAR
            if (!dgvEmpleados.Columns.Contains("ColEditar"))
            {
                DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn();
                colEditar.Name = "ColEditar";
                colEditar.HeaderText = "Modificar";
                colEditar.Text = "✏️ Editar";
                colEditar.UseColumnTextForButtonValue = true;
                colEditar.FlatStyle = FlatStyle.Flat;
                dgvEmpleados.Columns.Add(colEditar);
            }

            // Agregar columna de botón ELIMINAR/INACTIVAR
            if (!dgvEmpleados.Columns.Contains("ColEliminar"))
            {
                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
                colEliminar.Name = "ColEliminar";
                colEliminar.HeaderText = "Inactivar";
                colEliminar.Text = "❌ Eliminar";
                colEliminar.UseColumnTextForButtonValue = true;
                colEliminar.FlatStyle = FlatStyle.Flat;
                dgvEmpleados.Columns.Add(colEliminar);
            }
        }

        public void CargarDatos()
        {
            try
            {
                CNEmpleado objNegocio = new CNEmpleado();
                dgvEmpleados.DataSource = objNegocio.ObtenerEmpleados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FMantEmpleado frm = new FMantEmpleado();
            frm.accion = "NUEVO";

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvEmpleados.DataSource != null)
            {
                DataTable dt = (DataTable)dgvEmpleados.DataSource;
                // Filtramos por Cédula, Nombre o Apellido
                dt.DefaultView.RowFilter = string.Format(
                    "Cedula LIKE '%{0}%' OR Nombre LIKE '%{0}%' OR Apellido LIKE '%{0}%'",
                    txtBuscar.Text.Trim()
                );
            }
        }

        private void dgvEmpleados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvEmpleados.Rows[e.RowIndex];

            if (dgvEmpleados.Columns[e.ColumnIndex].Name == "ColEditar")
            {
                try
                {
                    FMantEmpleado frm = new FMantEmpleado();
                    frm.accion = "EDITAR";

                    // Se validan los nulos para evitar crasheos si la base de datos trae celdas vacías
                    frm.idEmpleado = fila.Cells["ID_Empleado"].Value != DBNull.Value ? Convert.ToInt32(fila.Cells["ID_Empleado"].Value) : 0;
                    frm.cedula = fila.Cells["Cedula"].Value?.ToString() ?? "";
                    frm.nombre = fila.Cells["Nombre"].Value?.ToString() ?? "";
                    frm.apellido = fila.Cells["Apellido"].Value?.ToString() ?? "";
                    frm.telefono = fila.Cells["Telefono"].Value?.ToString() ?? "";
                    frm.direccion = fila.Cells["Direccion"].Value?.ToString() ?? "";

                    if (fila.Cells["Fecha_Contratacion"].Value != DBNull.Value)
                        frm.fechaContratacion = Convert.ToDateTime(fila.Cells["Fecha_Contratacion"].Value);

                    frm.sueldoBase = fila.Cells["Sueldo_Base"].Value != DBNull.Value ? Convert.ToDecimal(fila.Cells["Sueldo_Base"].Value) : 0;
                    frm.activo = fila.Cells["Activo"].Value != DBNull.Value ? Convert.ToBoolean(fila.Cells["Activo"].Value) : false;

                    // SOLUCIÓN: Pasamos un 0 por defecto para no depender del Procedimiento Almacenado
                    frm.cargoId = 0;
                    frm.departamentoId = 0;

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarDatos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al intentar editar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            if (dgvEmpleados.Columns[e.ColumnIndex].Name == "ColEliminar")
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea eliminar o inactivar este empleado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(fila.Cells["ID_Empleado"].Value);
                    string mensaje = CNEmpleado.Eliminar(id);
                    MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.Rows.Count == 0) return;
            rowToPrint = 0;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            System.Drawing.Font fontTitulo = new System.Drawing.Font("Arial", 16, FontStyle.Bold);
            System.Drawing.Font fontCabecera = new System.Drawing.Font("Arial", 8, FontStyle.Bold);
            System.Drawing.Font fontCuerpo = new System.Drawing.Font("Arial", 8, FontStyle.Regular);
            Brush brushTexto = Brushes.Black;
            Pen penLinea = new Pen(Color.Gray, 1);

            int x = e.MarginBounds.Left - 20;
            int y = e.MarginBounds.Top;
            int cellHeight = 25;

            int[] colWidths = { 40, 80, 100, 100, 80, 120, 80, 80, 50, 50, 50 };

            e.Graphics.DrawString("REPORTE DE EMPLEADOS", fontTitulo, brushTexto, x, y);
            y += 40;
            e.Graphics.DrawString("Generado: " + DateTime.Now.ToShortDateString(), fontCuerpo, brushTexto, x, y);
            y += 30;

            int colIndexImpresion = 0;
            foreach (DataGridViewColumn col in dgvEmpleados.Columns)
            {
                if (col.Name == "ColEditar" || col.Name == "ColEliminar" || !col.Visible) continue;

                if (colIndexImpresion < colWidths.Length)
                {
                    e.Graphics.DrawRectangle(penLinea, x, y, colWidths[colIndexImpresion], cellHeight);
                    e.Graphics.DrawString(col.HeaderText, fontCabecera, brushTexto, x + 2, y + 5);
                    x += colWidths[colIndexImpresion];
                    colIndexImpresion++;
                }
            }

            x = e.MarginBounds.Left - 20;
            y += cellHeight;

            while (rowToPrint < dgvEmpleados.Rows.Count)
            {
                DataGridViewRow row = dgvEmpleados.Rows[rowToPrint];
                if (!row.IsNewRow)
                {
                    if (y + cellHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    colIndexImpresion = 0;
                    foreach (DataGridViewColumn col in dgvEmpleados.Columns)
                    {
                        if (col.Name == "ColEditar" || col.Name == "ColEliminar" || !col.Visible) continue;

                        if (colIndexImpresion < colWidths.Length)
                        {
                            e.Graphics.DrawRectangle(penLinea, x, y, colWidths[colIndexImpresion], cellHeight);
                            string valor = row.Cells[col.Index].Value?.ToString() ?? "";

                            if (col.Name == "Activo" && row.Cells[col.Index].Value != DBNull.Value)
                                valor = Convert.ToBoolean(row.Cells[col.Index].Value) ? "Sí" : "No";

                            e.Graphics.DrawString(valor, fontCuerpo, brushTexto, x + 2, y + 5);
                            x += colWidths[colIndexImpresion];
                            colIndexImpresion++;
                        }
                    }

                    x = e.MarginBounds.Left - 20;
                    y += cellHeight;
                }
                rowToPrint++;
            }
            e.HasMorePages = false;
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf|CSV (*.csv)|*.csv";
            sfd.FileName = "Reporte_Empleados_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string extension = Path.GetExtension(sfd.FileName).ToLower();

                    switch (extension)
                    {
                        case ".xlsx": ExportarExcel(sfd.FileName); break;
                        case ".pdf": ExportarPDF(sfd.FileName); break;
                        case ".csv": ExportarCSV(sfd.FileName); break;
                    }
                    MessageBox.Show("Datos exportados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportarExcel(string ruta)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                var hoja = wb.Worksheets.Add("Empleados");
                int colActiva = 1;

                for (int i = 0; i < dgvEmpleados.Columns.Count; i++)
                {
                    if (dgvEmpleados.Columns[i].Name == "ColEditar" || dgvEmpleados.Columns[i].Name == "ColEliminar" || !dgvEmpleados.Columns[i].Visible) continue;

                    hoja.Cell(1, colActiva).Value = dgvEmpleados.Columns[i].HeaderText;
                    hoja.Cell(1, colActiva).Style.Font.Bold = true;
                    hoja.Cell(1, colActiva).Style.Fill.BackgroundColor = XLColor.FromArgb(22, 75, 121);
                    hoja.Cell(1, colActiva).Style.Font.FontColor = XLColor.White;
                    colActiva++;
                }

                int filaExcel = 2;
                foreach (DataGridViewRow row in dgvEmpleados.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        colActiva = 1;
                        for (int i = 0; i < dgvEmpleados.Columns.Count; i++)
                        {
                            if (dgvEmpleados.Columns[i].Name == "ColEditar" || dgvEmpleados.Columns[i].Name == "ColEliminar" || !dgvEmpleados.Columns[i].Visible) continue;

                            string valor = row.Cells[i].Value?.ToString() ?? "";
                            if (dgvEmpleados.Columns[i].Name == "Activo" && row.Cells[i].Value != DBNull.Value)
                                valor = Convert.ToBoolean(row.Cells[i].Value) ? "Activo" : "Inactivo";

                            hoja.Cell(filaExcel, colActiva).Value = valor;
                            colActiva++;
                        }
                        filaExcel++;
                    }
                }
                hoja.Columns().AdjustToContents();
                wb.SaveAs(ruta);
            }
        }

        private void ExportarPDF(string ruta)
        {
            using (FileStream stream = new FileStream(ruta, FileMode.Create))
            {
                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                iTextSharp.text.Font titleFont = FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD);
                Paragraph title = new Paragraph("Reporte de Empleados\n\n", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);

                int columnasDatos = 0;
                foreach (DataGridViewColumn column in dgvEmpleados.Columns)
                {
                    if (column.Name != "ColEditar" && column.Name != "ColEliminar" && column.Visible)
                        columnasDatos++;
                }

                PdfPTable pdfTable = new PdfPTable(columnasDatos);
                pdfTable.WidthPercentage = 100;

                foreach (DataGridViewColumn column in dgvEmpleados.Columns)
                {
                    if (column.Name == "ColEditar" || column.Name == "ColEliminar" || !column.Visible) continue;

                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                    cell.BackgroundColor = new BaseColor(22, 75, 121);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    pdfTable.AddCell(cell);
                }

                foreach (DataGridViewRow row in dgvEmpleados.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (dgvEmpleados.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvEmpleados.Columns[cell.ColumnIndex].Name == "ColEliminar" || !dgvEmpleados.Columns[cell.ColumnIndex].Visible) continue;

                            string valor = cell.Value?.ToString() ?? "";
                            if (dgvEmpleados.Columns[cell.ColumnIndex].Name == "Activo" && cell.Value != DBNull.Value)
                                valor = Convert.ToBoolean(cell.Value) ? "Activo" : "Inactivo";

                            PdfPCell pCell = new PdfPCell(new Phrase(valor, FontFactory.GetFont("Arial", 8)));
                            pCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            pdfTable.AddCell(pCell);
                        }
                    }
                }
                pdfDoc.Add(pdfTable);
                pdfDoc.Close();
            }
        }

        private void BUltimo_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.RowCount > 0)
            {
                indice = dgvEmpleados.Rows.Count - 1;
                dgvEmpleados.CurrentCell = dgvEmpleados.Rows[indice].Cells[dgvEmpleados.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BSiguiente_Click(object sender, EventArgs e)
        {
            if (indice < dgvEmpleados.RowCount - 1)
            {
                indice++;
                dgvEmpleados.CurrentCell = dgvEmpleados.Rows[indice].Cells[dgvEmpleados.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BAnterior_Click(object sender, EventArgs e)
        {
            if (indice > 0)
            {
                indice--;
                dgvEmpleados.CurrentCell = dgvEmpleados.Rows[indice].Cells[dgvEmpleados.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BPrimero_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.Rows.Count > 0)
            {
                indice = 0;
                dgvEmpleados.CurrentCell = dgvEmpleados.Rows[indice].Cells[dgvEmpleados.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void ExportarCSV(string ruta)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewColumn column in dgvEmpleados.Columns)
            {
                if (column.Name == "ColEditar" || column.Name == "ColEliminar" || !column.Visible) continue;
                sb.Append(column.HeaderText + ",");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvEmpleados.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (dgvEmpleados.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvEmpleados.Columns[cell.ColumnIndex].Name == "ColEliminar" || !dgvEmpleados.Columns[cell.ColumnIndex].Visible) continue;

                        string valor = cell.Value?.ToString().Replace(",", " ") ?? "";
                        if (dgvEmpleados.Columns[cell.ColumnIndex].Name == "Activo" && cell.Value != DBNull.Value)
                            valor = Convert.ToBoolean(cell.Value) ? "Activo" : "Inactivo";

                        sb.Append(valor + ",");
                    }
                    sb.AppendLine();
                }
            }
            File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8);
        }
    }
}