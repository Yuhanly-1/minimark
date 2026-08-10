using CapaNegocio;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Printing;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace MINIMARKET
{
    public partial class FConsVenta : Form
    {
        public int vtieneparametro = 0, indice = 0;
        private int rowToPrint = 0;

        public FConsVenta()
        {
            InitializeComponent();
        }

        private void FConsVenta_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgvVentas.EnableHeadersVisualStyles = false;
            dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 75, 121);
            dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvVentas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            dgvVentas.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvVentas.BackgroundColor = Color.WhiteSmoke;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.MultiSelect = false;
            dgvVentas.ReadOnly = true;
            dgvVentas.AllowUserToAddRows = false;

            dgvVentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (!dgvVentas.Columns.Contains("ColVer"))
            {
                DataGridViewButtonColumn colVer = new DataGridViewButtonColumn();
                colVer.Name = "ColVer";
                colVer.HeaderText = "Detalles";
                colVer.Text = "👁️ Ver";
                colVer.UseColumnTextForButtonValue = true;
                colVer.FlatStyle = FlatStyle.Flat;
                dgvVentas.Columns.Add(colVer);
            }

            if (!dgvVentas.Columns.Contains("ColAnular"))
            {
                DataGridViewButtonColumn colAnular = new DataGridViewButtonColumn();
                colAnular.Name = "ColAnular";
                colAnular.HeaderText = "Anular";
                colAnular.Text = "🚫 Anular";
                colAnular.UseColumnTextForButtonValue = true;
                colAnular.FlatStyle = FlatStyle.Flat;
                dgvVentas.Columns.Add(colAnular);
            }
        }

        public void CargarDatos()
        {
            try
            {
                CNVenta objNegocio = new CNVenta();
                dgvVentas.DataSource = objNegocio.ObtenerVentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FMantVenta frm = new FMantVenta();
            frm.accion = "NUEVO";
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvVentas.DataSource != null)
            {
                DataTable dt = (DataTable)dgvVentas.DataSource;
                dt.DefaultView.RowFilter = string.Format(
                    "TipoFactura LIKE '%{0}%' OR Estado LIKE '%{0}%' OR CONVERT(VentaID, System.String) LIKE '%{0}%'",
                    txtBuscar.Text.Trim()
                );
            }
        }

        private void dgvVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvVentas.Rows[e.RowIndex];

            if (dgvVentas.Columns[e.ColumnIndex].Name == "ColVer")
            {
                try
                {
                    FMantVenta frm = new FMantVenta();
                    frm.accion = "VER"; 

                    frm.idVenta = Convert.ToInt32(fila.Cells["VentaID"].Value);

                    if (dgvVentas.Columns.Contains("UsuarioID") && fila.Cells["UsuarioID"].Value != DBNull.Value)
                    {
                        frm.idUsuario = Convert.ToInt32(fila.Cells["UsuarioID"].Value);
                    }

                    if (dgvVentas.Columns.Contains("ID_Empleado") && fila.Cells["ID_Empleado"].Value != DBNull.Value)
                    {
                        frm.idEmpleado = Convert.ToInt32(fila.Cells["ID_Empleado"].Value);
                    }

                    frm.fechaVenta = Convert.ToDateTime(fila.Cells["FechaVenta"].Value);
                    frm.tipoFactura = fila.Cells["TipoFactura"].Value.ToString();
                    frm.condicionDias = Convert.ToInt32(fila.Cells["CondicionDias"].Value);
                    frm.estado = fila.Cells["Estado"].Value.ToString();

                    if (dgvVentas.Columns.Contains("Observacion"))
                    {
                        frm.observacion = fila.Cells["Observacion"].Value?.ToString();
                    }

                    frm.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer los detalles de la venta. Verifica que las columnas existan en la base de datos.\n\nDetalle técnico: " + ex.Message, "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            if (dgvVentas.Columns[e.ColumnIndex].Name == "ColAnular")
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea ANULAR esta venta?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultado == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(fila.Cells["VentaID"].Value);
                    string mensaje = CNVenta.Anular(id);
                    MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvVentas.Rows.Count == 0) return;
            rowToPrint = 0;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            System.Drawing.Font fontTitulo = new System.Drawing.Font("Arial", 16, FontStyle.Bold);
            System.Drawing.Font fontCabecera = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
            System.Drawing.Font fontCuerpo = new System.Drawing.Font("Arial", 9, FontStyle.Regular);
            Brush brushTexto = Brushes.Black;
            Pen penLinea = new Pen(Color.Gray, 1);

            int x = e.MarginBounds.Left - 20;
            int y = e.MarginBounds.Top;
            int cellHeight = 25;
            // Anchos ajustados para que quepan en la hoja
            int[] colWidths = { 40, 100, 200, 80, 80, 80, 60, 60, 60 };

            e.Graphics.DrawString("REPORTE DE PRODUCTOS", fontTitulo, brushTexto, x, y);
            y += 40;
            e.Graphics.DrawString("Generado: " + DateTime.Now.ToShortDateString(), fontCuerpo, brushTexto, x, y);
            y += 30;

            int colIndexImpresion = 0;
            foreach (DataGridViewColumn col in dgvVentas.Columns)
            {
                if (col.Name == "ColEditar" || col.Name == "ColEliminar") continue;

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

            while (rowToPrint < dgvVentas.Rows.Count)
            {
                DataGridViewRow row = dgvVentas.Rows[rowToPrint];
                if (!row.IsNewRow)
                {
                    if (y + cellHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    colIndexImpresion = 0;
                    foreach (DataGridViewColumn col in dgvVentas.Columns)
                    {
                        if (col.Name == "ColEditar" || col.Name == "ColEliminar") continue;

                        if (colIndexImpresion < colWidths.Length)
                        {
                            e.Graphics.DrawRectangle(penLinea, x, y, colWidths[colIndexImpresion], cellHeight);
                            string valor = row.Cells[col.Index].Value?.ToString() ?? "";

                            // Formatear el ITBIS para que diga Sí o No
                            if (col.Name == "PagaITBIS" && row.Cells[col.Index].Value != DBNull.Value)
                                valor = Convert.ToBoolean(row.Cells[col.Index].Value) ? "Sí" : "No";

                            // Acortar nombres largos
                            if (valor.Length > 25) valor = valor.Substring(0, 22) + "...";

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
            if (dgvVentas.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf|CSV (*.csv)|*.csv";
            sfd.FileName = "Reporte_Productos_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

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
                var hoja = wb.Worksheets.Add("Productos");
                int colActiva = 1;

                for (int i = 0; i < dgvVentas.Columns.Count; i++)
                {
                    if (dgvVentas.Columns[i].Name == "ColEditar" || dgvVentas.Columns[i].Name == "ColEliminar") continue;

                    hoja.Cell(1, colActiva).Value = dgvVentas.Columns[i].HeaderText;
                    hoja.Cell(1, colActiva).Style.Font.Bold = true;
                    hoja.Cell(1, colActiva).Style.Fill.BackgroundColor = XLColor.FromArgb(22, 75, 121);
                    hoja.Cell(1, colActiva).Style.Font.FontColor = XLColor.White;
                    colActiva++;
                }

                int filaExcel = 2;
                foreach (DataGridViewRow row in dgvVentas.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        colActiva = 1;
                        for (int i = 0; i < dgvVentas.Columns.Count; i++)
                        {
                            if (dgvVentas.Columns[i].Name == "ColEditar" || dgvVentas.Columns[i].Name == "ColEliminar") continue;

                            string valor = row.Cells[i].Value?.ToString() ?? "";
                            if (dgvVentas.Columns[i].Name == "PagaITBIS" && row.Cells[i].Value != DBNull.Value)
                                valor = Convert.ToBoolean(row.Cells[i].Value) ? "Sí" : "No";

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
                // Usamos PageSize.A4.Rotate() (Horizontal) porque la tabla productos tiene muchas columnas
                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                iTextSharp.text.Font titleFont = FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD);
                Paragraph title = new Paragraph("Reporte de Productos\n\n", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);

                int columnasDatos = dgvVentas.Columns.Count - 2;
                PdfPTable pdfTable = new PdfPTable(columnasDatos);
                pdfTable.WidthPercentage = 100;

                foreach (DataGridViewColumn column in dgvVentas.Columns)
                {
                    if (column.Name == "ColEditar" || column.Name == "ColEliminar") continue;

                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                    cell.BackgroundColor = new BaseColor(22, 75, 121);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    pdfTable.AddCell(cell);
                }

                foreach (DataGridViewRow row in dgvVentas.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (dgvVentas.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvVentas.Columns[cell.ColumnIndex].Name == "ColEliminar") continue;

                            string valor = cell.Value?.ToString() ?? "";
                            if (dgvVentas.Columns[cell.ColumnIndex].Name == "PagaITBIS" && cell.Value != DBNull.Value)
                                valor = Convert.ToBoolean(cell.Value) ? "Sí" : "No";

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
            if (dgvVentas.RowCount > 0)
            {
                indice = dgvVentas.Rows.Count - 1;
                dgvVentas.CurrentCell = dgvVentas.Rows[indice].Cells[dgvVentas.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BSiguiente_Click(object sender, EventArgs e)
        {
            if (indice < dgvVentas.RowCount - 1)
            {
                indice++;
                dgvVentas.CurrentCell = dgvVentas.Rows[indice].Cells[dgvVentas.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BAnterior_Click(object sender, EventArgs e)
        {
            if (indice > 0)
            {
                indice--;
                dgvVentas.CurrentCell = dgvVentas.Rows[indice].Cells[dgvVentas.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BPrimero_Click(object sender, EventArgs e)
        {
            if (dgvVentas.Rows.Count > 0)
            {
                indice = 0;
                dgvVentas.CurrentCell = dgvVentas.Rows[indice].Cells[dgvVentas .FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void ExportarCSV(string ruta)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewColumn column in dgvVentas.Columns)
            {
                if (column.Name == "ColEditar" || column.Name == "ColEliminar") continue;
                sb.Append(column.HeaderText + ",");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvVentas.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (dgvVentas.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvVentas.Columns[cell.ColumnIndex].Name == "ColEliminar") continue;

                        string valor = cell.Value?.ToString().Replace(",", " ") ?? "";
                        if (dgvVentas.Columns[cell.ColumnIndex].Name == "PagaITBIS" && cell.Value != DBNull.Value)
                            valor = Convert.ToBoolean(cell.Value) ? "Sí" : "No";

                        sb.Append(valor + ",");
                    }
                    sb.AppendLine();
                }
            }
            File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8);
        }
    }
}