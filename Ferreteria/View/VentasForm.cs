using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Ferreteria.View
{
    public partial class VentasForm : Form
    {
        private readonly string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Ferreteria;Integrated Security=True;Encrypt=False;";

        public VentasForm()
        {
            InitializeComponent();
            this.Load += FormVentas_Load;
            dgvDetalleVenta.CellEndEdit += dgvDetalleVenta_CellEndEdit;
        }

        private void FormVentas_Load(object sender, EventArgs e)
        {
            CargarConfiguracionInicial();
            LimpiarFormulario();
        }

        // =========================================================================
        // 1. CONFIGURACIÓN INICIAL (Clientes, Usuarios y Productos)
        // =========================================================================
        private void CargarConfiguracionInicial()
        {
            cmbTipoComprobante.Items.Clear();
            cmbTipoComprobante.Items.AddRange(new string[] { "Boleta", "Factura", "Ticket" });
            cmbTipoComprobante.SelectedIndex = 0;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();

                    // 1. Cargar Clientes Activos (Ajusta 'nombre' si tu columna se llama distinto, ej. nombres_apellidos)
                    string queryCli = "SELECT id_cliente, (nombres + ' ' + apellidos) AS nombre_completo FROM dbo.clientes WHERE Activo = 1";
                    SqlDataAdapter daCli = new SqlDataAdapter(queryCli, conexion);
                    DataTable dtCli = new DataTable();
                    daCli.Fill(dtCli);

                    cmbCliente.DataSource = dtCli;
                    cmbCliente.DisplayMember = "nombre_completo";
                    cmbCliente.ValueMember = "id_cliente";
                    cmbCliente.SelectedIndex = -1;

                    // 2. Cargar Usuarios Activos
                    string queryUsu = "SELECT id_usuario, nombre FROM dbo.usuarios WHERE estado = 'Activo'";
                    SqlDataAdapter daUsu = new SqlDataAdapter(queryUsu, conexion);
                    DataTable dtUsu = new DataTable();
                    daUsu.Fill(dtUsu);

                    cmbUsuario.DataSource = dtUsu;
                    cmbUsuario.DisplayMember = "nombre";
                    cmbUsuario.ValueMember = "id_usuario";
                    cmbUsuario.SelectedIndex = 0;

                    // 3. Cargar Productos Activos con stock disponible en la Columna 0
                    string queryProd = "SELECT id_producto, nombre FROM dbo.productos WHERE estado = 'Activo' AND stock > 0";
                    SqlDataAdapter daProd = new SqlDataAdapter(queryProd, conexion);
                    DataTable dtProd = new DataTable();
                    daProd.Fill(dtProd);

                    if (dgvDetalleVenta.Columns[0] is DataGridViewComboBoxColumn colProducto)
                    {
                        colProducto.DataSource = dtProd;
                        colProducto.DisplayMember = "nombre";
                        colProducto.ValueMember = "id_producto";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar datos iniciales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =========================================================================
        // 2. GENERAR ID AUTOMÁTICO (V-0001 en n_venta)
        // =========================================================================
        private void GenerarSiguienteID()
        {
            string query = "SELECT MAX(CAST(SUBSTRING(n_venta, 3, 4) AS INT)) FROM dbo.ventas WHERE n_venta LIKE 'V-%'";

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        object result = cmd.ExecuteScalar();
                        int siguienteNumero = 1;
                        if (result != DBNull.Value && result != null)
                        {
                            siguienteNumero = Convert.ToInt32(result) + 1;
                        }
                        txtCodigo.Text = "V-" + siguienteNumero.ToString("D4");
                    }
                }
                catch
                {
                    txtCodigo.Text = "V-0001";
                }
            }
        }

        // =========================================================================
        // 3. CALCULAR SUBTOTAL CON DESCUENTO, IGV (18%) Y TOTAL
        // =========================================================================
        private void dgvDetalleVenta_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Columnas: 0=Producto | 1=Cantidad | 2=P. Venta | 3=Descuento (%) | 4=Subtotal
            if (e.RowIndex >= 0 && (e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 3))
            {
                DataGridViewRow row = dgvDetalleVenta.Rows[e.RowIndex];

                // Si el descuento está vacío, ponemos 0 por defecto
                if (row.Cells[3].Value == null || string.IsNullOrWhiteSpace(row.Cells[3].Value.ToString()))
                {
                    row.Cells[3].Value = "0";
                }

                if (row.Cells[1].Value != null && row.Cells[2].Value != null)
                {
                    try
                    {
                        decimal cantidad = Convert.ToDecimal(row.Cells[1].Value);
                        decimal precioVenta = Convert.ToDecimal(row.Cells[2].Value);
                        // Limpiamos el símbolo '%' por si el usuario lo escribe
                        decimal descuentoPorc = Convert.ToDecimal(row.Cells[3].Value.ToString().Replace("%", "").Trim());

                        decimal bruto = cantidad * precioVenta;
                        decimal montoDescuento = bruto * (descuentoPorc / 100m);
                        decimal subtotalFila = bruto - montoDescuento;

                        row.Cells[4].Value = subtotalFila.ToString("0.00");
                    }
                    catch
                    {
                        row.Cells[4].Value = "0.00";
                    }
                }
                CalcularTotales();
            }
        }

        private void CalcularTotales()
        {
            decimal subtotalGeneral = 0;

            foreach (DataGridViewRow row in dgvDetalleVenta.Rows)
            {
                if (!row.IsNewRow && row.Cells[4].Value != null && row.Cells[4].Value.ToString() != "")
                {
                    subtotalGeneral += Convert.ToDecimal(row.Cells[4].Value);
                }
            }

            decimal igv = subtotalGeneral * 0.18m;
            decimal total = subtotalGeneral + igv;

            txtSubtotal.Text = subtotalGeneral.ToString("0.00");
            txtIgv.Text = igv.ToString("0.00");
            txtTotal.Text = total.ToString("0.00");
        }

        // =========================================================================
        // 4. BOTONES (NUEVO, GUARDAR CON VALIDACIÓN DE STOCK, CANCELAR)
        // =========================================================================
        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            LimpiarFormulario();
            GenerarSiguienteID();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult opcion = MessageBox.Show("¿Está seguro de que desea cancelar la venta actual?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (opcion == DialogResult.Yes)
            {
                LimpiarFormulario();
            }
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Presione el botón Nuevo para generar el N° de venta.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCliente.SelectedIndex == -1 || dgvDetalleVenta.Rows.Count <= 1)
            {
                MessageBox.Show("Seleccione un cliente y agregue al menos un producto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();

                try
                {
                    // 1. Verificar stock disponible antes de procesar la venta
                    foreach (DataGridViewRow row in dgvDetalleVenta.Rows)
                    {
                        if (!row.IsNewRow && row.Cells[0].Value != null)
                        {
                            string idProd = row.Cells[0].Value.ToString();
                            int cantSolicitada = Convert.ToInt32(row.Cells[1].Value);

                            string queryCheckStock = "SELECT stock, nombre FROM dbo.productos WHERE id_producto = @id_producto";
                            using (SqlCommand cmdCheck = new SqlCommand(queryCheckStock, conexion, transaccion))
                            {
                                cmdCheck.Parameters.AddWithValue("@id_producto", idProd);
                                using (SqlDataReader reader = cmdCheck.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        int stockActual = Convert.ToInt32(reader["stock"]);
                                        string nombreProd = reader["nombre"].ToString();
                                        if (cantSolicitada > stockActual)
                                        {
                                            reader.Close();
                                            throw new Exception($"Stock insuficiente para '{nombreProd}'. Disponible: {stockActual}, Solicitado: {cantSolicitada}.");
                                        }
                                    }
                                }
                            }
                        }
                    }
                    // 2. Insertar cabecera en dbo.ventas
                    string queryVenta = @"INSERT INTO dbo.ventas (n_venta, fecha, id_cliente, id_usuario, tipo_comprobante, serie, numero, total)
VALUES (@n_venta, @fecha, @id_cliente, @id_usuario, @tipo_comprobante, @serie, @numero, @total);
SELECT SCOPE_IDENTITY();";
                    int idVentaGenerado = 0;
                    using (SqlCommand cmdVenta = new SqlCommand(queryVenta, conexion, transaccion))
                    {
                        cmdVenta.Parameters.AddWithValue("@n_venta", txtCodigo.Text);
                        cmdVenta.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date);
                        cmdVenta.Parameters.AddWithValue("@id_cliente", cmbCliente.SelectedValue.ToString());
                        cmdVenta.Parameters.AddWithValue("@id_usuario", cmbUsuario.SelectedValue.ToString());
                        cmdVenta.Parameters.AddWithValue("@tipo_comprobante", cmbTipoComprobante.Text);
                        cmdVenta.Parameters.AddWithValue("@serie", txtSerie.Text);
                        cmdVenta.Parameters.AddWithValue("@numero", txtNumeroComprobante.Text);
                        cmdVenta.Parameters.AddWithValue("@total", Convert.ToDecimal(txtTotal.Text));
                        idVentaGenerado = Convert.ToInt32(cmdVenta.ExecuteScalar());
                    }
                    // 3. Insertar detalle en dbo.detalle_ventas y RESTAR stock en dbo.productos
                    string queryDetalle = @"INSERT INTO dbo.detalle_ventas (id_venta, id_producto, cantidad, precio_venta, descuento, subtotal)
VALUES (@id_venta, @id_producto, @cantidad, @precio_venta, @descuento, @subtotal)";
                    string queryRestarStock = @"UPDATE dbo.productos SET stock = stock - @cantidad WHERE id_producto = @id_producto";
                    foreach (DataGridViewRow row in dgvDetalleVenta.Rows)
                    {
                        if (!row.IsNewRow && row.Cells[0].Value != null)
                        {
                            string idProducto = row.Cells[0].Value.ToString();
                            int cantidad = Convert.ToInt32(row.Cells[1].Value);
                            decimal precioVenta = Convert.ToDecimal(row.Cells[2].Value);
                            decimal descuento = Convert.ToDecimal(row.Cells[3].Value.ToString().Replace("%", "").Trim());
                            decimal subtotal = Convert.ToDecimal(row.Cells[4].Value);
                            using (SqlCommand cmdDetalle = new SqlCommand(queryDetalle, conexion, transaccion))
                            {
                                cmdDetalle.Parameters.AddWithValue("@id_venta", idVentaGenerado);
                                cmdDetalle.Parameters.AddWithValue("@id_producto", idProducto);
                                cmdDetalle.Parameters.AddWithValue("@cantidad", cantidad);
                                cmdDetalle.Parameters.AddWithValue("@precio_venta", precioVenta);
                                cmdDetalle.Parameters.AddWithValue("@descuento", descuento);
                                cmdDetalle.Parameters.AddWithValue("@subtotal", subtotal);
                                cmdDetalle.ExecuteNonQuery();
                            }
                            using (SqlCommand cmdStock = new SqlCommand(queryRestarStock, conexion, transaccion))
                            {
                                cmdStock.Parameters.AddWithValue("@cantidad", cantidad);
                                cmdStock.Parameters.AddWithValue("@id_producto", idProducto);
                                cmdStock.ExecuteNonQuery();
                            }
                        }
                    }
                    transaccion.Commit();
                    MessageBox.Show("Venta registrada correctamente y stock actualizado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarConfiguracionInicial();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    MessageBox.Show("Error al registrar la venta: " + ex.Message, "Aviso / Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void LimpiarFormulario()
        {
            txtCodigo.Clear();
            txtSerie.Clear();
            txtNumeroComprobante.Clear();
            txtSubtotal.Text = "0.00";
            txtIgv.Text = "0.00";
            txtTotal.Text = "0.00";
            if (cmbCliente.Items.Count > 0) cmbCliente.SelectedIndex = -1;
            if (cmbTipoComprobante.Items.Count > 0) cmbTipoComprobante.SelectedIndex = 0;
            dgvDetalleVenta.Rows.Clear();
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
        
    }
}
