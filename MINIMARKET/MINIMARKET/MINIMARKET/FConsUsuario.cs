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
    public partial class FConsUsuario : Form
    {
        public int vtieneparametro = 0, indice = 0;
        private int rowToPrint = 0;
        public FConsUsuario()
        {
            InitializeComponent();
        }

        private void FConsUsuario_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgvUsuarios.EnableHeadersVisualStyles = false;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 75, 121);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvUsuarios.BackgroundColor = Color.WhiteSmoke;
            dgvUsuarios.BorderStyle = BorderStyle.None;
            dgvUsuarios.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.AllowUserToAddRows = false;

            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (!dgvUsuarios.Columns.Contains("ColEditar"))
            {
                DataGridViewButtonColumn colEditar = new DataGridViewButtonColumn();
                colEditar.Name = "ColEditar";
                colEditar.HeaderText = "Modificar";
                colEditar.Text = "✏️ Editar";
                colEditar.UseColumnTextForButtonValue = true;
                colEditar.FlatStyle = FlatStyle.Flat;
                dgvUsuarios.Columns.Add(colEditar);
            }

            if (!dgvUsuarios.Columns.Contains("ColEliminar"))
            {
                DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
                colEliminar.Name = "ColEliminar";
                colEliminar.HeaderText = "Eliminar";
                colEliminar.Text = "❌ Eliminar";
                colEliminar.UseColumnTextForButtonValue = true;
                colEliminar.FlatStyle = FlatStyle.Flat;
                dgvUsuarios.Columns.Add(colEliminar);
            }
        }

        public void CargarDatos()
        {
            try
            {
                CNUsuario objNegocio = new CNUsuario();
                dgvUsuarios.DataSource = objNegocio.ObtenerUsuarios();

                // Por seguridad visual, ocultamos la columna de la contraseña en el DataGridView
                if (dgvUsuarios.Columns.Contains("password"))
                {
                    dgvUsuarios.Columns["password"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FMantUsuario frm = new FMantUsuario();
            frm.accion = "NUEVO";

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvUsuarios.DataSource != null)
            {
                DataTable dt = (DataTable)dgvUsuarios.DataSource;

                // Aseguramos que no explote si la columna "Nombre" no existe para el filtro
                string filtro = "";
                if (dt.Columns.Contains("Nombre") && dt.Columns.Contains("Correo"))
                {
                    filtro = string.Format("Nombre LIKE '%{0}%' OR Correo LIKE '%{0}%'", txtBuscar.Text.Trim());
                }
                else if (dt.Columns.Contains("NombreUsuario")) // Por si se llama así
                {
                    filtro = string.Format("NombreUsuario LIKE '%{0}%'", txtBuscar.Text.Trim());
                }

                dt.DefaultView.RowFilter = filtro;
            }
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];

            if (dgvUsuarios.Columns[e.ColumnIndex].Name == "ColEditar")
            {
                try
                {
                    FMantUsuario frm = new FMantUsuario();
                    frm.accion = "EDITAR";

                    // SOLUCIÓN ANTI-CRASHES: Validamos si la columna EXISTE y si NO ES NULA.
                    // Si al abrir la pantalla de edición ves que un cuadro está vacío, 
                    // significa que el nombre aquí ("Nombre", "Correo") no es igual al de tu base de datos.

                    frm.idUsuario = dgvUsuarios.Columns.Contains("UsuarioID") && fila.Cells["UsuarioID"].Value != DBNull.Value ? Convert.ToInt32(fila.Cells["UsuarioID"].Value) : 0;

                    frm.nombre = dgvUsuarios.Columns.Contains("Nombre") ? fila.Cells["Nombre"].Value?.ToString() ?? "" : "";

                    frm.correo = dgvUsuarios.Columns.Contains("Correo") ? fila.Cells["Correo"].Value?.ToString() ?? "" : "";

                    frm.password = dgvUsuarios.Columns.Contains("password") ? fila.Cells["password"].Value?.ToString() ?? "" : "";

                    if (dgvUsuarios.Columns.Contains("FechaRegistro") && fila.Cells["FechaRegistro"].Value != DBNull.Value)
                        frm.fechaRegistro = Convert.ToDateTime(fila.Cells["FechaRegistro"].Value);

                    frm.idEmpleado = dgvUsuarios.Columns.Contains("ID_Empleado") && fila.Cells["ID_Empleado"].Value != DBNull.Value ? Convert.ToInt32(fila.Cells["ID_Empleado"].Value) : 0;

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

            if (dgvUsuarios.Columns[e.ColumnIndex].Name == "ColEliminar")
            {
                DialogResult resultado = MessageBox.Show("¿Está seguro que desea eliminar DEFINITIVAMENTE este usuario?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resultado == DialogResult.Yes)
                {
                    // Validación de seguridad para eliminar
                    if (dgvUsuarios.Columns.Contains("UsuarioID") && fila.Cells["UsuarioID"].Value != DBNull.Value)
                    {
                        int id = Convert.ToInt32(fila.Cells["UsuarioID"].Value);
                        string mensaje = CNUsuario.Eliminar(id);
                        MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatos();
                    }
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.Rows.Count == 0) return;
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
            int[] colWidths = { 50, 180, 200, 100, 100 }; // ID, Nombre, Correo, Fecha, ID Empleado (Omitimos password)

            e.Graphics.DrawString("REPORTE DE USUARIOS", fontTitulo, brushTexto, x, y);
            y += 40;
            e.Graphics.DrawString("Generado: " + DateTime.Now.ToShortDateString(), fontCuerpo, brushTexto, x, y);
            y += 30;

            int colIndexImpresion = 0;
            foreach (DataGridViewColumn col in dgvUsuarios.Columns)
            {
                if (col.Name == "ColEditar" || col.Name == "ColEliminar" || col.Name == "password" || !col.Visible) continue;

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

            while (rowToPrint < dgvUsuarios.Rows.Count)
            {
                DataGridViewRow row = dgvUsuarios.Rows[rowToPrint];
                if (!row.IsNewRow)
                {
                    if (y + cellHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    colIndexImpresion = 0;
                    foreach (DataGridViewColumn col in dgvUsuarios.Columns)
                    {
                        if (col.Name == "ColEditar" || col.Name == "ColEliminar" || col.Name == "password" || !col.Visible) continue;

                        if (colIndexImpresion < colWidths.Length)
                        {
                            e.Graphics.DrawRectangle(penLinea, x, y, colWidths[colIndexImpresion], cellHeight);
                            string valor = row.Cells[col.Index].Value?.ToString() ?? "";

                            // Si es la fecha, la formateamos para que no salga tan larga
                            if (col.Name == "FechaRegistro" && row.Cells[col.Index].Value != DBNull.Value)
                                valor = Convert.ToDateTime(row.Cells[col.Index].Value).ToShortDateString();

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
            if (dgvUsuarios.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx|PDF (*.pdf)|*.pdf|CSV (*.csv)|*.csv";
            sfd.FileName = "Reporte_Usuarios_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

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
                var hoja = wb.Worksheets.Add("Usuarios");
                int colActiva = 1;

                for (int i = 0; i < dgvUsuarios.Columns.Count; i++)
                {
                    if (dgvUsuarios.Columns[i].Name == "ColEditar" || dgvUsuarios.Columns[i].Name == "ColEliminar" || dgvUsuarios.Columns[i].Name == "password" || !dgvUsuarios.Columns[i].Visible) continue;

                    hoja.Cell(1, colActiva).Value = dgvUsuarios.Columns[i].HeaderText;
                    hoja.Cell(1, colActiva).Style.Font.Bold = true;
                    hoja.Cell(1, colActiva).Style.Fill.BackgroundColor = XLColor.FromArgb(22, 75, 121);
                    hoja.Cell(1, colActiva).Style.Font.FontColor = XLColor.White;
                    colActiva++;
                }

                int filaExcel = 2;
                foreach (DataGridViewRow row in dgvUsuarios.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        colActiva = 1;
                        for (int i = 0; i < dgvUsuarios.Columns.Count; i++)
                        {
                            if (dgvUsuarios.Columns[i].Name == "ColEditar" || dgvUsuarios.Columns[i].Name == "ColEliminar" || dgvUsuarios.Columns[i].Name == "password" || !dgvUsuarios.Columns[i].Visible) continue;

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
                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                iTextSharp.text.Font titleFont = FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD);
                Paragraph title = new Paragraph("Reporte de Usuarios\n\n", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                pdfDoc.Add(title);

                int columnasDatos = 0;
                foreach (DataGridViewColumn column in dgvUsuarios.Columns)
                {
                    if (column.Name != "ColEditar" && column.Name != "ColEliminar" && column.Name != "password" && column.Visible)
                        columnasDatos++;
                }

                PdfPTable pdfTable = new PdfPTable(columnasDatos);
                pdfTable.WidthPercentage = 100;

                foreach (DataGridViewColumn column in dgvUsuarios.Columns)
                {
                    if (column.Name == "ColEditar" || column.Name == "ColEliminar" || column.Name == "password" || !column.Visible) continue;

                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                    cell.BackgroundColor = new BaseColor(22, 75, 121);
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    pdfTable.AddCell(cell);
                }

                foreach (DataGridViewRow row in dgvUsuarios.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (dgvUsuarios.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvUsuarios.Columns[cell.ColumnIndex].Name == "ColEliminar" || dgvUsuarios.Columns[cell.ColumnIndex].Name == "password" || !dgvUsuarios.Columns[cell.ColumnIndex].Visible) continue;

                            string valor = cell.Value?.ToString() ?? "";
                            if (dgvUsuarios.Columns[cell.ColumnIndex].Name == "FechaRegistro" && cell.Value != DBNull.Value)
                                valor = Convert.ToDateTime(cell.Value).ToShortDateString();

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
            if (dgvUsuarios.RowCount > 0)
            {
                indice = dgvUsuarios.Rows.Count - 1;
                dgvUsuarios.CurrentCell = dgvUsuarios.Rows[indice].Cells[dgvUsuarios.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BSiguiente_Click(object sender, EventArgs e)
        {
            if (indice < dgvUsuarios.RowCount - 1)
            {
                indice++;
                dgvUsuarios.CurrentCell = dgvUsuarios.Rows[indice].Cells[dgvUsuarios.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BAnterior_Click(object sender, EventArgs e)
        {
            if (indice > 0)
            {
                indice--;
                dgvUsuarios.CurrentCell = dgvUsuarios.Rows[indice].Cells[dgvUsuarios.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void BPrimero_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.Rows.Count > 0)
            {
                indice = 0;
                dgvUsuarios.CurrentCell = dgvUsuarios.Rows[indice].Cells[dgvUsuarios.FirstDisplayedCell?.ColumnIndex ?? 0];
            }
        }

        private void ExportarCSV(string ruta)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewColumn column in dgvUsuarios.Columns)
            {
                if (column.Name == "ColEditar" || column.Name == "ColEliminar" || column.Name == "password" || !column.Visible) continue;
                sb.Append(column.HeaderText + ",");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvUsuarios.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (dgvUsuarios.Columns[cell.ColumnIndex].Name == "ColEditar" || dgvUsuarios.Columns[cell.ColumnIndex].Name == "ColEliminar" || dgvUsuarios.Columns[cell.ColumnIndex].Name == "password" || !dgvUsuarios.Columns[cell.ColumnIndex].Visible) continue;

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