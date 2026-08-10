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
    public partial class FConsDepartamento : Form
    {
        private int rowToPrint = 0;
        public int vtieneparametro = 0, indice = 0;

        public FConsDepartamento()
        {
            InitializeComponent();
        }

        private void FConsDepartamento_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarDatos();
        }
        private void ConfigurarGrid()
        {
            dgvDepartamentos.EnableHeadersVisualStyles = false;
            dgvDepartamentos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 75, 121);
            dgvDepartamentos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDepartamentos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            dgvDepartamentos.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvDepartamentos.BackgroundColor = Color.WhiteSmoke;
            dgvDepartamentos.BorderStyle = BorderStyle.None;
            dgvDepartamentos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvDepartamentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDepartamentos.MultiSelect = false;
            dgvDepartamentos.ReadOnly = true;
            dgvDepartamentos.AllowUserToAddRows = false;

            // Diseño Responsivo
            dgvDepartamentos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDepartamentos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Agregar columna EDITAR
            if (!dgvDepartamentos.Columns.Contains("ColEditar"))
            {
                DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn();
                colEditar.Name = "ColEditar";
                colEditar.HeaderText = "Modificar";
                colEditar.Text = "✏️ Editar";
                colEditar.UseColumnTextForButtonValue = true;
                colEditar.FlatStyle = FlatStyle.Flat;
                dgvDepartamentos.Columns.Add(colEditar);
            }

            // Agregar columna ELIMINAR
            if (!dgvDepartamentos.Columns.Contains("ColEliminar"))
            {
                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
                colEliminar.Name = "ColEliminar";
                colEliminar.HeaderText = "Inactivar";
                colEliminar.Text = "❌ Eliminar";
                colEliminar.UseColumnTextForButtonValue = true;
                colEliminar.FlatStyle = FlatStyle.Flat;
                dgvDepartamentos.Columns.Add(colEliminar);
            }
        }

        public void CargarDatos()
        {
            try
            {
                CNDepartamento objNegocio = new CNDepartamento();
                dgvDepartamentos.DataSource = objNegocio.ObtenerDepartamentos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FMantDepartamento frm = new FMantDepartamento();
            frm.accion = "NUEVO";

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvDepartamentos.DataSource != null)
            {
                DataTable dt = (DataTable)dgvDepartamentos.DataSource;
                dt.DefaultView.RowFilter = string.Format(
                    "NombreDepartamento LIKE '%{0}%' OR CONVERT(DepartamentoID, System.String) LIKE '%{0}%'",
                    txtBuscar.Text.Trim()
                );
            }
        }

        private void dgvDepartamentos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvDepartamentos.Rows[e.RowIndex];

            if (dgvDepartamentos.Columns[e.ColumnIndex].Name == "ColEditar")
            {
                FMantDepartamento frm = new FMantDepartamento();
                frm.accion = "EDITAR";

                frm.idDepartamento = Convert.ToInt32(fila.Cells["DepartamentoID"].Value);
                frm.nombreDepartamento = fila.Cells["NombreDepartamento"].Value.ToString();
                frm.estado = Convert.ToBoolean(fila.Cells["Estado"].Value);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarDatos();
                }
            }

            if (dgvDepartamentos.Columns[e.ColumnIndex].Name == "ColEliminar")
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea eliminar o inactivar este departamento?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(fila.Cells["DepartamentoID"].Value);
                    string mensaje = CNDepartamento.Eliminar(id);
                    MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvDepartamentos.Rows.Count == 0) return;
            rowToPrint = 0;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            System.Drawing.Font fontTitulo = new System.Drawing.Font("Arial", 16, FontStyle.Bold);
            System.Drawing.Font fontCabecera = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
            System.Drawing.Font fontCuerpo = new System.Drawing.Font("Arial", 10, FontStyle.Regular);
            Brush brushTexto = Brushes.Black;
            Pen penLinea = new Pen(Color.Gray, 1);

            int x = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;
            int cellHeight = 25;
            int[] colWidths = { 80, 250, 100 };

            e.Graphics.DrawString("REPORTE DE DEPARTAMENTOS", fontTitulo, brushTexto, x, y);
            y += 40;
            e.Graphics.DrawString("Generado: " + DateTime.Now.ToShortDateString(), fontCuerpo, brushTexto, x, y);
            y += 30;

            int colIndexImpresion = 0;
            foreach (DataGridViewColumn col in dgvDepartamentos.Columns)
            {
                if (col.Name == "ColEditar" || col.Name == "ColEliminar") continue;

                if (colIndexImpresion < colWidths.Length)
                {
                    e.Graphics.DrawRectangle(penLinea, x, y, colWidths[colIndexImpresion], cellHeight);
                    e.Graphics.DrawString(col.HeaderText, fontCabecera, brushTexto, x + 5, y + 5);
                    x += colWidths[colIndexImpresion];
                    colIndexImpresion++;
                }
            }

            x = e.MarginBounds.Left;
            y += cellHeight;

            while (rowToPrint < dgvDepartamentos.Rows.Count)
            {
                DataGridViewRow row = dgvDepartamentos.Rows[rowToPrint];
                if (!row.IsNewRow)
                {
                    if (y + cellHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    colIndexImpresion = 0;
                    foreach (DataGridViewColumn col in dgvDepartamentos.Columns)
                    {
                        if (col.Name == "ColEditar" || col.Name == "ColEliminar") continue;

                        if (colIndexImpresion < colWidths.Length)
                        {
                            e.Graphics.DrawRectangle(penLinea, x, y, colWidths[colIndexImpresion], cellHeight);
                            string valor = row.Cells[col.Index].Value?.ToString() ?? "";

                            if (col.Name == "Estado" && row.Cells[col.Index].Value != DBNull.Value)
                                valor = Convert.ToBoolean(row.Cells[col.Index].Value) ? "Activo" : "Inactivo";

                            e.Graphics.DrawString(valor, fontCuerpo, brushTexto, x + 5, y + 5);
                            x += colWidths[colIndexImpresion];
                            colIndexImpresion++;
                        }
                    }

                    x = e.MarginBounds.Left;
                    y += cellHeight;
                }
                rowToPrint++;
            }
            e.HasMorePages = false;
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvDepartamentos.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf|CSV (*.csv)|*.csv";
            sfd.FileName = "Reporte_Departamentos_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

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
                var hoja = wb.Worksheets.Add("Departamentos");
                int colActiva = 1;

                for (int i = 0; i < dgvDepartamentos.Columns.Count; i++)
                {
                    if (dgvDepartamentos.Columns[i].Name == "ColEditar" || dgvDepartamentos.Columns[i].Name == "ColEliminar") continue;

                    hoja.Cell(1, colActiva).Value = dgvDepartamentos.Columns[i].HeaderText;
                    hoja.Cell(1, colActiva).Style.Font.Bold = true;
                    hoja.Cell(1, colActiva).Style.Fill.BackgroundColor = XLColor.FromArgb(22, 75, 121);
                    hoja.Cell(1, colActiva).Style.Font.FontColor = XLColor.White;
                    colActiva++;
                }

                int filaExcel = 2;
                foreach (DataGridViewRow row in dgvDepartamentos.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        colActiva = 1;
                        for (int i = 0; i < dgvDepartamentos.Columns.Count; i++)
                        {
                            if (dgvDepartamentos.Columns[i].Name == "ColEditar" || dgvDepartamentos.Columns[i].Name == "ColEliminar") continue;

                            string valor = row.Cells[i].Value?.ToString() ?? "";
                            if (dgvDepartamentos.Columns[i].Name == "Estado" && row.Cells[i].Value != DBNull.Value)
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
                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                iTextSharp.text.Font titleFont = FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD);
                Paragraph title = new Paragraph("Reporte de Departamentos\n\n", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);

                int columnasDatos = dgvDepartamentos.Columns.Count - 2;
                PdfPTable pdfTable = new PdfPTable(columnasDatos);
                pdfTable.WidthPercentage = 100;

                foreach (DataGridViewColumn column in dgvDepartamentos.Columns)
                {
                    if (column.Name == "ColEditar" || column.Name == "ColEliminar") continue;

                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                    cell.BackgroundColor = new BaseColor(22, 75, 121);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    pdfTable.AddCell(cell);
                }

                foreach (DataGridViewRow row in dgvDepartamentos.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (dgvDepartamentos.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvDepartamentos.Columns[cell.ColumnIndex].Name == "ColEliminar") continue;

                            string valor = cell.Value?.ToString() ?? "";
                            if (dgvDepartamentos.Columns[cell.ColumnIndex].Name == "Estado" && cell.Value != DBNull.Value)
                                valor = Convert.ToBoolean(cell.Value) ? "Activo" : "Inactivo";

                            PdfPCell pCell = new PdfPCell(new Phrase(valor, FontFactory.GetFont("Arial", 9)));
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
            if (dgvDepartamentos.RowCount > 0)
            {
                indice = dgvDepartamentos.Rows.Count - 1;
                dgvDepartamentos.CurrentCell = dgvDepartamentos.Rows[indice].Cells[dgvDepartamentos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BSiguiente_Click(object sender, EventArgs e)
        {
            if (indice < dgvDepartamentos.RowCount - 1)
            {
                indice++;
                dgvDepartamentos.CurrentCell = dgvDepartamentos.Rows[indice].Cells[dgvDepartamentos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BAnterior_Click(object sender, EventArgs e)
        {
            if (indice > 0)
            {
                indice--;
                dgvDepartamentos.CurrentCell = dgvDepartamentos.Rows[indice].Cells[dgvDepartamentos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BPrimero_Click(object sender, EventArgs e)
        {
            if (dgvDepartamentos.Rows.Count > 0)
            {
                indice = 0;
                dgvDepartamentos.CurrentCell = dgvDepartamentos.Rows[indice].Cells[dgvDepartamentos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void ExportarCSV(string ruta)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewColumn column in dgvDepartamentos.Columns)
            {
                if (column.Name == "ColEditar" || column.Name == "ColEliminar") continue;
                sb.Append(column.HeaderText + ",");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvDepartamentos.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (dgvDepartamentos.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvDepartamentos.Columns[cell.ColumnIndex].Name == "ColEliminar") continue;

                        string valor = cell.Value?.ToString().Replace(",", " ") ?? "";
                        if (dgvDepartamentos.Columns[cell.ColumnIndex].Name == "Estado" && cell.Value != DBNull.Value)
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