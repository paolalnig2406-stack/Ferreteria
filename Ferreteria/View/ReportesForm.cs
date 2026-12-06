using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Ferreteria.View
{
    public partial class ReportesForm : Form
    {
        private readonly string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Ferreteria;Integrated Security=True;Encrypt=False;";
        private string reporteActual = "";
        private string tituloReporteActual = "";
        private DataTable datosActuales = new DataTable();

        public ReportesForm()
        {
            InitializeComponent();
            this.Load += ReportesForm_Load;

            btnRepVentas.Click += (s, e) => SeleccionarReporte("VENTAS", "Reporte General de Ventas", false);
            btnRepCompras.Click += (s, e) => SeleccionarReporte("COMPRAS", "Reporte General de Compras", false);
            btnRepProductos.Click += (s, e) => SeleccionarReporte("PRODUCTOS", "Catálogo General de Productos", false);
            btnRepInventario.Click += (s, e) => SeleccionarReporte("INVENTARIO", "Stock Actual por Producto", false);

            btnRepStockBajo.Click += (s, e) => SeleccionarReporte("STOCK_BAJO", "Productos con Stock Bajo (<= 3)", false);
            btnRepVentasFecha.Click += (s, e) => SeleccionarReporte("VENTAS_FECHA", "Ventas Totales por Fecha", true);
            btnRepComprasProveedo.Click += (s, e) => SeleccionarReporte("COMPRAS_PROVEEDOR", "Compras por Proveedor", true);
            btnRepVentasUsuario.Click += (s, e) => SeleccionarReporte("VENTAS_USUARIO", "Ventas por Usuario", true);

            btnGenerarInforme.Click += btnGenerarInforme_Click;
            btnImprimirReporte.Click += btnImprimirReporte_Click;
            picGrafico.Paint += picGrafico_Paint;
        }

        private void ReportesForm_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpHasta.Value = DateTime.Now;

            grpFiltroFechas.Visible = false;
            dgvVistaPrevia.Visible = false;
            picGrafico.Visible = false;
            btnImprimirReporte.Visible = false;
            lblMensajeVacio.Visible = true;
            AcomodarVistaPrevia(false);
        }

        // =========================================================================
        // 1. ACOMODAR ESPACIO Y CONTROLAR VISTAS
        // =========================================================================
        private void AcomodarVistaPrevia(bool conFiltro)
        {
            if (conFiltro)
            {
                // Si el filtro está visible, ubicamos la vista previa a su derecha
                grpVistaPrevia.Left = grpFiltroFechas.Right + 15;
                grpVistaPrevia.Width = this.ClientSize.Width - grpVistaPrevia.Left - 20;
            }
            else
            {
                // Si no hay filtro, aprovechamos todo el espacio libre desde los botones
                grpVistaPrevia.Left = grpFiltroFechas.Left;
                grpVistaPrevia.Width = this.ClientSize.Width - grpVistaPrevia.Left - 20;
            }
        }

        private void SeleccionarReporte(string tipo, string titulo, bool requiereFechas)
        {
            reporteActual = tipo;
            tituloReporteActual = titulo;
            grpVistaPrevia.Text = titulo;

            AcomodarVistaPrevia(requiereFechas);

            if (requiereFechas)
            {
                grpFiltroFechas.Visible = true;
                lblMensajeVacio.Text = "Elija el rango de fechas y presione 'Generar informe'.";
                lblMensajeVacio.Visible = true;
                dgvVistaPrevia.Visible = false;
                picGrafico.Visible = false;
                btnImprimirReporte.Visible = false;
            }
            else
            {
                grpFiltroFechas.Visible = false;
                EjecutarConsultaReporte();
            }
        }

        private void btnGenerarInforme_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(reporteActual)) return;
            EjecutarConsultaReporte();
        }

        // =========================================================================
        // 2. CONSULTAS SQL (Adaptadas para Tabla o Gráfico de Barras)
        // =========================================================================
        private void EjecutarConsultaReporte()
        {
            string query = "";
            bool mostrarComoGrafico = false;

            switch (reporteActual)
            {
                case "VENTAS":
                    query = @"SELECT v.n_venta AS [N.° Venta], v.fecha AS [Fecha], (c.nombres + ' ' + c.apellidos) AS [Cliente], v.total AS [Total]
                              FROM dbo.ventas v INNER JOIN dbo.clientes c ON v.id_cliente = c.id_cliente ORDER BY v.fecha DESC";
                    break;

                case "COMPRAS":
                    query = @"SELECT co.n_compra AS [N.° Compra], co.fecha AS [Fecha], p.razon_social AS [Proveedor], co.total AS [Total]
                              FROM dbo.compras co INNER JOIN dbo.proveedores p ON co.id_proveedor = p.id_proveedor ORDER BY co.fecha DESC";
                    break;

                case "PRODUCTOS":
                    query = @"SELECT p.id_producto AS [Código], p.nombre AS [Producto], ISNULL(c.nombre, 'General') AS [Categoría], p.stock AS [Stock]
                              FROM dbo.productos p LEFT JOIN dbo.categorias c ON p.id_categoria = c.id_categoria ORDER BY p.nombre ASC";
                    break;

                case "INVENTARIO":
                    // Gráfico de barras: Nombre del producto (Col 0) vs Stock actual (Col 1)
                    query = @"SELECT TOP 10 nombre AS [Etiqueta], stock AS [Valor] FROM dbo.productos ORDER BY stock DESC";
                    mostrarComoGrafico = true;
                    break;

                case "STOCK_BAJO":
                    // Gráfico de barras: Productos con stock <= 3
                    query = @"SELECT nombre AS [Etiqueta], stock AS [Valor] FROM dbo.productos WHERE stock <= 3 ORDER BY stock ASC";
                    mostrarComoGrafico = true;
                    break;

                case "VENTAS_FECHA":
                    // Gráfico de barras: Fecha (Col 0) vs Total vendido ese día (Col 1)
                    query = @"SELECT CONVERT(VARCHAR(10), fecha, 103) AS [Etiqueta], SUM(total) AS [Valor]
                              FROM dbo.ventas
                              WHERE CAST(fecha AS DATE) BETWEEN @desde AND @hasta
                              GROUP BY CONVERT(VARCHAR(10), fecha, 103), CAST(fecha AS DATE)
                              ORDER BY CAST(fecha AS DATE) ASC";
                    mostrarComoGrafico = true;
                    break;

                case "COMPRAS_PROVEEDOR":
                    // Gráfico de barras: Proveedor (Col 0) vs Total comprado (Col 1)
                    query = @"SELECT p.razon_social AS [Etiqueta], SUM(co.total) AS [Valor]
                              FROM dbo.compras co
                              INNER JOIN dbo.proveedores p ON co.id_proveedor = p.id_proveedor
                              WHERE CAST(co.fecha AS DATE) BETWEEN @desde AND @hasta
                              GROUP BY p.razon_social
                              ORDER BY [Valor] DESC";
                    mostrarComoGrafico = true;
                    break;

                case "VENTAS_USUARIO":
                    // Gráfico de barras: Usuario (Col 0) vs Total vendido (Col 1)
                    query = @"SELECT u.nombre AS [Etiqueta], SUM(v.total) AS [Valor]
                              FROM dbo.ventas v
                              INNER JOIN dbo.usuarios u ON v.id_usuario = u.id_usuario
                              WHERE CAST(v.fecha AS DATE) BETWEEN @desde AND @hasta
                              GROUP BY u.nombre
                              ORDER BY [Valor] DESC";
                    mostrarComoGrafico = true;
                    break;
            }

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@desde", dtpDesde.Value.Date);
                        cmd.Parameters.AddWithValue("@hasta", dtpHasta.Value.Date);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        datosActuales = new DataTable();
                        da.Fill(datosActuales);

                        if (datosActuales.Rows.Count == 0)
                        {
                            dgvVistaPrevia.Visible = false;
                            picGrafico.Visible = false;
                            btnImprimirReporte.Visible = false;
                            lblMensajeVacio.Text = "No se encontraron registros para este reporte.";
                            lblMensajeVacio.Visible = true;
                        }
                        else
                        {
                            lblMensajeVacio.Visible = false;
                            btnImprimirReporte.Visible = true;

                            if (mostrarComoGrafico)
                            {
                                dgvVistaPrevia.Visible = false;
                                picGrafico.Visible = true;
                                picGrafico.Invalidate(); // Dibuja el gráfico de barras
                            }
                            else
                            {
                                picGrafico.Visible = false;
                                dgvVistaPrevia.DataSource = datosActuales;
                                dgvVistaPrevia.Visible = true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar el reporte: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // =========================================================================
        // 3. DIBUJAR GRÁFICO DE BARRAS NATIVO
        // =========================================================================
        private void picGrafico_Paint(object sender, PaintEventArgs e)
        {
            if (datosActuales == null || datosActuales.Rows.Count == 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            int margenIzq = 45;
            int margenDer = 20;
            int margenSup = 25;
            int margenInf = 45;
            int anchoArea = picGrafico.Width - margenIzq - margenDer;
            int altoArea = picGrafico.Height - margenSup - margenInf;
            if (anchoArea <= 0 || altoArea <= 0) return;
            // Obtener el valor máximo para escalar las barras
            decimal maxValor = 0;
            foreach (DataRow row in datosActuales.Rows)
            {
                decimal val = Convert.ToDecimal(row["Valor"]);
                if (val > maxValor) maxValor = val;
            }
            if (maxValor == 0) maxValor = 1;
            // Dibujar ejes X e Y
            Pen lapizEje = new Pen(Color.Gray, 1);
            g.DrawLine(lapizEje, margenIzq, margenSup, margenIzq, margenSup + altoArea);
            g.DrawLine(lapizEje, margenIzq, margenSup + altoArea, margenIzq + anchoArea, margenSup + altoArea);
            Color[] paleta = { Color.DodgerBlue, Color.SeaGreen, Color.DarkOrange, Color.MediumPurple, Color.Crimson, Color.Teal };
            Font fuente = new Font("Segoe UI", 8, FontStyle.Bold);
            Font fuenteEje = new Font("Segoe UI", 7.5f, FontStyle.Regular);
            int totalBarras = datosActuales.Rows.Count;
            int espacioPorBarra = anchoArea / totalBarras;
            int anchoBarra = Math.Min(45, (int)(espacioPorBarra * 0.6));
            for (int i = 0; i < totalBarras; i++)
            {
                string etiqueta = datosActuales.Rows[i]["Etiqueta"].ToString();
                if (etiqueta.Length > 10) etiqueta = etiqueta.Substring(0, 10) + "..";
                decimal valor = Convert.ToDecimal(datosActuales.Rows[i]["Valor"]);
                int altoBarra = (int)((valor / maxValor) * (altoArea - 15));
                int x = margenIzq + (i * espacioPorBarra) + (espacioPorBarra - anchoBarra) / 2;
                int y = margenSup + altoArea - altoBarra;
                using (SolidBrush brocha = new SolidBrush(paleta[i % paleta.Length]))
                {
                    g.FillRectangle(brocha, x, y, anchoBarra, altoBarra);
                }
                // Valor numérico encima de la barra
                string textoValor = valor % 1 == 0 ? valor.ToString("0") : valor.ToString("0.00");
                SizeF tamVal = g.MeasureString(textoValor, fuente);
                g.DrawString(textoValor, fuente, Brushes.Black, x + (anchoBarra - tamVal.Width) / 2, y - 16);
                // Etiqueta debajo del eje X
                SizeF tamEtiq = g.MeasureString(etiqueta, fuenteEje);
                g.DrawString(etiqueta, fuenteEje, Brushes.DimGray, x + (anchoBarra - tamEtiq.Width) / 2, margenSup + altoArea + 5);
            }
        }
        // =========================================================================
        // 4. IMPRIMIR (Tabla o Gráfico según lo que esté activo)
        // =========================================================================
        private void btnImprimirReporte_Click(object sender, EventArgs e)
        {
            if (datosActuales == null || datosActuales.Rows.Count == 0) return;
            PrintDocument pd = new PrintDocument();
            pd.DefaultPageSettings.Landscape = true;
            pd.PrintPage += ImprimirPagina;
            PrintPreviewDialog vistaPrevia = new PrintPreviewDialog();
            vistaPrevia.Document = pd;
            vistaPrevia.Width = 900;
            vistaPrevia.Height = 600;
            vistaPrevia.ShowDialog();
        }
        private void ImprimirPagina(object sender, PrintPageEventArgs e)
        {
            Font fuenteTitulo = new Font("Segoe UI", 14, FontStyle.Bold);
            Font fuenteSub = new Font("Segoe UI", 9, FontStyle.Regular);
            Font fuenteNegrita = new Font("Segoe UI", 9, FontStyle.Bold);
            Font fuenteTabla = new Font("Segoe UI", 9, FontStyle.Regular);
            int x = 40;
            int y = 40;
            e.Graphics.DrawString($"FERRETERÍA - {tituloReporteActual.ToUpper()}", fuenteTitulo, Brushes.Black, x, y);
            y += 28;
            e.Graphics.DrawString($"Fecha de emisión: {DateTime.Now:dd/MM/yyyy HH:mm}", fuenteSub, Brushes.DimGray, x, y);
            y += 30;
            if (picGrafico.Visible)
            {
                // Si se está viendo el gráfico de barras, lo capturamos y lo imprimimos
                Bitmap bmp = new Bitmap(picGrafico.Width, picGrafico.Height);
                picGrafico.DrawToBitmap(bmp, new Rectangle(0, 0, picGrafico.Width, picGrafico.Height));
                e.Graphics.DrawImage(bmp, x, y, 750, 350);
            }
            else
            {
                int anchoColumna = 180;
                for (int i = 0; i < datosActuales.Columns.Count; i++)
                {
                    e.Graphics.DrawString(datosActuales.Columns[i].ColumnName, fuenteNegrita, Brushes.Black, x + (i * anchoColumna), y);
                }
                y += 20;
                e.Graphics.DrawLine(Pens.Black, x, y, x + (datosActuales.Columns.Count * anchoColumna), y);
                y += 8;
                foreach (DataRow row in datosActuales.Rows)
                {
                    for (int i = 0; i < datosActuales.Columns.Count; i++)
                    {
                        object val = row[i];
                        string texto = val is DateTime fecha ? fecha.ToString("dd/MM/yyyy") : val?.ToString() ?? "";
                        e.Graphics.DrawString(texto, fuenteTabla, Brushes.Black, x + (i * anchoColumna), y);
                    }
                    y += 22;
                }
            }
        }
    }
}