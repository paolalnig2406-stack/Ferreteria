using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Ferreteria.View
    {
    public partial class DetalleVentasForm : Form
    {
        private readonly string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Ferreteria;Integrated Security=True;Encrypt=False;";

        public DetalleVentasForm()
        {
            InitializeComponent();
            // Conectamos los eventos directamente para evitar errores en el diseñador
            this.Load += DetalleVentasForm_Load;
            btnBuscar.Click += btnBuscar_Click;
            btnVerDetalle.Click += btnVerDetalle_Click;
            btnImprimir.Click += btnImprimir_Click;
        }

        private void DetalleVentasForm_Load(object sender, EventArgs e)
        {
            // Configurar fechas por defecto (desde el primer día del mes actual hasta hoy)
            dtpDesde.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpHasta.Value = DateTime.Now;

            CargarClientes();
            BuscarVentas();
        }

        // =========================================================================
        // 1. CARGAR LISTA DE CLIENTES (Incluyendo opción "Todos")
        // =========================================================================
        private void CargarClientes()
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string query = "SELECT id_cliente, (nombres + ' ' + apellidos) AS nombre_completo FROM dbo.clientes WHERE Activo = 1";
                    SqlDataAdapter da = new SqlDataAdapter(query, conexion);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Agregamos una fila superior para permitir buscar de todos los clientes
                    DataRow filaTodos = dt.NewRow();
                    filaTodos["id_cliente"] = "TODOS";
                    filaTodos["nombre_completo"] = "-- Todos los clientes --";
                    dt.Rows.InsertAt(filaTodos, 0);

                    cmbCliente.DataSource = dt;
                    cmbCliente.DisplayMember = "nombre_completo";
                    cmbCliente.ValueMember = "id_cliente";
                    cmbCliente.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =========================================================================
        // 2. BUSCAR Y FILTRAR DETALLE DE VENTAS
        // =========================================================================
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarVentas();
        }

        private void BuscarVentas()
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();

                    string query = @"
                        SELECT 
                            v.n_venta AS [N.° Venta],
                            v.fecha AS [Fecha],
                            (c.nombres + ' ' + c.apellidos) AS [Cliente],
                            p.nombre AS [Producto],
                            dv.cantidad AS [Cantidad],
                            dv.precio_venta AS [Precio],
                            dv.descuento AS [Desc. (%)],
                            dv.subtotal AS [Subtotal],
                            v.total AS [Total Venta],
                            v.tipo_comprobante AS [Comprobante],
                            (v.serie + '-' + v.numero) AS [N.° Doc]
                        FROM dbo.detalle_ventas dv
                        INNER JOIN dbo.ventas v ON dv.id_venta = v.id_venta
                        INNER JOIN dbo.clientes c ON v.id_cliente = c.id_cliente
                        INNER JOIN dbo.productos p ON dv.id_producto = p.id_producto
                        WHERE CAST(v.fecha AS DATE) BETWEEN @desde AND @hasta";

                    // Si eligió un cliente específico, agregamos el filtro
                    if (cmbCliente.SelectedValue != null && cmbCliente.SelectedValue.ToString() != "TODOS")
                    {
                        query += " AND v.id_cliente = @id_cliente";
                    }

                    query += " ORDER BY v.fecha DESC, v.n_venta DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@desde", dtpDesde.Value.Date);
                        cmd.Parameters.AddWithValue("@hasta", dtpHasta.Value.Date);

                        if (cmbCliente.SelectedValue != null && cmbCliente.SelectedValue.ToString() != "TODOS")
                        {
                            cmd.Parameters.AddWithValue("@id_cliente", cmbCliente.SelectedValue.ToString());
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvDetalleVentas.DataSource = dt;

                        // Formato visual de columnas numéricas y fechas
                        if (dgvDetalleVentas.Columns.Contains("Fecha"))
                            dgvDetalleVentas.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";

                        if (dgvDetalleVentas.Columns.Contains("Precio"))
                            dgvDetalleVentas.Columns["Precio"].DefaultCellStyle.Format = "N2";

                        if (dgvDetalleVentas.Columns.Contains("Subtotal"))
                            dgvDetalleVentas.Columns["Subtotal"].DefaultCellStyle.Format = "N2";

                        if (dgvDetalleVentas.Columns.Contains("Total Venta"))
                            dgvDetalleVentas.Columns["Total Venta"].DefaultCellStyle.Format = "N2";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al consultar ventas: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =========================================================================
        // 3. BOTÓN VER DETALLE DE LA FILA SELECCIONADA
        // =========================================================================
        private void btnVerDetalle_Click(object sender, EventArgs e)
        {
            if (dgvDetalleVentas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un registro de la tabla para ver su detalle.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow fila = dgvDetalleVentas.CurrentRow;

            string info = $"DETALLE DEL REGISTRO DE VENTA\n" +
                          $"--------------------------------------------\n" +
                          $"N.° Venta: {fila.Cells["N.° Venta"].Value}\n" +
                          $"Fecha: {Convert.ToDateTime(fila.Cells["Fecha"].Value):dd/MM/yyyy}\n" +
                          $"Comprobante: {fila.Cells["Comprobante"].Value} ({fila.Cells["N.° Doc"].Value})\n" +
                          $"Cliente: {fila.Cells["Cliente"].Value}\n" +
                          $"--------------------------------------------\n" +
                          $"Producto: {fila.Cells["Producto"].Value}\n" +
                          $"Cantidad: {fila.Cells["Cantidad"].Value}\n" +
                          $"Precio Unitario: S/ {Convert.ToDecimal(fila.Cells["Precio"].Value):N2}\n" +
                          $"Descuento: {fila.Cells["Desc. (%)"].Value} %\n" +
                          $"Subtotal Ítem: S/ {Convert.ToDecimal(fila.Cells["Subtotal"].Value):N2}\n" +
                          $"--------------------------------------------\n" +
                          $"TOTAL DE LA VENTA (con IGV): S/ {Convert.ToDecimal(fila.Cells["Total Venta"].Value):N2}";

            MessageBox.Show(info, "Detalle de Venta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =========================================================================
        // 4. BOTÓN IMPRIMIR REPORTE
        // =========================================================================
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (dgvDetalleVentas.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en la tabla para imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.DefaultPageSettings.Landscape = true; // Hoja horizontal para que entren todas las columnas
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
            Font fuenteSub = new Font("Segoe UI", 10, FontStyle.Regular);
            Font fuenteTabla = new Font("Segoe UI", 9, FontStyle.Regular);
            Font fuenteNegrita = new Font("Segoe UI", 9, FontStyle.Bold);

            int y = 40;
            int x = 40;

            e.Graphics.DrawString("REPORTE DE DETALLE DE VENTAS - FERRETERÍA", fuenteTitulo, Brushes.Black, x, y);
            y += 30;
            e.Graphics.DrawString($"Periodo: {dtpDesde.Value:dd/MM/yyyy} al {dtpHasta.Value:dd/MM/yyyy}   |   Cliente: {cmbCliente.Text}", fuenteSub, Brushes.DimGray, x, y);
            y += 35;
            // Encabezados de tabla
            e.Graphics.DrawString("N.° Venta", fuenteNegrita, Brushes.Black, x, y);
            e.Graphics.DrawString("Fecha", fuenteNegrita, Brushes.Black, x + 90, y);
            e.Graphics.DrawString("Cliente", fuenteNegrita, Brushes.Black, x + 180, y);
            e.Graphics.DrawString("Producto", fuenteNegrita, Brushes.Black, x + 380, y);
            e.Graphics.DrawString("Cant.", fuenteNegrita, Brushes.Black, x + 580, y);
            e.Graphics.DrawString("Precio", fuenteNegrita, Brushes.Black, x + 640, y);
            e.Graphics.DrawString("Subtotal", fuenteNegrita, Brushes.Black, x + 730, y);
            y += 20;
            e.Graphics.DrawLine(Pens.Black, x, y, x + 820, y);
            y += 10;
            foreach (DataGridViewRow row in dgvDetalleVentas.Rows)
            {
                e.Graphics.DrawString(row.Cells["N.° Venta"].Value?.ToString(), fuenteTabla, Brushes.Black, x, y);
                e.Graphics.DrawString(Convert.ToDateTime(row.Cells["Fecha"].Value).ToString("dd/MM/yyyy"), fuenteTabla, Brushes.Black, x + 90, y);
                e.Graphics.DrawString(row.Cells["Cliente"].Value?.ToString(), fuenteTabla, Brushes.Black, x + 180, y);
                e.Graphics.DrawString(row.Cells["Producto"].Value?.ToString(), fuenteTabla, Brushes.Black, x + 380, y);
                e.Graphics.DrawString(row.Cells["Cantidad"].Value?.ToString(), fuenteTabla, Brushes.Black, x + 580, y);
                e.Graphics.DrawString(Convert.ToDecimal(row.Cells["Precio"].Value).ToString("N2"), fuenteTabla, Brushes.Black, x + 640, y);
                e.Graphics.DrawString(Convert.ToDecimal(row.Cells["Subtotal"].Value).ToString("N2"), fuenteTabla, Brushes.Black, x + 730, y);
                y += 22;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}





  //  private void DetalleVentasForm_Load(object sender, EventArgs e)
     //   {

     //   }

