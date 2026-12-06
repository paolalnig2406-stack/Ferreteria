namespace Ferreteria.View
{
    partial class DetalleVentasForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DetalleVentasForm));
            pictureBox1 = new PictureBox();
            labelClientes = new Label();
            label2 = new Label();
            label1 = new Label();
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            label3 = new Label();
            cmbCliente = new ComboBox();
            btnBuscar = new Button();
            dgvDetalleVentas = new DataGridView();
            btnVerDetalle = new Button();
            btnImprimir = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVentas).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(45, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 38;
            pictureBox1.TabStop = false;
            // 
            // labelClientes
            // 
            labelClientes.AutoSize = true;
            labelClientes.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelClientes.ForeColor = Color.FromArgb(0, 0, 64);
            labelClientes.Location = new Point(54, 16);
            labelClientes.Name = "labelClientes";
            labelClientes.Size = new Size(182, 30);
            labelClientes.TabIndex = 37;
            labelClientes.Text = "Detalle de Ventas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 72);
            label2.Name = "label2";
            label2.Size = new Size(48, 17);
            label2.TabIndex = 39;
            label2.Text = "Desde:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(192, 70);
            label1.Name = "label1";
            label1.Size = new Size(44, 17);
            label1.TabIndex = 40;
            label1.Text = "Hasta:";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(66, 66);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(96, 23);
            dtpDesde.TabIndex = 41;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(242, 66);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(96, 23);
            dtpHasta.TabIndex = 42;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(376, 70);
            label3.Name = "label3";
            label3.Size = new Size(50, 17);
            label3.TabIndex = 43;
            label3.Text = "Cliente:";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(432, 66);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(121, 23);
            cmbCliente.TabIndex = 44;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.DodgerBlue;
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(570, 61);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(76, 31);
            btnBuscar.TabIndex = 45;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // dgvDetalleVentas
            // 
            dgvDetalleVentas.AllowUserToAddRows = false;
            dgvDetalleVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleVentas.BackgroundColor = SystemColors.ButtonHighlight;
            dgvDetalleVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleVentas.Location = new Point(12, 112);
            dgvDetalleVentas.Name = "dgvDetalleVentas";
            dgvDetalleVentas.ReadOnly = true;
            dgvDetalleVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleVentas.Size = new Size(633, 244);
            dgvDetalleVentas.TabIndex = 46;
            // 
            // btnVerDetalle
            // 
            btnVerDetalle.BackColor = Color.DodgerBlue;
            btnVerDetalle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVerDetalle.ForeColor = Color.White;
            btnVerDetalle.Location = new Point(146, 379);
            btnVerDetalle.Name = "btnVerDetalle";
            btnVerDetalle.Size = new Size(90, 33);
            btnVerDetalle.TabIndex = 47;
            btnVerDetalle.Text = "Ver detalle";
            btnVerDetalle.UseVisualStyleBackColor = false;
            // 
            // btnImprimir
            // 
            btnImprimir.BackColor = Color.Gray;
            btnImprimir.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnImprimir.ForeColor = Color.White;
            btnImprimir.Location = new Point(376, 378);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(102, 34);
            btnImprimir.TabIndex = 48;
            btnImprimir.Text = "Imprimir";
            btnImprimir.UseVisualStyleBackColor = false;
            btnImprimir.Click += button1_Click;
            // 
            // DetalleVentasForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(657, 451);
            Controls.Add(btnImprimir);
            Controls.Add(btnVerDetalle);
            Controls.Add(dgvDetalleVentas);
            Controls.Add(btnBuscar);
            Controls.Add(cmbCliente);
            Controls.Add(label3);
            Controls.Add(dtpHasta);
            Controls.Add(dtpDesde);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(labelClientes);
            Name = "DetalleVentasForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Detalle de Ventas";
            Load += DetalleVentasForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label labelClientes;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private Label label3;
        private ComboBox cmbCliente;
        private Button btnBuscar;
        private DataGridView dgvDetalleVentas;
        private Button btnVerDetalle;
        private Button btnImprimir;
    }
}