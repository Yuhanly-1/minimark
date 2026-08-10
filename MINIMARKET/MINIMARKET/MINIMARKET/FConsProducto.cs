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
    public partial class FConsProducto : Form
    {
        private int rowToPrint = 0;
        public int vtieneparametro = 0, indice = 0;

        public FConsProducto()
        {
            InitializeComponent();
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

            if (dgvProductos.Columns[e.ColumnIndex].Name == "ColEditar")
            {
                try
                {
                    FMantProducto frm = new FMantProducto();
                    frm.accion = "EDITAR";

                    // Validamos los nulos para evitar errores
                    frm.idProducto = fila.Cells["ProductoID"].Value != DBNull.Value ? Convert.ToInt32(fila.Cells["ProductoID"].Value) : 0;
                    frm.codigoBarra = fila.Cells["CodigoBarra"].Value?.ToString() ?? "";
                    frm.nombre = fila.Cells["NombreProducto"].Value?.ToString() ?? "";

                    // SOLUCIÓN: Asignamos 0 por defecto porque no queremos cambiar la base de datos
                    frm.categoriaId = 0;

                    frm.precioCompra = fila.Cells["PrecioCompra"].Value != DBNull.Value ? Convert.ToDecimal(fila.Cells["PrecioCompra"].Value) : 0;
                    frm.precioVenta = fila.Cells["PrecioVenta"].Value != DBNull.Value ? Convert.ToDecimal(fila.Cells["PrecioVenta"].Value) : 0;
                    frm.stock = fila.Cells["Stock"].Value != DBNull.Value ? Convert.ToInt32(fila.Cells["Stock"].Value) : 0;
                    frm.stockMinimo = fila.Cells["StockMinimo"].Value != DBNull.Value ? Convert.ToInt32(fila.Cells["StockMinimo"].Value) : 0;
                    frm.pagaITBIS = fila.Cells["PagaITBIS"].Value != DBNull.Value ? Convert.ToBoolean(fila.Cells["PagaITBIS"].Value) : false;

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

            if (dgvProductos.Columns[e.ColumnIndex].Name == "ColEliminar")
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea eliminar DEFINITIVAMENTE este producto?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resultado == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(fila.Cells["ProductoID"].Value);
                    string mensaje = CNProducto.Eliminar(id);
                    MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
        }

        private void FConsProducto_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 75, 121);
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            dgvProductos.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvProductos.BackgroundColor = Color.WhiteSmoke;
            dgvProductos.BorderStyle = BorderStyle.None;
            dgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;

            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (!dgvProductos.Columns.Contains("ColEditar"))
            {
                DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn();
                colEditar.Name = "ColEditar";
                colEditar.HeaderText = "Modificar";
                colEditar.Text = "✏️ Editar";
                colEditar.UseColumnTextForButtonValue = true;
                colEditar.FlatStyle = FlatStyle.Flat;
                dgvProductos.Columns.Add(colEditar);
            }

            if (!dgvProductos.Columns.Contains("ColEliminar"))
            {
                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
                colEliminar.Name = "ColEliminar";
                colEliminar.HeaderText = "Eliminar";
                colEliminar.Text = "❌ Eliminar";
                colEliminar.UseColumnTextForButtonValue = true;
                colEliminar.FlatStyle = FlatStyle.Flat;
                dgvProductos.Columns.Add(colEliminar);
            }
        }

        public void CargarDatos()
        {
            try
            {
                CNProducto objNegocio = new CNProducto();
                dgvProductos.DataSource = objNegocio.ObtenerProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FMantProducto frm = new FMantProducto();
            frm.accion = "NUEVO";

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvProductos.DataSource != null)
            {
                DataTable dt = (DataTable)dgvProductos.DataSource;

                dt.DefaultView.RowFilter = string.Format(
                    "NombreProducto LIKE '%{0}%' OR CodigoBarra LIKE '%{0}%'",
                    txtBuscar.Text.Trim()
                );
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvProductos.Rows.Count == 0) return;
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
            foreach (DataGridViewColumn col in dgvProductos.Columns)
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

            while (rowToPrint < dgvProductos.Rows.Count)
            {
                DataGridViewRow row = dgvProductos.Rows[rowToPrint];
                if (!row.IsNewRow)
                {
                    if (y + cellHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    colIndexImpresion = 0;
                    foreach (DataGridViewColumn col in dgvProductos.Columns)
                    {
                        if (col.Name == "ColEditar" || col.Name == "ColEliminar" || !col.Visible) continue;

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
            if (dgvProductos.Rows.Count == 0) return;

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

                for (int i = 0; i < dgvProductos.Columns.Count; i++)
                {
                    if (dgvProductos.Columns[i].Name == "ColEditar" || dgvProductos.Columns[i].Name == "ColEliminar" || !dgvProductos.Columns[i].Visible) continue;

                    hoja.Cell(1, colActiva).Value = dgvProductos.Columns[i].HeaderText;
                    hoja.Cell(1, colActiva).Style.Font.Bold = true;
                    hoja.Cell(1, colActiva).Style.Fill.BackgroundColor = XLColor.FromArgb(22, 75, 121);
                    hoja.Cell(1, colActiva).Style.Font.FontColor = XLColor.White;
                    colActiva++;
                }

                int filaExcel = 2;
                foreach (DataGridViewRow row in dgvProductos.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        colActiva = 1;
                        for (int i = 0; i < dgvProductos.Columns.Count; i++)
                        {
                            if (dgvProductos.Columns[i].Name == "ColEditar" || dgvProductos.Columns[i].Name == "ColEliminar" || !dgvProductos.Columns[i].Visible) continue;

                            string valor = row.Cells[i].Value?.ToString() ?? "";
                            if (dgvProductos.Columns[i].Name == "PagaITBIS" && row.Cells[i].Value != DBNull.Value)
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
                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                iTextSharp.text.Font titleFont = FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD);
                Paragraph title = new Paragraph("Reporte de Productos\n\n", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);

                int columnasDatos = 0;
                foreach (DataGridViewColumn column in dgvProductos.Columns)
                {
                    if (column.Name != "ColEditar" && column.Name != "ColEliminar" && column.Visible)
                        columnasDatos++;
                }

                PdfPTable pdfTable = new PdfPTable(columnasDatos);
                pdfTable.WidthPercentage = 100;

                foreach (DataGridViewColumn column in dgvProductos.Columns)
                {
                    if (column.Name == "ColEditar" || column.Name == "ColEliminar" || !column.Visible) continue;

                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                    cell.BackgroundColor = new BaseColor(22, 75, 121);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    pdfTable.AddCell(cell);
                }

                foreach (DataGridViewRow row in dgvProductos.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (dgvProductos.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvProductos.Columns[cell.ColumnIndex].Name == "ColEliminar" || !dgvProductos.Columns[cell.ColumnIndex].Visible) continue;

                            string valor = cell.Value?.ToString() ?? "";
                            if (dgvProductos.Columns[cell.ColumnIndex].Name == "PagaITBIS" && cell.Value != DBNull.Value)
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
            if (dgvProductos.RowCount > 0)
            {
                indice = dgvProductos.Rows.Count - 1;
                dgvProductos.CurrentCell = dgvProductos.Rows[indice].Cells[dgvProductos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BSiguiente_Click(object sender, EventArgs e)
        {
            if (indice < dgvProductos.RowCount - 1)
            {
                indice++;
                dgvProductos.CurrentCell = dgvProductos.Rows[indice].Cells[dgvProductos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BAnterior_Click(object sender, EventArgs e)
        {
            if (indice > 0)
            {
                indice--;
                dgvProductos.CurrentCell = dgvProductos.Rows[indice].Cells[dgvProductos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BPrimero_Click(object sender, EventArgs e)
        {
            if (dgvProductos.Rows.Count > 0)
            {
                indice = 0;
                dgvProductos.CurrentCell = dgvProductos.Rows[indice].Cells[dgvProductos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void ExportarCSV(string ruta)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewColumn column in dgvProductos.Columns)
            {
                if (column.Name == "ColEditar" || column.Name == "ColEliminar" || !column.Visible) continue;
                sb.Append(column.HeaderText + ",");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (dgvProductos.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvProductos.Columns[cell.ColumnIndex].Name == "ColEliminar" || !dgvProductos.Columns[cell.ColumnIndex].Visible) continue;

                        string valor = cell.Value?.ToString().Replace(",", " ") ?? "";
                        if (dgvProductos.Columns[cell.ColumnIndex].Name == "PagaITBIS" && cell.Value != DBNull.Value)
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