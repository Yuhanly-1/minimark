using CapaNegocio;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Wordprocessing;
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
    public partial class FConsCargo : Form
    {
        private int rowToPrint = 0;
        public int vtieneparametro = 0, indice = 0;


        public FConsCargo()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {


        }

        private void FConsCargo_Load(object sender, EventArgs e)
        {
            vtieneparametro = 0;
            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgvCargos.EnableHeadersVisualStyles = false;
            dgvCargos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 75, 121);
            dgvCargos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCargos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            dgvCargos.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvCargos.BackgroundColor = Color.WhiteSmoke;
            dgvCargos.BorderStyle = BorderStyle.None;
            dgvCargos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvCargos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCargos.MultiSelect = false;
            dgvCargos.ReadOnly = true;
            dgvCargos.AllowUserToAddRows = false;

            // Diseño Responsivo
            dgvCargos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCargos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Agregar columna EDITAR
            if (!dgvCargos.Columns.Contains("ColEditar"))
            {
                DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn();
                colEditar.Name = "ColEditar";
                colEditar.HeaderText = "Modificar";
                colEditar.Text = "✏️ Editar";
                colEditar.UseColumnTextForButtonValue = true;
                colEditar.FlatStyle = FlatStyle.Flat;
                dgvCargos.Columns.Add(colEditar);
            }

            // Agregar columna ELIMINAR
            if (!dgvCargos.Columns.Contains("ColEliminar"))
            {
                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
                colEliminar.Name = "ColEliminar";
                colEliminar.HeaderText = "Inactivar";
                colEliminar.Text = "❌ Eliminar";
                colEliminar.UseColumnTextForButtonValue = true;
                colEliminar.FlatStyle = FlatStyle.Flat;
                dgvCargos.Columns.Add(colEliminar);
            }
        }

        public void CargarDatos()
        {
            try
            {
                CNCargo objNegocio = new CNCargo();
                dgvCargos.DataSource = objNegocio.ObtenerCargos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FMantCargo frm = new FMantCargo();
            frm.accion = "nuevo";

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {

            if (dgvCargos.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf|CSV (*.csv)|*.csv";
            sfd.FileName = "Reporte_Cargos_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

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
                var hoja = wb.Worksheets.Add("Cargos");
                int colActiva = 1;

                for (int i = 0; i < dgvCargos.Columns.Count; i++)
                {
                    if (dgvCargos.Columns[i].Name == "ColEditar" || dgvCargos.Columns[i].Name == "ColEliminar") continue;

                    hoja.Cell(1, colActiva).Value = dgvCargos.Columns[i].HeaderText;
                    hoja.Cell(1, colActiva).Style.Font.Bold = true;
                    hoja.Cell(1, colActiva).Style.Fill.BackgroundColor = XLColor.FromArgb(22, 75, 121);
                    hoja.Cell(1, colActiva).Style.Font.FontColor = XLColor.White;
                    colActiva++;
                }

                int filaExcel = 2;
                foreach (DataGridViewRow row in dgvCargos.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        colActiva = 1;
                        for (int i = 0; i < dgvCargos.Columns.Count; i++)
                        {
                            if (dgvCargos.Columns[i].Name == "ColEditar" || dgvCargos.Columns[i].Name == "ColEliminar") continue;

                            string valor = row.Cells[i].Value?.ToString() ?? "";
                            if (dgvCargos.Columns[i].Name == "Estado" && row.Cells[i].Value != DBNull.Value)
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
                Paragraph title = new Paragraph("Reporte de Cargos\n\n", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);

                int columnasDatos = dgvCargos.Columns.Count - 2;
                PdfPTable pdfTable = new PdfPTable(columnasDatos);
                pdfTable.WidthPercentage = 100;

                foreach (DataGridViewColumn column in dgvCargos.Columns)
                {
                    if (column.Name == "ColEditar" || column.Name == "ColEliminar") continue;

                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                    cell.BackgroundColor = new BaseColor(22, 75, 121);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    pdfTable.AddCell(cell);
                }

                foreach (DataGridViewRow row in dgvCargos.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (dgvCargos.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvCargos.Columns[cell.ColumnIndex].Name == "ColEliminar") continue;

                            string valor = cell.Value?.ToString() ?? "";
                            if (dgvCargos.Columns[cell.ColumnIndex].Name == "Estado" && cell.Value != DBNull.Value)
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

        private void ExportarCSV(string ruta)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewColumn column in dgvCargos.Columns)
            {
                if (column.Name == "ColEditar" || column.Name == "ColEliminar") continue;
                sb.Append(column.HeaderText + ",");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvCargos.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (dgvCargos.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvCargos.Columns[cell.ColumnIndex].Name == "ColEliminar") continue;

                        string valor = cell.Value?.ToString().Replace(",", " ") ?? "";
                        if (dgvCargos.Columns[cell.ColumnIndex].Name == "Estado" && cell.Value != DBNull.Value)
                            valor = Convert.ToBoolean(cell.Value) ? "Activo" : "Inactivo";

                        sb.Append(valor + ",");
                    }
                    sb.AppendLine();
                }
            }
            File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8);
        }
    

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvCargos.DataSource != null)
            {
                DataTable dt = (DataTable)dgvCargos.DataSource;
                dt.DefaultView.RowFilter = string.Format(
                    "NombreCargo LIKE '%{0}%' OR CONVERT(CargoID, System.String) LIKE '%{0}%'",
                    txtBuscar.Text.Trim()
                );
            }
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

            e.Graphics.DrawString("REPORTE DE CARGOS", fontTitulo, brushTexto, x, y);
            y += 40;
            e.Graphics.DrawString("Generado: " + DateTime.Now.ToShortDateString(), fontCuerpo, brushTexto, x, y);
            y += 30;

            int colIndexImpresion = 0;
            foreach (DataGridViewColumn col in dgvCargos.Columns)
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

            while (rowToPrint < dgvCargos.Rows.Count)
            {
                DataGridViewRow row = dgvCargos.Rows[rowToPrint];
                if (!row.IsNewRow)
                {
                    if (y + cellHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    colIndexImpresion = 0;
                    foreach (DataGridViewColumn col in dgvCargos.Columns)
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

        private void dgvCargos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvCargos.Rows[e.RowIndex];

            if (dgvCargos.Columns[e.ColumnIndex].Name == "ColEditar")
            {
                FMantCargo frm = new FMantCargo();
                frm.accion = "EDITAR";

                frm.idCargo = Convert.ToInt32(fila.Cells["CargoID"].Value);
                frm.nombreCargo = fila.Cells["NombreCargo"].Value.ToString();
                frm.estado = Convert.ToBoolean(fila.Cells["Estado"].Value);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarDatos();
                }
            }

            if (dgvCargos.Columns[e.ColumnIndex].Name == "ColEliminar")
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea eliminar o inactivar este cargo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(fila.Cells["CargoID"].Value);
                    string mensaje = CNCargo.Eliminar(id);
                    MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void BPrimero_Click(object sender, EventArgs e)
        {
            if (dgvCargos.Rows.Count > 0)
            {
                indice = 0;
                dgvCargos.CurrentCell = dgvCargos.Rows[indice].Cells[dgvCargos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void dgvCargos_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dgvCargos.CurrentRow != null)
                indice = dgvCargos.CurrentRow.Index;
        }

        private void BUltimo_Click(object sender, EventArgs e)
        {
            if (dgvCargos.RowCount > 0)
            {
                indice = dgvCargos.Rows.Count - 1;
                dgvCargos.CurrentCell = dgvCargos.Rows[indice].Cells[dgvCargos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BSiguiente_Click(object sender, EventArgs e)
        {
            if (indice < dgvCargos.RowCount - 1)
            {
                indice++;
                dgvCargos.CurrentCell = dgvCargos.Rows[indice].Cells[dgvCargos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BAnterior_Click(object sender, EventArgs e)
        {
            if (indice > 0)
            {
                indice--;
                dgvCargos.CurrentCell = dgvCargos.Rows[indice].Cells[dgvCargos.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }
    }
}

