using CapaNegocio;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MINIMARKET
{
    public partial class FConsEmpresa : Form
    {
        private int rowToPrint = 0;
        public int vtieneparametro = 0, indice = 0;
        public FConsEmpresa()
        {
            InitializeComponent();
        }

        private void FConsEmpresa_Load(object sender, EventArgs e)
        {

            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgvEmpresas.EnableHeadersVisualStyles = false;
            dgvEmpresas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 75, 121);
            dgvEmpresas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEmpresas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            dgvEmpresas.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvEmpresas.BackgroundColor = Color.WhiteSmoke;
            dgvEmpresas.BorderStyle = BorderStyle.None;
            dgvEmpresas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvEmpresas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpresas.MultiSelect = false;
            dgvEmpresas.ReadOnly = true;
            dgvEmpresas.AllowUserToAddRows = false;

            dgvEmpresas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmpresas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (!dgvEmpresas.Columns.Contains("ColEditar"))
            {
                DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn();
                colEditar.Name = "ColEditar";
                colEditar.HeaderText = "Modificar";
                colEditar.Text = "✏️ Editar";
                colEditar.UseColumnTextForButtonValue = true;
                colEditar.FlatStyle = FlatStyle.Flat;
                dgvEmpresas.Columns.Add(colEditar);
            }

            if (!dgvEmpresas.Columns.Contains("ColEliminar"))
            {
                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
                colEliminar.Name = "ColEliminar";
                colEliminar.HeaderText = "Eliminar";
                colEliminar.Text = "❌ Eliminar";
                colEliminar.UseColumnTextForButtonValue = true;
                colEliminar.FlatStyle = FlatStyle.Flat;
                dgvEmpresas.Columns.Add(colEliminar);
            }
        }

        public void CargarDatos()
        {
            try
            {
                CNEmpresa objNegocio = new CNEmpresa();
                dgvEmpresas.DataSource = objNegocio.ObtenerEmpresa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FMantEmpresa frm = new FMantEmpresa();
            frm.accion = "NUEVO";

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvEmpresas.DataSource != null)
            {
                DataTable dt = (DataTable)dgvEmpresas.DataSource;
                // Busca por RNC o por Nombre de la Empresa
                dt.DefaultView.RowFilter = string.Format(
                    "NombreEmpresa LIKE '%{0}%' OR RNC LIKE '%{0}%'",
                    txtBuscar.Text.Trim()
                );
            }
        }

        private void dgvEmpresas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvEmpresas.Rows[e.RowIndex];

            if (dgvEmpresas.Columns[e.ColumnIndex].Name == "ColEditar")
            {
                FMantEmpresa frm = new FMantEmpresa();
                frm.accion = "EDITAR";

                frm.idEmpresa = Convert.ToInt32(fila.Cells["EmpresaID"].Value);
                frm.rnc = fila.Cells["RNC"].Value.ToString();
                frm.nombre = fila.Cells["NombreEmpresa"].Value.ToString();
                frm.telefono = fila.Cells["Telefono"].Value?.ToString();
                frm.direccion = fila.Cells["Direccion"].Value?.ToString();
                frm.email = fila.Cells["Email"].Value?.ToString();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarDatos();
                }
            }

            if (dgvEmpresas.Columns[e.ColumnIndex].Name == "ColEliminar")
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea eliminar DEFINITIVAMENTE esta empresa?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resultado == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(fila.Cells["EmpresaID"].Value);
                    string mensaje = CNEmpresa.Eliminar(id);
                    MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvEmpresas.Rows.Count == 0) return;
            rowToPrint = 0;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            System.Drawing.Font fontTitulo = new System.Drawing.Font("Arial", 16, FontStyle.Bold);
            System.Drawing.Font fontCabecera = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
            System.Drawing.Font fontCuerpo = new System.Drawing.Font("Arial", 9, FontStyle.Regular);
            Brush brushTexto = Brushes.Black;
            Pen penLinea = new Pen(Color.Gray, 1);

            int x = e.MarginBounds.Left - 20;
            int y = e.MarginBounds.Top;
            int cellHeight = 25;
            // Anchos ajustados: ID, RNC, Nombre, Telefono, Direccion, Email
            int[] colWidths = { 40, 100, 180, 90, 150, 140 };

            e.Graphics.DrawString("REPORTE DE EMPRESAS", fontTitulo, brushTexto, x, y);
            y += 40;
            e.Graphics.DrawString("Generado: " + DateTime.Now.ToShortDateString(), fontCuerpo, brushTexto, x, y);
            y += 30;

            int colIndexImpresion = 0;
            foreach (DataGridViewColumn col in dgvEmpresas.Columns)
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

            while (rowToPrint < dgvEmpresas.Rows.Count)
            {
                DataGridViewRow row = dgvEmpresas.Rows[rowToPrint];
                if (!row.IsNewRow)
                {
                    if (y + cellHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    colIndexImpresion = 0;
                    foreach (DataGridViewColumn col in dgvEmpresas.Columns)
                    {
                        if (col.Name == "ColEditar" || col.Name == "ColEliminar") continue;

                        if (colIndexImpresion < colWidths.Length)
                        {
                            e.Graphics.DrawRectangle(penLinea, x, y, colWidths[colIndexImpresion], cellHeight);
                            string valor = row.Cells[col.Index].Value?.ToString() ?? "";

                            // Acortar textos muy largos para impresión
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
            if (dgvEmpresas.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf|CSV (*.csv)|*.csv";
            sfd.FileName = "Reporte_Empresas_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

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
                var hoja = wb.Worksheets.Add("Empresas");
                int colActiva = 1;

                for (int i = 0; i < dgvEmpresas.Columns.Count; i++)
                {
                    if (dgvEmpresas.Columns[i].Name == "ColEditar" || dgvEmpresas.Columns[i].Name == "ColEliminar") continue;

                    hoja.Cell(1, colActiva).Value = dgvEmpresas.Columns[i].HeaderText;
                    hoja.Cell(1, colActiva).Style.Font.Bold = true;
                    hoja.Cell(1, colActiva).Style.Fill.BackgroundColor = XLColor.FromArgb(22, 75, 121);
                    hoja.Cell(1, colActiva).Style.Font.FontColor = XLColor.White;
                    colActiva++;
                }

                int filaExcel = 2;
                foreach (DataGridViewRow row in dgvEmpresas.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        colActiva = 1;
                        for (int i = 0; i < dgvEmpresas.Columns.Count; i++)
                        {
                            if (dgvEmpresas.Columns[i].Name == "ColEditar" || dgvEmpresas.Columns[i].Name == "ColEliminar") continue;

                            string valor = row.Cells[i].Value?.ToString() ?? "";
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
                // Usamos PageSize.A4.Rotate() para que quepan todas las columnas (Horizontal)
                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                iTextSharp.text.Font titleFont = FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD);
                Paragraph title = new Paragraph("Reporte de Empresas\n\n", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);

                int columnasDatos = dgvEmpresas.Columns.Count - 2;
                PdfPTable pdfTable = new PdfPTable(columnasDatos);
                pdfTable.WidthPercentage = 100;

                foreach (DataGridViewColumn column in dgvEmpresas.Columns)
                {
                    if (column.Name == "ColEditar" || column.Name == "ColEliminar") continue;

                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                    cell.BackgroundColor = new BaseColor(22, 75, 121);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    pdfTable.AddCell(cell);
                }

                foreach (DataGridViewRow row in dgvEmpresas.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (dgvEmpresas.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvEmpresas.Columns[cell.ColumnIndex].Name == "ColEliminar") continue;

                            string valor = cell.Value?.ToString() ?? "";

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
            if (dgvEmpresas.RowCount > 0)
            {
                indice = dgvEmpresas.Rows.Count - 1;
                dgvEmpresas.CurrentCell = dgvEmpresas.Rows[indice].Cells[dgvEmpresas.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BSiguiente_Click(object sender, EventArgs e)
        {
            if (indice < dgvEmpresas.RowCount - 1)
            {
                indice++;
                dgvEmpresas.CurrentCell = dgvEmpresas.Rows[indice].Cells[dgvEmpresas.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BAnterior_Click(object sender, EventArgs e)
        {
            if (indice > 0)
            {
                indice--;
                dgvEmpresas.CurrentCell = dgvEmpresas.Rows[indice].Cells[dgvEmpresas.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BPrimero_Click(object sender, EventArgs e)
        {
            if (dgvEmpresas.Rows.Count > 0)
            {
                indice = 0;
                dgvEmpresas.CurrentCell = dgvEmpresas.Rows[indice].Cells[dgvEmpresas.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void ExportarCSV(string ruta)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewColumn column in dgvEmpresas.Columns)
            {
                if (column.Name == "ColEditar" || column.Name == "ColEliminar") continue;
                sb.Append(column.HeaderText + ",");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvEmpresas.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (dgvEmpresas.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvEmpresas.Columns[cell.ColumnIndex].Name == "ColEliminar") continue;

                        string valor = cell.Value?.ToString().Replace(",", " ") ?? "";
                        sb.Append(valor + ",");
                    }
                    sb.AppendLine();
                }
            }
            File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8);
        }
    }
}