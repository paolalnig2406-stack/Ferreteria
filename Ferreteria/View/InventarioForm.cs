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
    public partial class InventarioForm : Form
    {
        private readonly string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Ferreteria;Integrated Security=True;Encrypt=False;";

        public InventarioForm()
        {
            InitializeComponent();
            // Conectamos los eventos directamente para evitar errores en el diseñador
            this.Load += InventarioForm_Load;
            btnBuscar.Click += btnBuscar_Click;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            dgvInventario.CellFormatting += dgvInventario_CellFormatting;
        }

        private void InventarioForm_Load(object sender, EventArgs e)
        {
            CargarInventario();
        }

        // =========================================================================
        // 1. CARGAR INVENTARIO (Calculando Entradas, Salidas, Stock y Estado)
        // =========================================================================
        private void CargarInventario(string filtro = "")
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();

                    string query = @"
                        SELECT 
                            p.id_producto AS [Código],
                            p.nombre AS [Producto],
                            ISNULL(c.nombre, 'Sin categoría') AS [Categoría],
                            ISNULL((SELECT SUM(dc.cantidad) FROM dbo.detalle_compras dc WHERE dc.id_producto = p.id_producto), 0) AS [Entrada],
                            ISNULL((SELECT SUM(dv.cantidad) FROM dbo.detalle_ventas dv WHERE dv.id_producto = p.id_producto), 0) AS [Salida],
                            p.stock AS [Stock],
                            p.stock_minimo AS [Stock min.],
                             CASE 
                                WHEN p.stock <= 3 THEN 'Stock bajo'
                                ELSE 'Stock disponible'
                            END AS [Estado]
                        FROM dbo.productos p
                        LEFT JOIN dbo.categorias c ON p.id_categoria = c.id_categoria
                        WHERE (p.nombre LIKE @filtro OR p.id_producto LIKE @filtro OR c.nombre LIKE @filtro)
                        ORDER BY p.id_producto ASC";

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@filtro", "%" + filtro.Trim() + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvInventario.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar el inventario: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =========================================================================
        // 2. BUSCADOR (Al hacer clic en la lupa o al escribir en la caja)
        // =========================================================================
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarInventario(txtBuscar.Text);
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarInventario(txtBuscar.Text);
        }

        // =========================================================================
        // 3. PINTAR ESTADO EN VERDE O ROJO AUTOMÁTICAMENTE
        // =========================================================================
        private void dgvInventario_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInventario.Columns[e.ColumnIndex].Name == "Estado" && e.Value != null)
            {
                string estado = e.Value.ToString();

                e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (estado == "Stock disponible")
                {
                    e.CellStyle.BackColor = Color.SeaGreen;
                    e.CellStyle.SelectionBackColor = Color.SeaGreen;
                }
                else if (estado == "Stock bajo")
                {
                    e.CellStyle.BackColor = Color.Crimson;
                    e.CellStyle.SelectionBackColor = Color.Crimson;
                }
            }
        }
    }
}
