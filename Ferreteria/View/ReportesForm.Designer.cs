namespace Ferreteria.View
{
    partial class ReportesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportesForm));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            imageList1 = new ImageList(components);
            btnRepVentas = new Button();
            btnRepCompras = new Button();
            btnRepProductos = new Button();
            btnRepInventario = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnRepStockBajo = new Button();
            btnRepVentasFecha = new Button();
            btnRepComprasProveedo = new Button();
            btnRepVentasUsuario = new Button();
            grpFiltroFechas = new GroupBox();
            btnGenerarInforme = new Button();
            dtpHasta = new DateTimePicker();
            dtpDesde = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            grpVistaPrevia = new GroupBox();
            btnImprimirReporte = new Button();
            dgvVistaPrevia = new DataGridView();
            lblMensajeVacio = new Label();
            picGrafico = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpFiltroFechas.SuspendLayout();
            grpVistaPrevia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picGrafico).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(7, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(45, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 29;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(49, 9);
            label1.Name = "label1";
            label1.Size = new Size(100, 30);
            label1.TabIndex = 28;
            label1.Text = "Reportes";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "0.png");
            imageList1.Images.SetKeyName(1, "1.png");
            imageList1.Images.SetKeyName(2, "2.png");
            imageList1.Images.SetKeyName(3, "3.png");
            imageList1.Images.SetKeyName(4, "4.png");
            imageList1.Images.SetKeyName(5, "5.png");
            imageList1.Images.SetKeyName(6, "6.png");
            imageList1.Images.SetKeyName(7, "7.png");
            // 
            // btnRepVentas
            // 
            btnRepVentas.BackColor = Color.Gainsboro;
            btnRepVentas.FlatAppearance.BorderSize = 0;
            btnRepVentas.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnRepVentas.FlatStyle = FlatStyle.Flat;
            btnRepVentas.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRepVentas.ForeColor = Color.Black;
            btnRepVentas.ImageAlign = ContentAlignment.MiddleLeft;
            btnRepVentas.ImageIndex = 0;
            btnRepVentas.ImageList = imageList1;
            btnRepVentas.Location = new Point(12, 96);
            btnRepVentas.Name = "btnRepVentas";
            btnRepVentas.Padding = new Padding(5, 0, 0, 0);
            btnRepVentas.Size = new Size(227, 45);
            btnRepVentas.TabIndex = 33;
            btnRepVentas.Text = " Reporte de Ventas";
            btnRepVentas.TextAlign = ContentAlignment.MiddleLeft;
            btnRepVentas.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRepVentas.UseVisualStyleBackColor = false;
            // 
            // btnRepCompras
            // 
            btnRepCompras.BackColor = Color.Gainsboro;
            btnRepCompras.FlatAppearance.BorderSize = 0;
            btnRepCompras.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnRepCompras.FlatStyle = FlatStyle.Flat;
            btnRepCompras.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRepCompras.ForeColor = Color.Black;
            btnRepCompras.ImageAlign = ContentAlignment.MiddleLeft;
            btnRepCompras.ImageIndex = 1;
            btnRepCompras.ImageList = imageList1;
            btnRepCompras.Location = new Point(12, 147);
            btnRepCompras.Name = "btnRepCompras";
            btnRepCompras.Padding = new Padding(5, 0, 0, 0);
            btnRepCompras.Size = new Size(227, 45);
            btnRepCompras.TabIndex = 32;
            btnRepCompras.Text = " Reporte de compras";
            btnRepCompras.TextAlign = ContentAlignment.MiddleLeft;
            btnRepCompras.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRepCompras.UseVisualStyleBackColor = false;
            // 
            // btnRepProductos
            // 
            btnRepProductos.BackColor = Color.Gainsboro;
            btnRepProductos.FlatAppearance.BorderSize = 0;
            btnRepProductos.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnRepProductos.FlatStyle = FlatStyle.Flat;
            btnRepProductos.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRepProductos.ForeColor = Color.Black;
            btnRepProductos.ImageAlign = ContentAlignment.MiddleLeft;
            btnRepProductos.ImageKey = "2.png";
            btnRepProductos.ImageList = imageList1;
            btnRepProductos.Location = new Point(12, 198);
            btnRepProductos.Name = "btnRepProductos";
            btnRepProductos.Padding = new Padding(5, 0, 0, 0);
            btnRepProductos.Size = new Size(227, 45);
            btnRepProductos.TabIndex = 31;
            btnRepProductos.Text = " Reporte de productos";
            btnRepProductos.TextAlign = ContentAlignment.MiddleLeft;
            btnRepProductos.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRepProductos.UseVisualStyleBackColor = false;
            // 
            // btnRepInventario
            // 
            btnRepInventario.BackColor = Color.Gainsboro;
            btnRepInventario.FlatAppearance.BorderSize = 0;
            btnRepInventario.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnRepInventario.FlatStyle = FlatStyle.Flat;
            btnRepInventario.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRepInventario.ForeColor = Color.Black;
            btnRepInventario.ImageAlign = ContentAlignment.MiddleLeft;
            btnRepInventario.ImageIndex = 3;
            btnRepInventario.ImageList = imageList1;
            btnRepInventario.Location = new Point(12, 249);
            btnRepInventario.Name = "btnRepInventario";
            btnRepInventario.Padding = new Padding(5, 0, 0, 0);
            btnRepInventario.Size = new Size(227, 45);
            btnRepInventario.TabIndex = 30;
            btnRepInventario.Text = " Reporte de inventario";
            btnRepInventario.TextAlign = ContentAlignment.MiddleLeft;
            btnRepInventario.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRepInventario.UseVisualStyleBackColor = false;
            // 
            // btnRepStockBajo
            // 
            btnRepStockBajo.BackColor = Color.Gainsboro;
            btnRepStockBajo.FlatAppearance.BorderSize = 0;
            btnRepStockBajo.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnRepStockBajo.FlatStyle = FlatStyle.Flat;
            btnRepStockBajo.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRepStockBajo.ForeColor = Color.Black;
            btnRepStockBajo.ImageAlign = ContentAlignment.MiddleLeft;
            btnRepStockBajo.ImageIndex = 4;
            btnRepStockBajo.ImageList = imageList1;
            btnRepStockBajo.Location = new Point(255, 96);
            btnRepStockBajo.Name = "btnRepStockBajo";
            btnRepStockBajo.Padding = new Padding(5, 0, 0, 0);
            btnRepStockBajo.Size = new Size(295, 45);
            btnRepStockBajo.TabIndex = 37;
            btnRepStockBajo.Text = " Productos con Stock Bajo";
            btnRepStockBajo.TextAlign = ContentAlignment.MiddleLeft;
            btnRepStockBajo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRepStockBajo.UseVisualStyleBackColor = false;
            // 
            // btnRepVentasFecha
            // 
            btnRepVentasFecha.BackColor = Color.Gainsboro;
            btnRepVentasFecha.FlatAppearance.BorderSize = 0;
            btnRepVentasFecha.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnRepVentasFecha.FlatStyle = FlatStyle.Flat;
            btnRepVentasFecha.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRepVentasFecha.ForeColor = Color.Black;
            btnRepVentasFecha.ImageAlign = ContentAlignment.MiddleLeft;
            btnRepVentasFecha.ImageIndex = 5;
            btnRepVentasFecha.ImageList = imageList1;
            btnRepVentasFecha.Location = new Point(255, 147);
            btnRepVentasFecha.Name = "btnRepVentasFecha";
            btnRepVentasFecha.Padding = new Padding(5, 0, 0, 0);
            btnRepVentasFecha.Size = new Size(295, 45);
            btnRepVentasFecha.TabIndex = 36;
            btnRepVentasFecha.Text = " Ventas por Fecha";
            btnRepVentasFecha.TextAlign = ContentAlignment.MiddleLeft;
            btnRepVentasFecha.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRepVentasFecha.UseVisualStyleBackColor = false;
            // 
            // btnRepComprasProveedo
            // 
            btnRepComprasProveedo.BackColor = Color.Gainsboro;
            btnRepComprasProveedo.FlatAppearance.BorderSize = 0;
            btnRepComprasProveedo.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnRepComprasProveedo.FlatStyle = FlatStyle.Flat;
            btnRepComprasProveedo.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRepComprasProveedo.ForeColor = Color.Black;
            btnRepComprasProveedo.ImageAlign = ContentAlignment.MiddleLeft;
            btnRepComprasProveedo.ImageKey = "6.png";
            btnRepComprasProveedo.ImageList = imageList1;
            btnRepComprasProveedo.Location = new Point(255, 198);
            btnRepComprasProveedo.Name = "btnRepComprasProveedo";
            btnRepComprasProveedo.Padding = new Padding(5, 0, 0, 0);
            btnRepComprasProveedo.Size = new Size(295, 45);
            btnRepComprasProveedo.TabIndex = 35;
            btnRepComprasProveedo.Text = " Compras por Proveedor";
            btnRepComprasProveedo.TextAlign = ContentAlignment.MiddleLeft;
            btnRepComprasProveedo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRepComprasProveedo.UseVisualStyleBackColor = false;
            // 
            // btnRepVentasUsuario
            // 
            btnRepVentasUsuario.BackColor = Color.Gainsboro;
            btnRepVentasUsuario.FlatAppearance.BorderSize = 0;
            btnRepVentasUsuario.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnRepVentasUsuario.FlatStyle = FlatStyle.Flat;
            btnRepVentasUsuario.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRepVentasUsuario.ForeColor = Color.Black;
            btnRepVentasUsuario.ImageAlign = ContentAlignment.MiddleLeft;
            btnRepVentasUsuario.ImageIndex = 7;
            btnRepVentasUsuario.ImageList = imageList1;
            btnRepVentasUsuario.Location = new Point(255, 249);
            btnRepVentasUsuario.Name = "btnRepVentasUsuario";
            btnRepVentasUsuario.Padding = new Padding(5, 0, 0, 0);
            btnRepVentasUsuario.Size = new Size(295, 45);
            btnRepVentasUsuario.TabIndex = 34;
            btnRepVentasUsuario.Text = " Ventas por Usuario";
            btnRepVentasUsuario.TextAlign = ContentAlignment.MiddleLeft;
            btnRepVentasUsuario.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRepVentasUsuario.UseVisualStyleBackColor = false;
            // 
            // grpFiltroFechas
            // 
            grpFiltroFechas.Controls.Add(btnGenerarInforme);
            grpFiltroFechas.Controls.Add(dtpHasta);
            grpFiltroFechas.Controls.Add(dtpDesde);
            grpFiltroFechas.Controls.Add(label2);
            grpFiltroFechas.Controls.Add(label3);
            grpFiltroFechas.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpFiltroFechas.Location = new Point(556, 92);
            grpFiltroFechas.Name = "grpFiltroFechas";
            grpFiltroFechas.Size = new Size(220, 225);
            grpFiltroFechas.TabIndex = 38;
            grpFiltroFechas.TabStop = false;
            grpFiltroFechas.Text = "Filtro de fechas";
            grpFiltroFechas.Visible = false;
            // 
            // btnGenerarInforme
            // 
            btnGenerarInforme.BackColor = Color.DodgerBlue;
            btnGenerarInforme.FlatStyle = FlatStyle.Flat;
            btnGenerarInforme.ForeColor = Color.White;
            btnGenerarInforme.Location = new Point(28, 129);
            btnGenerarInforme.Name = "btnGenerarInforme";
            btnGenerarInforme.Size = new Size(150, 31);
            btnGenerarInforme.TabIndex = 47;
            btnGenerarInforme.Text = "Generar Informe";
            btnGenerarInforme.UseVisualStyleBackColor = false;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(73, 82);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(96, 27);
            dtpHasta.TabIndex = 46;
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(73, 39);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(96, 27);
            dtpDesde.TabIndex = 45;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(19, 89);
            label2.Name = "label2";
            label2.Size = new Size(44, 17);
            label2.TabIndex = 44;
            label2.Text = "Hasta:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 46);
            label3.Name = "label3";
            label3.Size = new Size(48, 17);
            label3.TabIndex = 43;
            label3.Text = "Desde:";
            // 
            // grpVistaPrevia
            // 
            grpVistaPrevia.Controls.Add(picGrafico);
            grpVistaPrevia.Controls.Add(btnImprimirReporte);
            grpVistaPrevia.Controls.Add(dgvVistaPrevia);
            grpVistaPrevia.Controls.Add(lblMensajeVacio);
            grpVistaPrevia.Location = new Point(782, 96);
            grpVistaPrevia.Name = "grpVistaPrevia";
            grpVistaPrevia.Size = new Size(271, 353);
            grpVistaPrevia.TabIndex = 39;
            grpVistaPrevia.TabStop = false;
            grpVistaPrevia.Text = "Reporte generado";
            // 
            // btnImprimirReporte
            // 
            btnImprimirReporte.BackColor = Color.DodgerBlue;
            btnImprimirReporte.FlatStyle = FlatStyle.Flat;
            btnImprimirReporte.ForeColor = Color.White;
            btnImprimirReporte.Location = new Point(176, 321);
            btnImprimirReporte.Name = "btnImprimirReporte";
            btnImprimirReporte.Size = new Size(95, 26);
            btnImprimirReporte.TabIndex = 48;
            btnImprimirReporte.Text = "Imprimir";
            btnImprimirReporte.UseVisualStyleBackColor = false;
            btnImprimirReporte.Visible = false;
            // 
            // dgvVistaPrevia
            // 
            dgvVistaPrevia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVistaPrevia.Location = new Point(8, 184);
            dgvVistaPrevia.Name = "dgvVistaPrevia";
            dgvVistaPrevia.Size = new Size(259, 131);
            dgvVistaPrevia.TabIndex = 1;
            dgvVistaPrevia.Visible = false;
            // 
            // lblMensajeVacio
            // 
            lblMensajeVacio.AutoSize = true;
            lblMensajeVacio.Location = new Point(3, 19);
            lblMensajeVacio.Name = "lblMensajeVacio";
            lblMensajeVacio.Size = new Size(243, 15);
            lblMensajeVacio.TabIndex = 0;
            lblMensajeVacio.Text = "Seleccione un reporte para ver la vista previa.";
            // 
            // picGrafico
            // 
            picGrafico.Location = new Point(9, 37);
            picGrafico.Name = "picGrafico";
            picGrafico.Size = new Size(257, 141);
            picGrafico.TabIndex = 49;
            picGrafico.TabStop = false;
            picGrafico.Visible = false;
            // 
            // ReportesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1068, 461);
            Controls.Add(grpVistaPrevia);
            Controls.Add(grpFiltroFechas);
            Controls.Add(btnRepStockBajo);
            Controls.Add(btnRepVentasFecha);
            Controls.Add(btnRepComprasProveedo);
            Controls.Add(btnRepVentasUsuario);
            Controls.Add(btnRepVentas);
            Controls.Add(btnRepCompras);
            Controls.Add(btnRepProductos);
            Controls.Add(btnRepInventario);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "ReportesForm";
            Text = "Reportes";
            Load += ReportesForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpFiltroFechas.ResumeLayout(false);
            grpFiltroFechas.PerformLayout();
            grpVistaPrevia.ResumeLayout(false);
            grpVistaPrevia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).EndInit();
            ((System.ComponentModel.ISupportInitialize)picGrafico).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private ImageList imageList1;
        private Button btnRepVentas;
        private Button btnRepCompras;
        private Button btnRepProductos;
        private Button btnRepInventario;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnRepStockBajo;
        private Button btnRepVentasFecha;
        private Button btnRepComprasProveedo;
        private Button btnRepVentasUsuario;
        private GroupBox grpFiltroFechas;
        private DateTimePicker dtpHasta;
        private DateTimePicker dtpDesde;
        private Label label2;
        private Label label3;
        private Button btnGenerarInforme;
        private GroupBox grpVistaPrevia;
        private Label lblMensajeVacio;
        private Button btnImprimirReporte;
        private DataGridView dgvVistaPrevia;
        private PictureBox picGrafico;
    }
}