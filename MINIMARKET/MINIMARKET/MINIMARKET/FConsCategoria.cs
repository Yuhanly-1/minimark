using CapaNegocio;
using ClosedXML.Excel;      
using iTextSharp.text;      
using iTextSharp.text.pdf;  
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing; //
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MINIMARKET
{
    public partial class FConsCategoria : Form
    {
        private int rowToPrint = 0;
        public int vtieneparametro = 0, indice = 0;

        public FConsCategoria()
        {
            InitializeComponent();
        }

        private void FConsCategoria_Load(object sender, EventArgs e)
        {
            ConfigurarGrid(); 
            CargarDatos();    
        }

        private void ConfigurarGrid()
        {
            
            dgvCategorias.EnableHeadersVisualStyles = false;
            dgvCategorias.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 75, 121); 
            dgvCategorias.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

           
            dgvCategorias.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            dgvCategorias.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue; 
            dgvCategorias.BackgroundColor = Color.WhiteSmoke;
            dgvCategorias.BorderStyle = BorderStyle.None;
            dgvCategorias.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.ReadOnly = true;
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.ReadOnly = true;
            dgvCategorias.AllowUserToAddRows = false;

            
            dgvCategorias.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

          
            if (!dgvCategorias.Columns.Contains("ColEditar"))
            {
                DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn();
                colEditar.Name = "ColEditar";
                colEditar.HeaderText = "Modificar";
                colEditar.Text = "✏️ Editar"; 
                colEditar.UseColumnTextForButtonValue = true;
                colEditar.FlatStyle = FlatStyle.Flat;
                dgvCategorias.Columns.Add(colEditar);
            }

            
            if (!dgvCategorias.Columns.Contains("ColEliminar"))
            {
                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
                colEliminar.Name = "ColEliminar";
                colEliminar.HeaderText = "Inactivar";
                colEliminar.Text = "❌ Eliminar";
                colEliminar.UseColumnTextForButtonValue = true;
                colEliminar.FlatStyle = FlatStyle.Flat;
                dgvCategorias.Columns.Add(colEliminar);
            }
        }

        public void CargarDatos()
        {
            try
            {
                CNCategoria objNegocio = new CNCategoria();
                dgvCategorias.DataSource = objNegocio.ObtenerCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
           
            FMantCategoria frm = new FMantCategoria();
            

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvCategorias.DataSource != null)
            {
                DataTable dt = (DataTable)dgvCategorias.DataSource;
                dt.DefaultView.RowFilter = string.Format(
                    "NombreCategoria LIKE '%{0}%' OR CONVERT(CategoriaID, System.String) LIKE '%{0}%'",
                    txtBuscar.Text.Trim()
                );
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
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
            int[] colWidths = { 80, 200, 100 };

            e.Graphics.DrawString("REPORTE DE CATEGORÍAS", fontTitulo, brushTexto, x, y);
            y += 40;
            e.Graphics.DrawString("Generado: " + DateTime.Now.ToShortDateString(), fontCuerpo, brushTexto, x, y);
            y += 30;

            e.Graphics.FillRectangle(Brushes.LightGray, x, y, colWidths.Sum(), cellHeight);
            for (int i = 0; i < dgvCategorias.Columns.Count && i < colWidths.Length; i++)
            {
                e.Graphics.DrawRectangle(penLinea, x, y, colWidths[i], cellHeight);
                e.Graphics.DrawString(dgvCategorias.Columns[i].HeaderText, fontCabecera, brushTexto, x + 5, y + 5);
                x += colWidths[i];
            }

            x = e.MarginBounds.Left;
            y += cellHeight;

            while (rowToPrint < dgvCategorias.Rows.Count)
            {
                DataGridViewRow row = dgvCategorias.Rows[rowToPrint];
                if (!row.IsNewRow)
                {
                    if (y + cellHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    for (int i = 0; i < dgvCategorias.Columns.Count && i < colWidths.Length; i++)
                    {
                        e.Graphics.DrawRectangle(penLinea, x, y, colWidths[i], cellHeight);
                        string valor = row.Cells[i].Value?.ToString() ?? "";

                        if (dgvCategorias.Columns[i].Name == "Estado")
                        {
                            if (row.Cells[i].Value != DBNull.Value)
                                valor = Convert.ToBoolean(row.Cells[i].Value) ? "Activo" : "Inactivo";
                        }

                        e.Graphics.DrawString(valor, fontCuerpo, brushTexto, x + 5, y + 5);
                        x += colWidths[i];
                    }

                    x = e.MarginBounds.Left;
                    y += cellHeight;
                }
                rowToPrint++;
            }
            e.HasMorePages = false;
        }

                      ///exportar///
                      
        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf|CSV (*.csv)|*.csv";
            sfd.FileName = "Reporte_Categorias_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string extension = Path.GetExtension(sfd.FileName).ToLower();

                    switch (extension)
                    {
                        case ".xlsx":
                            ExportarExcel(sfd.FileName);
                            break;
                        case ".pdf":
                            ExportarPDF(sfd.FileName);
                            break;
                        case ".csv":
                            ExportarCSV(sfd.FileName);
                            break;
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
                var hoja = wb.Worksheets.Add("Categorias");

                for (int i = 0; i < dgvCategorias.Columns.Count; i++)
                {
                    hoja.Cell(1, i + 1).Value = dgvCategorias.Columns[i].HeaderText;
                    hoja.Cell(1, i + 1).Style.Font.Bold = true;
                    hoja.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(22, 75, 121);
                    hoja.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
                }

                int filaExcel = 2;
                foreach (DataGridViewRow row in dgvCategorias.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        for (int i = 0; i < dgvCategorias.Columns.Count; i++)
                        {
                            string valor = row.Cells[i].Value?.ToString() ?? "";
                            if (dgvCategorias.Columns[i].Name == "Estado" && row.Cells[i].Value != DBNull.Value)
                                valor = Convert.ToBoolean(row.Cells[i].Value) ? "Activo" : "Inactivo";

                            hoja.Cell(filaExcel, i + 1).Value = valor;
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
                Paragraph title = new Paragraph("Reporte de Categorías\n\n", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);

                PdfPTable pdfTable = new PdfPTable(dgvCategorias.Columns.Count);
                pdfTable.WidthPercentage = 100;

                foreach (DataGridViewColumn column in dgvCategorias.Columns)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                    cell.BackgroundColor = new BaseColor(22, 75, 121);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    pdfTable.AddCell(cell);
                }

                foreach (DataGridViewRow row in dgvCategorias.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            string valor = cell.Value?.ToString() ?? "";
                            if (dgvCategorias.Columns[cell.ColumnIndex].Name == "Estado" && cell.Value != DBNull.Value)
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

            for (int i = 0; i < dgvCategorias.Columns.Count; i++)
            {
                sb.Append(dgvCategorias.Columns[i].HeaderText + (i == dgvCategorias.Columns.Count - 1 ? "" : ","));
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvCategorias.Rows)
            {
                if (!row.IsNewRow)
                {
                    for (int i = 0; i < dgvCategorias.Columns.Count; i++)
                    {
                        string valor = row.Cells[i].Value?.ToString().Replace(",", " ") ?? "";
                        if (dgvCategorias.Columns[i].Name == "Estado" && row.Cells[i].Value != DBNull.Value)
                            valor = Convert.ToBoolean(row.Cells[i].Value) ? "Activo" : "Inactivo";

                        sb.Append(valor + (i == dgvCategorias.Columns.Count - 1 ? "" : ","));
                    }
                    sb.AppendLine();
                }
            }
            File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8);
        }

        private void dgvCategorias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
            if (e.RowIndex < 0) return;

         
            DataGridViewRow fila = dgvCategorias.Rows[e.RowIndex];

         
            if (dgvCategorias.Columns[e.ColumnIndex].Name == "ColEditar")
            {
                FMantCategoria frm = new FMantCategoria();
                frm.accion = "EDITAR";

               
                frm.idCategoria = Convert.ToInt32(fila.Cells["CategoriaID"].Value);
                frm.nombreCategoria = fila.Cells["NombreCategoria"].Value.ToString();
                frm.estado = Convert.ToBoolean(fila.Cells["Estado"].Value);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarDatos(); 
                }
            }

          
            if (dgvCategorias.Columns[e.ColumnIndex].Name == "ColEliminar")
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea eliminar o inactivar esta categoría?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(fila.Cells["CategoriaID"].Value);

                  
                    CNCategoria objNegocio = new CNCategoria();
                    string mensaje = objNegocio.Eliminar(id);

                    MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos(); 
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BSiguiente_Click(object sender, EventArgs e)
        {
            if (indice < dgvCategorias.RowCount - 1)
            {
                indice++;
                dgvCategorias.CurrentCell = dgvCategorias.Rows[indice].Cells[dgvCategorias.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BAnterior_Click(object sender, EventArgs e)
        {
            if (indice > 0)
            {
                indice--;
                dgvCategorias.CurrentCell = dgvCategorias.Rows[indice].Cells[dgvCategorias.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BPrimero_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.Rows.Count > 0)
            {
                indice = 0;
                dgvCategorias.CurrentCell = dgvCategorias.Rows[indice].Cells[dgvCategorias.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BUltimo_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.RowCount > 0)
            {
                indice = dgvCategorias.Rows.Count - 1;
                dgvCategorias.CurrentCell = dgvCategorias.Rows[indice].Cells[dgvCategorias.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }
    }
}