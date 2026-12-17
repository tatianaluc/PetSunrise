namespace DAM2_DI_PetSunrise_DeLuca_Tatiana
{
    partial class formVentas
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label idVentaLabel;
            System.Windows.Forms.Label idClienteLabel;
            System.Windows.Forms.Label fechaVentaLabel;
            System.Windows.Forms.Label metodoPagoLabel;
            System.Windows.Forms.Label descuentoLabel;
            System.Windows.Forms.Label taxLabel;
            System.Windows.Forms.Label notasLabel;
            System.Windows.Forms.Label importeBaseLabel;
            System.Windows.Forms.Label importeTotalLabel;
            System.Windows.Forms.Label direccionVentaLabel;
            System.Windows.Forms.Label dniClienteLabel;
            System.Windows.Forms.Label estadoLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formVentas));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.petSunriseDBDataSet = new DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSet();
            this.ventasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ventasTableAdapter = new DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSetTableAdapters.VentasTableAdapter();
            this.tableAdapterManager = new DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSetTableAdapters.TableAdapterManager();
            this.detalleVentasTableAdapter = new DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSetTableAdapters.DetalleVentasTableAdapter();
            this.gbVentas = new System.Windows.Forms.GroupBox();
            this.btnVentaOk = new System.Windows.Forms.Button();
            this.btnVentaCancel = new System.Windows.Forms.Button();
            this.pnlCamposMaestro = new System.Windows.Forms.Panel();
            this.importeTotalTextBox = new System.Windows.Forms.TextBox();
            this.direccionVentaTextBox = new System.Windows.Forms.TextBox();
            this.descuentoNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.dniClienteTextBox = new System.Windows.Forms.TextBox();
            this.metodoPagoComboBox = new System.Windows.Forms.ComboBox();
            this.estadoComboBox = new System.Windows.Forms.ComboBox();
            this.taxNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.idClienteComboBox = new System.Windows.Forms.ComboBox();
            this.clientesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.idVentaLabel1 = new System.Windows.Forms.Label();
            this.notasTextBox = new System.Windows.Forms.TextBox();
            this.fechaVentaDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.importeBaseTextBox = new System.Windows.Forms.TextBox();
            this.grpDetalle = new System.Windows.Forms.GroupBox();
            this.btnTerminar = new System.Windows.Forms.Button();
            this.btnLineaOk = new System.Windows.Forms.Button();
            this.btnLineaCancel = new System.Windows.Forms.Button();
            this.bnDetalle = new System.Windows.Forms.BindingNavigator(this.components);
            this.detalleVentasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tsbDPrimero = new System.Windows.Forms.ToolStripButton();
            this.tsbDAnterior = new System.Windows.Forms.ToolStripButton();
            this.tsbDSiguiente = new System.Windows.Forms.ToolStripButton();
            this.tsbDUltimo = new System.Windows.Forms.ToolStripButton();
            this.tsDetalle = new System.Windows.Forms.ToolStrip();
            this.tsbDNuevo = new System.Windows.Forms.ToolStripButton();
            this.tsbDEditar = new System.Windows.Forms.ToolStripButton();
            this.tsbDEliminar = new System.Windows.Forms.ToolStripButton();
            this.pnlLinea = new System.Windows.Forms.Panel();
            this.picProducto = new System.Windows.Forms.PictureBox();
            this.fKProductosCategoriasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.categoriasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.lblCategoriaTxt = new System.Windows.Forms.Label();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.lblProductoTxt = new System.Windows.Forms.Label();
            this.cboProducto = new System.Windows.Forms.ComboBox();
            this.lblCantidadTxt = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.lblMarcaTxt = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblPrecioTxt = new System.Windows.Forms.Label();
            this.txtPrecioUnitario = new System.Windows.Forms.TextBox();
            this.lblEur3 = new System.Windows.Forms.Label();
            this.lblTotalLineaTxt = new System.Windows.Forms.Label();
            this.txtTotalLinea = new System.Windows.Forms.TextBox();
            this.lblEur4 = new System.Windows.Forms.Label();
            this.dgvLineas = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProducto = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.productosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colMarca = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSuperior = new System.Windows.Forms.Panel();
            this.grpBusqueda = new System.Windows.Forms.GroupBox();
            this.cboBuscarPor = new System.Windows.Forms.ComboBox();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.tsAcciones = new System.Windows.Forms.ToolStrip();
            this.tsbNuevo = new System.Windows.Forms.ToolStripButton();
            this.tsbEditar = new System.Windows.Forms.ToolStripButton();
            this.tsbEliminar = new System.Windows.Forms.ToolStripButton();
            this.tsSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.tsbGuardar = new System.Windows.Forms.ToolStripButton();
            this.tsbImprimir = new System.Windows.Forms.ToolStripButton();
            this.bnVentas = new System.Windows.Forms.BindingNavigator(this.components);
            this.lblTotalVentas = new System.Windows.Forms.ToolStripLabel();
            this.tsbPrimero = new System.Windows.Forms.ToolStripButton();
            this.tsbAnterior = new System.Windows.Forms.ToolStripButton();
            this.lblVentaTxt = new System.Windows.Forms.ToolStripLabel();
            this.txtPosicion = new System.Windows.Forms.ToolStripTextBox();
            this.tsbSiguiente = new System.Windows.Forms.ToolStripButton();
            this.tsbUltimo = new System.Windows.Forms.ToolStripButton();
            this.petSunriseDBDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.categoriasTableAdapter = new DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSetTableAdapters.CategoriasTableAdapter();
            this.productosTableAdapter = new DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSetTableAdapters.ProductosTableAdapter();
            this.clientesTableAdapter = new DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSetTableAdapters.ClientesTableAdapter();
            this.proveedoresTableAdapter = new DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSetTableAdapters.ProveedoresTableAdapter();
            this.empleadosTableAdapter = new DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSetTableAdapters.EmpleadosTableAdapter();
            this.btnVolver = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            idVentaLabel = new System.Windows.Forms.Label();
            idClienteLabel = new System.Windows.Forms.Label();
            fechaVentaLabel = new System.Windows.Forms.Label();
            metodoPagoLabel = new System.Windows.Forms.Label();
            descuentoLabel = new System.Windows.Forms.Label();
            taxLabel = new System.Windows.Forms.Label();
            notasLabel = new System.Windows.Forms.Label();
            importeBaseLabel = new System.Windows.Forms.Label();
            importeTotalLabel = new System.Windows.Forms.Label();
            direccionVentaLabel = new System.Windows.Forms.Label();
            dniClienteLabel = new System.Windows.Forms.Label();
            estadoLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.petSunriseDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ventasBindingSource)).BeginInit();
            this.gbVentas.SuspendLayout();
            this.pnlCamposMaestro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.descuentoNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.taxNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientesBindingSource)).BeginInit();
            this.grpDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bnDetalle)).BeginInit();
            this.bnDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.detalleVentasBindingSource)).BeginInit();
            this.tsDetalle.SuspendLayout();
            this.pnlLinea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProducto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKProductosCategoriasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLineas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productosBindingSource)).BeginInit();
            this.pnlSuperior.SuspendLayout();
            this.grpBusqueda.SuspendLayout();
            this.tsAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bnVentas)).BeginInit();
            this.bnVentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.petSunriseDBDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // idVentaLabel
            // 
            idVentaLabel.AutoSize = true;
            idVentaLabel.Location = new System.Drawing.Point(14, 14);
            idVentaLabel.Name = "idVentaLabel";
            idVentaLabel.Size = new System.Drawing.Size(84, 17);
            idVentaLabel.TabIndex = 32;
            idVentaLabel.Text = "Nº de venta:";
            // 
            // idClienteLabel
            // 
            idClienteLabel.AutoSize = true;
            idClienteLabel.Location = new System.Drawing.Point(14, 46);
            idClienteLabel.Name = "idClienteLabel";
            idClienteLabel.Size = new System.Drawing.Size(52, 17);
            idClienteLabel.TabIndex = 34;
            idClienteLabel.Text = "Cliente:";
            // 
            // fechaVentaLabel
            // 
            fechaVentaLabel.AutoSize = true;
            fechaVentaLabel.Location = new System.Drawing.Point(14, 143);
            fechaVentaLabel.Name = "fechaVentaLabel";
            fechaVentaLabel.Size = new System.Drawing.Size(103, 17);
            fechaVentaLabel.TabIndex = 36;
            fechaVentaLabel.Text = "Fecha de venta:";
            // 
            // metodoPagoLabel
            // 
            metodoPagoLabel.AutoSize = true;
            metodoPagoLabel.Location = new System.Drawing.Point(520, 8);
            metodoPagoLabel.Name = "metodoPagoLabel";
            metodoPagoLabel.Size = new System.Drawing.Size(110, 34);
            metodoPagoLabel.TabIndex = 38;
            metodoPagoLabel.Text = "Método de pago\r\nhabitual:";
            // 
            // descuentoLabel
            // 
            descuentoLabel.AutoSize = true;
            descuentoLabel.Location = new System.Drawing.Point(520, 83);
            descuentoLabel.Name = "descuentoLabel";
            descuentoLabel.Size = new System.Drawing.Size(98, 17);
            descuentoLabel.TabIndex = 40;
            descuentoLabel.Text = "Descuento (%):";
            // 
            // taxLabel
            // 
            taxLabel.AutoSize = true;
            taxLabel.Location = new System.Drawing.Point(520, 115);
            taxLabel.Name = "taxLabel";
            taxLabel.Size = new System.Drawing.Size(98, 17);
            taxLabel.TabIndex = 42;
            taxLabel.Text = "Impuestos (%):";
            // 
            // notasLabel
            // 
            notasLabel.AutoSize = true;
            notasLabel.Location = new System.Drawing.Point(14, 175);
            notasLabel.Name = "notasLabel";
            notasLabel.Size = new System.Drawing.Size(47, 17);
            notasLabel.TabIndex = 44;
            notasLabel.Text = "Notas:";
            // 
            // importeBaseLabel
            // 
            importeBaseLabel.AutoSize = true;
            importeBaseLabel.Location = new System.Drawing.Point(520, 147);
            importeBaseLabel.Name = "importeBaseLabel";
            importeBaseLabel.Size = new System.Drawing.Size(72, 17);
            importeBaseLabel.TabIndex = 46;
            importeBaseLabel.Text = "Total base:";
            // 
            // importeTotalLabel
            // 
            importeTotalLabel.AutoSize = true;
            importeTotalLabel.Location = new System.Drawing.Point(520, 179);
            importeTotalLabel.Name = "importeTotalLabel";
            importeTotalLabel.Size = new System.Drawing.Size(72, 17);
            importeTotalLabel.TabIndex = 48;
            importeTotalLabel.Text = "Total neto:";
            // 
            // direccionVentaLabel
            // 
            direccionVentaLabel.AutoSize = true;
            direccionVentaLabel.Location = new System.Drawing.Point(14, 111);
            direccionVentaLabel.Name = "direccionVentaLabel";
            direccionVentaLabel.Size = new System.Drawing.Size(123, 17);
            direccionVentaLabel.TabIndex = 50;
            direccionVentaLabel.Text = "Dirección de venta:";
            // 
            // dniClienteLabel
            // 
            dniClienteLabel.AutoSize = true;
            dniClienteLabel.Location = new System.Drawing.Point(14, 79);
            dniClienteLabel.Name = "dniClienteLabel";
            dniClienteLabel.Size = new System.Drawing.Size(96, 17);
            dniClienteLabel.TabIndex = 52;
            dniClienteLabel.Text = "DNI de cliente:";
            // 
            // estadoLabel
            // 
            estadoLabel.AutoSize = true;
            estadoLabel.Location = new System.Drawing.Point(520, 51);
            estadoLabel.Name = "estadoLabel";
            estadoLabel.Size = new System.Drawing.Size(123, 17);
            estadoLabel.TabIndex = 54;
            estadoLabel.Text = "Estado de la venta:";
            // 
            // petSunriseDBDataSet
            // 
            this.petSunriseDBDataSet.DataSetName = "PetSunriseDBDataSet";
            this.petSunriseDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ventasBindingSource
            // 
            this.ventasBindingSource.DataMember = "Ventas";
            this.ventasBindingSource.DataSource = this.petSunriseDBDataSet;
            // 
            // ventasTableAdapter
            // 
            this.ventasTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriasTableAdapter = null;
            this.tableAdapterManager.ClientesTableAdapter = null;
            this.tableAdapterManager.ComprasTableAdapter = null;
            this.tableAdapterManager.DetalleComprasTableAdapter = null;
            this.tableAdapterManager.DetalleVentasTableAdapter = this.detalleVentasTableAdapter;
            this.tableAdapterManager.EmpleadosTableAdapter = null;
            this.tableAdapterManager.MascotasTableAdapter = null;
            this.tableAdapterManager.ProductosTableAdapter = null;
            this.tableAdapterManager.ProveedoresTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = DAM2_DI_PetSunrise_DeLuca_Tatiana.PetSunriseDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.VentasTableAdapter = this.ventasTableAdapter;
            // 
            // detalleVentasTableAdapter
            // 
            this.detalleVentasTableAdapter.ClearBeforeFill = true;
            // 
            // gbVentas
            // 
            this.gbVentas.Controls.Add(this.btnVentaOk);
            this.gbVentas.Controls.Add(this.btnVentaCancel);
            this.gbVentas.Controls.Add(this.pnlCamposMaestro);
            this.gbVentas.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbVentas.ForeColor = System.Drawing.Color.Maroon;
            this.gbVentas.Location = new System.Drawing.Point(12, 82);
            this.gbVentas.Name = "gbVentas";
            this.gbVentas.Size = new System.Drawing.Size(1076, 292);
            this.gbVentas.TabIndex = 31;
            this.gbVentas.TabStop = false;
            this.gbVentas.Text = "Datos de la venta";
            // 
            // btnVentaOk
            // 
            this.btnVentaOk.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.btnVentaOk.Image = global::DAM2_DI_PetSunrise_DeLuca_Tatiana.Properties.Resources.ok;
            this.btnVentaOk.Location = new System.Drawing.Point(934, 233);
            this.btnVentaOk.Name = "btnVentaOk";
            this.btnVentaOk.Size = new System.Drawing.Size(56, 53);
            this.btnVentaOk.TabIndex = 2;
            this.toolTip1.SetToolTip(this.btnVentaOk, "Aceptar cambios");
            this.btnVentaOk.UseVisualStyleBackColor = true;
            this.btnVentaOk.Click += new System.EventHandler(this.btnVentaOk_Click);
            // 
            // btnVentaCancel
            // 
            this.btnVentaCancel.Image = global::DAM2_DI_PetSunrise_DeLuca_Tatiana.Properties.Resources.cancel;
            this.btnVentaCancel.Location = new System.Drawing.Point(1012, 233);
            this.btnVentaCancel.Name = "btnVentaCancel";
            this.btnVentaCancel.Size = new System.Drawing.Size(56, 53);
            this.btnVentaCancel.TabIndex = 1;
            this.toolTip1.SetToolTip(this.btnVentaCancel, "Cancelar cambios");
            this.btnVentaCancel.UseVisualStyleBackColor = true;
            this.btnVentaCancel.Click += new System.EventHandler(this.btnVentaCancel_Click);
            // 
            // pnlCamposMaestro
            // 
            this.pnlCamposMaestro.Controls.Add(importeTotalLabel);
            this.pnlCamposMaestro.Controls.Add(taxLabel);
            this.pnlCamposMaestro.Controls.Add(this.importeTotalTextBox);
            this.pnlCamposMaestro.Controls.Add(descuentoLabel);
            this.pnlCamposMaestro.Controls.Add(direccionVentaLabel);
            this.pnlCamposMaestro.Controls.Add(metodoPagoLabel);
            this.pnlCamposMaestro.Controls.Add(this.direccionVentaTextBox);
            this.pnlCamposMaestro.Controls.Add(this.descuentoNumericUpDown);
            this.pnlCamposMaestro.Controls.Add(dniClienteLabel);
            this.pnlCamposMaestro.Controls.Add(idVentaLabel);
            this.pnlCamposMaestro.Controls.Add(this.dniClienteTextBox);
            this.pnlCamposMaestro.Controls.Add(estadoLabel);
            this.pnlCamposMaestro.Controls.Add(this.metodoPagoComboBox);
            this.pnlCamposMaestro.Controls.Add(this.estadoComboBox);
            this.pnlCamposMaestro.Controls.Add(this.taxNumericUpDown);
            this.pnlCamposMaestro.Controls.Add(this.idClienteComboBox);
            this.pnlCamposMaestro.Controls.Add(notasLabel);
            this.pnlCamposMaestro.Controls.Add(this.idVentaLabel1);
            this.pnlCamposMaestro.Controls.Add(this.notasTextBox);
            this.pnlCamposMaestro.Controls.Add(this.fechaVentaDateTimePicker);
            this.pnlCamposMaestro.Controls.Add(importeBaseLabel);
            this.pnlCamposMaestro.Controls.Add(idClienteLabel);
            this.pnlCamposMaestro.Controls.Add(this.importeBaseTextBox);
            this.pnlCamposMaestro.Controls.Add(fechaVentaLabel);
            this.pnlCamposMaestro.Enabled = false;
            this.pnlCamposMaestro.Location = new System.Drawing.Point(8, 22);
            this.pnlCamposMaestro.Name = "pnlCamposMaestro";
            this.pnlCamposMaestro.Size = new System.Drawing.Size(920, 264);
            this.pnlCamposMaestro.TabIndex = 0;
            // 
            // importeTotalTextBox
            // 
            this.importeTotalTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ventasBindingSource, "importeTotal", true));
            this.importeTotalTextBox.Location = new System.Drawing.Point(700, 175);
            this.importeTotalTextBox.Name = "importeTotalTextBox";
            this.importeTotalTextBox.Size = new System.Drawing.Size(200, 25);
            this.importeTotalTextBox.TabIndex = 49;
            this.toolTip1.SetToolTip(this.importeTotalTextBox, "Importe neto en €");
            // 
            // direccionVentaTextBox
            // 
            this.direccionVentaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ventasBindingSource, "direccionVenta", true));
            this.direccionVentaTextBox.Location = new System.Drawing.Point(170, 107);
            this.direccionVentaTextBox.Name = "direccionVentaTextBox";
            this.direccionVentaTextBox.Size = new System.Drawing.Size(200, 25);
            this.direccionVentaTextBox.TabIndex = 51;
            this.toolTip1.SetToolTip(this.direccionVentaTextBox, "Dirección de facturación/entrega");
            // 
            // descuentoNumericUpDown
            // 
            this.descuentoNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.ventasBindingSource, "descuento", true));
            this.descuentoNumericUpDown.Location = new System.Drawing.Point(700, 79);
            this.descuentoNumericUpDown.Name = "descuentoNumericUpDown";
            this.descuentoNumericUpDown.Size = new System.Drawing.Size(200, 25);
            this.descuentoNumericUpDown.TabIndex = 41;
            this.toolTip1.SetToolTip(this.descuentoNumericUpDown, "Descuento aplicado");
            // 
            // dniClienteTextBox
            // 
            this.dniClienteTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ventasBindingSource, "dniCliente", true));
            this.dniClienteTextBox.Location = new System.Drawing.Point(170, 75);
            this.dniClienteTextBox.Name = "dniClienteTextBox";
            this.dniClienteTextBox.Size = new System.Drawing.Size(200, 25);
            this.dniClienteTextBox.TabIndex = 53;
            this.toolTip1.SetToolTip(this.dniClienteTextBox, "DNI de cliente");
            // 
            // metodoPagoComboBox
            // 
            this.metodoPagoComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ventasBindingSource, "metodoPago", true));
            this.metodoPagoComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.metodoPagoComboBox.FormattingEnabled = true;
            this.metodoPagoComboBox.Items.AddRange(new object[] {
            "Tarjeta",
            "Efectivo",
            "Bizum",
            "Transferencia"});
            this.metodoPagoComboBox.Location = new System.Drawing.Point(700, 10);
            this.metodoPagoComboBox.Name = "metodoPagoComboBox";
            this.metodoPagoComboBox.Size = new System.Drawing.Size(200, 25);
            this.metodoPagoComboBox.TabIndex = 39;
            this.toolTip1.SetToolTip(this.metodoPagoComboBox, "Método de pago habitual,\r\nposibilidad de cambiar");
            // 
            // estadoComboBox
            // 
            this.estadoComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ventasBindingSource, "estado", true));
            this.estadoComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.estadoComboBox.FormattingEnabled = true;
            this.estadoComboBox.Items.AddRange(new object[] {
            "Pendiente",
            "Pagada",
            "Cancelada"});
            this.estadoComboBox.Location = new System.Drawing.Point(700, 47);
            this.estadoComboBox.Name = "estadoComboBox";
            this.estadoComboBox.Size = new System.Drawing.Size(200, 25);
            this.estadoComboBox.TabIndex = 55;
            this.toolTip1.SetToolTip(this.estadoComboBox, "Estado de la venta");
            // 
            // taxNumericUpDown
            // 
            this.taxNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.ventasBindingSource, "tax", true));
            this.taxNumericUpDown.Location = new System.Drawing.Point(700, 111);
            this.taxNumericUpDown.Maximum = new decimal(new int[] {
            21,
            0,
            0,
            0});
            this.taxNumericUpDown.Name = "taxNumericUpDown";
            this.taxNumericUpDown.Size = new System.Drawing.Size(200, 25);
            this.taxNumericUpDown.TabIndex = 43;
            this.toolTip1.SetToolTip(this.taxNumericUpDown, "Impuestos aplicados");
            // 
            // idClienteComboBox
            // 
            this.idClienteComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.ventasBindingSource, "idCliente", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.idClienteComboBox.DataSource = this.clientesBindingSource;
            this.idClienteComboBox.DisplayMember = "nombre";
            this.idClienteComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.idClienteComboBox.FormattingEnabled = true;
            this.idClienteComboBox.Location = new System.Drawing.Point(170, 42);
            this.idClienteComboBox.Name = "idClienteComboBox";
            this.idClienteComboBox.Size = new System.Drawing.Size(200, 25);
            this.idClienteComboBox.TabIndex = 35;
            this.toolTip1.SetToolTip(this.idClienteComboBox, "Nombre del cliente");
            this.idClienteComboBox.ValueMember = "idCliente";
            this.idClienteComboBox.SelectionChangeCommitted += new System.EventHandler(this.idClienteComboBox_SelectionChangeCommitted);
            // 
            // clientesBindingSource
            // 
            this.clientesBindingSource.DataMember = "Clientes";
            this.clientesBindingSource.DataSource = this.petSunriseDBDataSet;
            // 
            // idVentaLabel1
            // 
            this.idVentaLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ventasBindingSource, "idVenta", true));
            this.idVentaLabel1.Location = new System.Drawing.Point(170, 14);
            this.idVentaLabel1.Name = "idVentaLabel1";
            this.idVentaLabel1.Size = new System.Drawing.Size(200, 23);
            this.idVentaLabel1.TabIndex = 33;
            this.idVentaLabel1.Text = "label1";
            this.toolTip1.SetToolTip(this.idVentaLabel1, "Nº de venta");
            // 
            // notasTextBox
            // 
            this.notasTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ventasBindingSource, "notas", true));
            this.notasTextBox.Location = new System.Drawing.Point(170, 171);
            this.notasTextBox.Multiline = true;
            this.notasTextBox.Name = "notasTextBox";
            this.notasTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.notasTextBox.Size = new System.Drawing.Size(300, 81);
            this.notasTextBox.TabIndex = 45;
            this.toolTip1.SetToolTip(this.notasTextBox, "Descripción de la venta");
            // 
            // fechaVentaDateTimePicker
            // 
            this.fechaVentaDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.ventasBindingSource, "fechaVenta", true));
            this.fechaVentaDateTimePicker.Location = new System.Drawing.Point(170, 139);
            this.fechaVentaDateTimePicker.Name = "fechaVentaDateTimePicker";
            this.fechaVentaDateTimePicker.Size = new System.Drawing.Size(259, 25);
            this.fechaVentaDateTimePicker.TabIndex = 37;
            this.toolTip1.SetToolTip(this.fechaVentaDateTimePicker, "Fecha de la venta");
            // 
            // importeBaseTextBox
            // 
            this.importeBaseTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ventasBindingSource, "importeBase", true));
            this.importeBaseTextBox.Location = new System.Drawing.Point(700, 143);
            this.importeBaseTextBox.Name = "importeBaseTextBox";
            this.importeBaseTextBox.Size = new System.Drawing.Size(200, 25);
            this.importeBaseTextBox.TabIndex = 47;
            this.toolTip1.SetToolTip(this.importeBaseTextBox, "Importe base en €");
            // 
            // grpDetalle
            // 
            this.grpDetalle.Controls.Add(this.btnVolver);
            this.grpDetalle.Controls.Add(this.btnTerminar);
            this.grpDetalle.Controls.Add(this.btnLineaOk);
            this.grpDetalle.Controls.Add(this.btnLineaCancel);
            this.grpDetalle.Controls.Add(this.bnDetalle);
            this.grpDetalle.Controls.Add(this.tsDetalle);
            this.grpDetalle.Controls.Add(this.pnlLinea);
            this.grpDetalle.Controls.Add(this.dgvLineas);
            this.grpDetalle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDetalle.ForeColor = System.Drawing.Color.Maroon;
            this.grpDetalle.Location = new System.Drawing.Point(12, 380);
            this.grpDetalle.Name = "grpDetalle";
            this.grpDetalle.Size = new System.Drawing.Size(1076, 382);
            this.grpDetalle.TabIndex = 35;
            this.grpDetalle.TabStop = false;
            this.grpDetalle.Text = "Detalles de la venta";
            // 
            // btnTerminar
            // 
            this.btnTerminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnTerminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTerminar.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.btnTerminar.Location = new System.Drawing.Point(468, 330);
            this.btnTerminar.Name = "btnTerminar";
            this.btnTerminar.Size = new System.Drawing.Size(158, 48);
            this.btnTerminar.TabIndex = 6;
            this.btnTerminar.Text = "Terminar";
            this.toolTip1.SetToolTip(this.btnTerminar, "Finalizar cambios");
            this.btnTerminar.UseVisualStyleBackColor = false;
            this.btnTerminar.Click += new System.EventHandler(this.btnTerminar_Click);
            // 
            // btnLineaOk
            // 
            this.btnLineaOk.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.btnLineaOk.Image = global::DAM2_DI_PetSunrise_DeLuca_Tatiana.Properties.Resources.ok;
            this.btnLineaOk.Location = new System.Drawing.Point(934, 323);
            this.btnLineaOk.Name = "btnLineaOk";
            this.btnLineaOk.Size = new System.Drawing.Size(56, 53);
            this.btnLineaOk.TabIndex = 4;
            this.toolTip1.SetToolTip(this.btnLineaOk, "Aceptar cambios");
            this.btnLineaOk.UseVisualStyleBackColor = true;
            this.btnLineaOk.Click += new System.EventHandler(this.btnLineaOk_Click);
            // 
            // btnLineaCancel
            // 
            this.btnLineaCancel.Image = global::DAM2_DI_PetSunrise_DeLuca_Tatiana.Properties.Resources.cancel;
            this.btnLineaCancel.Location = new System.Drawing.Point(1012, 323);
            this.btnLineaCancel.Name = "btnLineaCancel";
            this.btnLineaCancel.Size = new System.Drawing.Size(56, 53);
            this.btnLineaCancel.TabIndex = 3;
            this.toolTip1.SetToolTip(this.btnLineaCancel, "Cancelar cambios");
            this.btnLineaCancel.UseVisualStyleBackColor = true;
            this.btnLineaCancel.Click += new System.EventHandler(this.btnLineaCancel_Click);
            // 
            // bnDetalle
            // 
            this.bnDetalle.AddNewItem = null;
            this.bnDetalle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(231)))));
            this.bnDetalle.BindingSource = this.detalleVentasBindingSource;
            this.bnDetalle.CountItem = null;
            this.bnDetalle.DeleteItem = null;
            this.bnDetalle.Dock = System.Windows.Forms.DockStyle.None;
            this.bnDetalle.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.bnDetalle.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.bnDetalle.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbDPrimero,
            this.tsbDAnterior,
            this.tsbDSiguiente,
            this.tsbDUltimo});
            this.bnDetalle.Location = new System.Drawing.Point(12, 24);
            this.bnDetalle.MoveFirstItem = this.tsbDPrimero;
            this.bnDetalle.MoveLastItem = this.tsbDUltimo;
            this.bnDetalle.MoveNextItem = this.tsbDSiguiente;
            this.bnDetalle.MovePreviousItem = this.tsbDAnterior;
            this.bnDetalle.Name = "bnDetalle";
            this.bnDetalle.PositionItem = null;
            this.bnDetalle.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.bnDetalle.Size = new System.Drawing.Size(147, 39);
            this.bnDetalle.TabIndex = 0;
            this.bnDetalle.Text = "bnDetalle";
            // 
            // detalleVentasBindingSource
            // 
            this.detalleVentasBindingSource.DataMember = "FK_DetalleVentas_Ventas";
            this.detalleVentasBindingSource.DataSource = this.ventasBindingSource;
            // 
            // tsbDPrimero
            // 
            this.tsbDPrimero.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbDPrimero.Image = ((System.Drawing.Image)(resources.GetObject("tsbDPrimero.Image")));
            this.tsbDPrimero.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDPrimero.Name = "tsbDPrimero";
            this.tsbDPrimero.Size = new System.Drawing.Size(36, 36);
            this.tsbDPrimero.Text = "Primera línea";
            this.tsbDPrimero.ToolTipText = "Ir a la primera línea de la venta";
            // 
            // tsbDAnterior
            // 
            this.tsbDAnterior.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbDAnterior.Image = ((System.Drawing.Image)(resources.GetObject("tsbDAnterior.Image")));
            this.tsbDAnterior.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDAnterior.Name = "tsbDAnterior";
            this.tsbDAnterior.Size = new System.Drawing.Size(36, 36);
            this.tsbDAnterior.Text = "Línea anterior";
            this.tsbDAnterior.ToolTipText = "Anterior";
            // 
            // tsbDSiguiente
            // 
            this.tsbDSiguiente.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbDSiguiente.Image = ((System.Drawing.Image)(resources.GetObject("tsbDSiguiente.Image")));
            this.tsbDSiguiente.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDSiguiente.Name = "tsbDSiguiente";
            this.tsbDSiguiente.Size = new System.Drawing.Size(36, 36);
            this.tsbDSiguiente.Text = "Línea siguiente";
            this.tsbDSiguiente.ToolTipText = "Siguiente";
            // 
            // tsbDUltimo
            // 
            this.tsbDUltimo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbDUltimo.Image = ((System.Drawing.Image)(resources.GetObject("tsbDUltimo.Image")));
            this.tsbDUltimo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDUltimo.Name = "tsbDUltimo";
            this.tsbDUltimo.Size = new System.Drawing.Size(36, 36);
            this.tsbDUltimo.Text = "Última línea";
            this.tsbDUltimo.ToolTipText = "Ir a la última línea de la venta";
            // 
            // tsDetalle
            // 
            this.tsDetalle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(231)))));
            this.tsDetalle.Dock = System.Windows.Forms.DockStyle.None;
            this.tsDetalle.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsDetalle.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tsDetalle.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbDNuevo,
            this.tsbDEditar,
            this.tsbDEliminar});
            this.tsDetalle.Location = new System.Drawing.Point(210, 24);
            this.tsDetalle.Name = "tsDetalle";
            this.tsDetalle.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.tsDetalle.Size = new System.Drawing.Size(111, 39);
            this.tsDetalle.TabIndex = 1;
            this.tsDetalle.Text = "tsDetalle";
            // 
            // tsbDNuevo
            // 
            this.tsbDNuevo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbDNuevo.Image = ((System.Drawing.Image)(resources.GetObject("tsbDNuevo.Image")));
            this.tsbDNuevo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDNuevo.Name = "tsbDNuevo";
            this.tsbDNuevo.Size = new System.Drawing.Size(36, 36);
            this.tsbDNuevo.Text = "Añadir línea";
            this.tsbDNuevo.ToolTipText = "Añadir un producto a la venta";
            this.tsbDNuevo.Click += new System.EventHandler(this.tsbDNuevo_Click);
            // 
            // tsbDEditar
            // 
            this.tsbDEditar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbDEditar.Image = ((System.Drawing.Image)(resources.GetObject("tsbDEditar.Image")));
            this.tsbDEditar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDEditar.Name = "tsbDEditar";
            this.tsbDEditar.Size = new System.Drawing.Size(36, 36);
            this.tsbDEditar.Text = "Editar línea";
            this.tsbDEditar.ToolTipText = "Editar la línea seleccionada";
            this.tsbDEditar.Click += new System.EventHandler(this.tsbDEditar_Click);
            // 
            // tsbDEliminar
            // 
            this.tsbDEliminar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbDEliminar.Image = ((System.Drawing.Image)(resources.GetObject("tsbDEliminar.Image")));
            this.tsbDEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDEliminar.Name = "tsbDEliminar";
            this.tsbDEliminar.Size = new System.Drawing.Size(36, 36);
            this.tsbDEliminar.Text = "Eliminar línea";
            this.tsbDEliminar.ToolTipText = "Eliminar la línea seleccionada";
            this.tsbDEliminar.Click += new System.EventHandler(this.tsbDEliminar_Click);
            // 
            // pnlLinea
            // 
            this.pnlLinea.Controls.Add(this.picProducto);
            this.pnlLinea.Controls.Add(this.lblCategoriaTxt);
            this.pnlLinea.Controls.Add(this.cboCategoria);
            this.pnlLinea.Controls.Add(this.lblProductoTxt);
            this.pnlLinea.Controls.Add(this.cboProducto);
            this.pnlLinea.Controls.Add(this.lblCantidadTxt);
            this.pnlLinea.Controls.Add(this.numCantidad);
            this.pnlLinea.Controls.Add(this.lblMarcaTxt);
            this.pnlLinea.Controls.Add(this.txtMarca);
            this.pnlLinea.Controls.Add(this.lblPrecioTxt);
            this.pnlLinea.Controls.Add(this.txtPrecioUnitario);
            this.pnlLinea.Controls.Add(this.lblEur3);
            this.pnlLinea.Controls.Add(this.lblTotalLineaTxt);
            this.pnlLinea.Controls.Add(this.txtTotalLinea);
            this.pnlLinea.Controls.Add(this.lblEur4);
            this.pnlLinea.Location = new System.Drawing.Point(8, 72);
            this.pnlLinea.Name = "pnlLinea";
            this.pnlLinea.Size = new System.Drawing.Size(1060, 84);
            this.pnlLinea.TabIndex = 2;
            // 
            // picProducto
            // 
            this.picProducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProducto.DataBindings.Add(new System.Windows.Forms.Binding("ImageLocation", this.fKProductosCategoriasBindingSource, "imagen", true, System.Windows.Forms.DataSourceUpdateMode.Never));
            this.picProducto.Location = new System.Drawing.Point(0, 2);
            this.picProducto.Name = "picProducto";
            this.picProducto.Size = new System.Drawing.Size(80, 80);
            this.picProducto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProducto.TabIndex = 8;
            this.picProducto.TabStop = false;
            this.toolTip1.SetToolTip(this.picProducto, "Imágen del producto");
            // 
            // fKProductosCategoriasBindingSource
            // 
            this.fKProductosCategoriasBindingSource.DataMember = "FK_Productos_Categorias";
            this.fKProductosCategoriasBindingSource.DataSource = this.categoriasBindingSource;
            // 
            // categoriasBindingSource
            // 
            this.categoriasBindingSource.DataMember = "Categorias";
            this.categoriasBindingSource.DataSource = this.petSunriseDBDataSet;
            // 
            // lblCategoriaTxt
            // 
            this.lblCategoriaTxt.AutoSize = true;
            this.lblCategoriaTxt.Location = new System.Drawing.Point(100, 12);
            this.lblCategoriaTxt.Name = "lblCategoriaTxt";
            this.lblCategoriaTxt.Size = new System.Drawing.Size(69, 17);
            this.lblCategoriaTxt.TabIndex = 9;
            this.lblCategoriaTxt.Text = "Categoría:";
            // 
            // cboCategoria
            // 
            this.cboCategoria.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.detalleVentasBindingSource, "idCategoria", true, System.Windows.Forms.DataSourceUpdateMode.Never));
            this.cboCategoria.DataSource = this.categoriasBindingSource;
            this.cboCategoria.DisplayMember = "nombre";
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCategoria.FormattingEnabled = true;
            this.cboCategoria.Location = new System.Drawing.Point(190, 8);
            this.cboCategoria.Name = "cboCategoria";
            this.cboCategoria.Size = new System.Drawing.Size(270, 25);
            this.cboCategoria.TabIndex = 0;
            this.toolTip1.SetToolTip(this.cboCategoria, "Categoría animal");
            this.cboCategoria.ValueMember = "idCategoria";
            this.cboCategoria.SelectionChangeCommitted += new System.EventHandler(this.cboCategoria_SelectionChangeCommitted);
            // 
            // lblProductoTxt
            // 
            this.lblProductoTxt.AutoSize = true;
            this.lblProductoTxt.Location = new System.Drawing.Point(100, 46);
            this.lblProductoTxt.Name = "lblProductoTxt";
            this.lblProductoTxt.Size = new System.Drawing.Size(67, 17);
            this.lblProductoTxt.TabIndex = 10;
            this.lblProductoTxt.Text = "Producto:";
            // 
            // cboProducto
            // 
            this.cboProducto.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.detalleVentasBindingSource, "idProducto", true, System.Windows.Forms.DataSourceUpdateMode.Never));
            this.cboProducto.DataSource = this.fKProductosCategoriasBindingSource;
            this.cboProducto.DisplayMember = "nombre";
            this.cboProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProducto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboProducto.FormattingEnabled = true;
            this.cboProducto.Location = new System.Drawing.Point(190, 42);
            this.cboProducto.Name = "cboProducto";
            this.cboProducto.Size = new System.Drawing.Size(270, 25);
            this.cboProducto.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cboProducto, "Nombre del producto");
            this.cboProducto.ValueMember = "idProducto";
            this.cboProducto.SelectionChangeCommitted += new System.EventHandler(this.cboProducto_SelectionChangeCommitted);
            // 
            // lblCantidadTxt
            // 
            this.lblCantidadTxt.AutoSize = true;
            this.lblCantidadTxt.Location = new System.Drawing.Point(476, 12);
            this.lblCantidadTxt.Name = "lblCantidadTxt";
            this.lblCantidadTxt.Size = new System.Drawing.Size(65, 17);
            this.lblCantidadTxt.TabIndex = 11;
            this.lblCantidadTxt.Text = "Cantidad:";
            // 
            // numCantidad
            // 
            this.numCantidad.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.detalleVentasBindingSource, "cantidad", true));
            this.numCantidad.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numCantidad.Location = new System.Drawing.Point(570, 8);
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.ReadOnly = true;
            this.numCantidad.Size = new System.Drawing.Size(90, 25);
            this.numCantidad.TabIndex = 2;
            this.toolTip1.SetToolTip(this.numCantidad, "Cantidad seleccionada de producto");
            this.numCantidad.ValueChanged += new System.EventHandler(this.numCantidad_ValueChanged);
            // 
            // lblMarcaTxt
            // 
            this.lblMarcaTxt.AutoSize = true;
            this.lblMarcaTxt.Location = new System.Drawing.Point(476, 46);
            this.lblMarcaTxt.Name = "lblMarcaTxt";
            this.lblMarcaTxt.Size = new System.Drawing.Size(48, 17);
            this.lblMarcaTxt.TabIndex = 12;
            this.lblMarcaTxt.Text = "Marca:";
            // 
            // txtMarca
            // 
            this.txtMarca.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.fKProductosCategoriasBindingSource, "marca", true, System.Windows.Forms.DataSourceUpdateMode.Never));
            this.txtMarca.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMarca.Location = new System.Drawing.Point(570, 42);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.ReadOnly = true;
            this.txtMarca.Size = new System.Drawing.Size(180, 25);
            this.txtMarca.TabIndex = 3;
            this.toolTip1.SetToolTip(this.txtMarca, "Marca del producto");
            // 
            // lblPrecioTxt
            // 
            this.lblPrecioTxt.AutoSize = true;
            this.lblPrecioTxt.Location = new System.Drawing.Point(770, 12);
            this.lblPrecioTxt.Name = "lblPrecioTxt";
            this.lblPrecioTxt.Size = new System.Drawing.Size(99, 17);
            this.lblPrecioTxt.TabIndex = 13;
            this.lblPrecioTxt.Text = "Precio unitario:";
            // 
            // txtPrecioUnitario
            // 
            this.txtPrecioUnitario.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.detalleVentasBindingSource, "precioUnitario", true, System.Windows.Forms.DataSourceUpdateMode.OnValidation, null, "N2"));
            this.txtPrecioUnitario.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrecioUnitario.Location = new System.Drawing.Point(890, 8);
            this.txtPrecioUnitario.Name = "txtPrecioUnitario";
            this.txtPrecioUnitario.ReadOnly = true;
            this.txtPrecioUnitario.Size = new System.Drawing.Size(108, 25);
            this.txtPrecioUnitario.TabIndex = 4;
            this.toolTip1.SetToolTip(this.txtPrecioUnitario, "Precio por unidad");
            this.txtPrecioUnitario.TextChanged += new System.EventHandler(this.numCantidad_ValueChanged);
            // 
            // lblEur3
            // 
            this.lblEur3.AutoSize = true;
            this.lblEur3.Location = new System.Drawing.Point(1008, 12);
            this.lblEur3.Name = "lblEur3";
            this.lblEur3.Size = new System.Drawing.Size(15, 17);
            this.lblEur3.TabIndex = 15;
            this.lblEur3.Text = "€";
            // 
            // lblTotalLineaTxt
            // 
            this.lblTotalLineaTxt.AutoSize = true;
            this.lblTotalLineaTxt.Location = new System.Drawing.Point(770, 46);
            this.lblTotalLineaTxt.Name = "lblTotalLineaTxt";
            this.lblTotalLineaTxt.Size = new System.Drawing.Size(72, 17);
            this.lblTotalLineaTxt.TabIndex = 14;
            this.lblTotalLineaTxt.Text = "Total línea:";
            // 
            // txtTotalLinea
            // 
            this.txtTotalLinea.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.detalleVentasBindingSource, "totalLinea", true, System.Windows.Forms.DataSourceUpdateMode.OnValidation, null, "N2"));
            this.txtTotalLinea.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalLinea.Location = new System.Drawing.Point(890, 42);
            this.txtTotalLinea.Name = "txtTotalLinea";
            this.txtTotalLinea.ReadOnly = true;
            this.txtTotalLinea.Size = new System.Drawing.Size(108, 25);
            this.txtTotalLinea.TabIndex = 5;
            this.toolTip1.SetToolTip(this.txtTotalLinea, "Total base de las líneas");
            // 
            // lblEur4
            // 
            this.lblEur4.AutoSize = true;
            this.lblEur4.Location = new System.Drawing.Point(1008, 46);
            this.lblEur4.Name = "lblEur4";
            this.lblEur4.Size = new System.Drawing.Size(15, 17);
            this.lblEur4.TabIndex = 16;
            this.lblEur4.Text = "€";
            // 
            // dgvLineas
            // 
            this.dgvLineas.AllowUserToAddRows = false;
            this.dgvLineas.AllowUserToDeleteRows = false;
            this.dgvLineas.AllowUserToResizeRows = false;
            this.dgvLineas.AutoGenerateColumns = false;
            this.dgvLineas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLineas.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(178)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLineas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLineas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLineas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn7,
            this.colProducto,
            this.colMarca,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn9});
            this.dgvLineas.DataSource = this.detalleVentasBindingSource;
            this.dgvLineas.Location = new System.Drawing.Point(14, 162);
            this.dgvLineas.MultiSelect = false;
            this.dgvLineas.Name = "dgvLineas";
            this.dgvLineas.ReadOnly = true;
            this.dgvLineas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLineas.Size = new System.Drawing.Size(1048, 156);
            this.dgvLineas.TabIndex = 0;
            this.toolTip1.SetToolTip(this.dgvLineas, "Detalles de la venta");
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "categoria";
            this.dataGridViewTextBoxColumn7.HeaderText = "Categoría";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.Visible = false;
            // 
            // colProducto
            // 
            this.colProducto.DataPropertyName = "idProducto";
            this.colProducto.DataSource = this.productosBindingSource;
            this.colProducto.DisplayMember = "nombre";
            this.colProducto.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            this.colProducto.ValueMember = "idProducto";
            // 
            // productosBindingSource
            // 
            this.productosBindingSource.DataMember = "Productos";
            this.productosBindingSource.DataSource = this.petSunriseDBDataSet;
            // 
            // colMarca
            // 
            this.colMarca.DataPropertyName = "idProducto";
            this.colMarca.DataSource = this.productosBindingSource;
            this.colMarca.DisplayMember = "marca";
            this.colMarca.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.colMarca.HeaderText = "Marca";
            this.colMarca.Name = "colMarca";
            this.colMarca.ReadOnly = true;
            this.colMarca.ValueMember = "idProducto";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "cantidad";
            this.dataGridViewTextBoxColumn4.HeaderText = "Cantidad";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "precioUnitario";
            this.dataGridViewTextBoxColumn5.HeaderText = "Precio Unitario";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "totalLinea";
            this.dataGridViewTextBoxColumn6.HeaderText = "Total Línea";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "idVenta";
            this.dataGridViewTextBoxColumn2.HeaderText = "idVenta";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Visible = false;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "idDetalleVenta";
            this.dataGridViewTextBoxColumn1.HeaderText = "idDetalleVenta";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "idProducto";
            this.dataGridViewTextBoxColumn3.HeaderText = "idProducto";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Visible = false;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "imagenProducto";
            this.dataGridViewTextBoxColumn9.HeaderText = "imagenProducto";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Visible = false;
            // 
            // pnlSuperior
            // 
            this.pnlSuperior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(178)))));
            this.pnlSuperior.Controls.Add(this.grpBusqueda);
            this.pnlSuperior.Controls.Add(this.tsAcciones);
            this.pnlSuperior.Controls.Add(this.bnVentas);
            this.pnlSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSuperior.Location = new System.Drawing.Point(0, 0);
            this.pnlSuperior.Name = "pnlSuperior";
            this.pnlSuperior.Size = new System.Drawing.Size(1104, 76);
            this.pnlSuperior.TabIndex = 34;
            // 
            // grpBusqueda
            // 
            this.grpBusqueda.Controls.Add(this.cboBuscarPor);
            this.grpBusqueda.Controls.Add(this.txtBuscar);
            this.grpBusqueda.Controls.Add(this.btnBuscar);
            this.grpBusqueda.Controls.Add(this.btnLimpiar);
            this.grpBusqueda.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBusqueda.ForeColor = System.Drawing.Color.Maroon;
            this.grpBusqueda.Location = new System.Drawing.Point(738, 2);
            this.grpBusqueda.Name = "grpBusqueda";
            this.grpBusqueda.Size = new System.Drawing.Size(356, 72);
            this.grpBusqueda.TabIndex = 0;
            this.grpBusqueda.TabStop = false;
            this.grpBusqueda.Text = "Filtrar Búsqueda";
            // 
            // cboBuscarPor
            // 
            this.cboBuscarPor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuscarPor.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBuscarPor.FormattingEnabled = true;
            this.cboBuscarPor.Items.AddRange(new object[] {
            "Nombre Cliente",
            "Dni Cliente",
            "Metodo Pago",
            "Estado",
            "Notas"});
            this.cboBuscarPor.Location = new System.Drawing.Point(10, 18);
            this.cboBuscarPor.Name = "cboBuscarPor";
            this.cboBuscarPor.Size = new System.Drawing.Size(192, 25);
            this.cboBuscarPor.TabIndex = 0;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscar.Location = new System.Drawing.Point(10, 43);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(192, 25);
            this.txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.ForeColor = System.Drawing.Color.Black;
            this.btnBuscar.Image = global::DAM2_DI_PetSunrise_DeLuca_Tatiana.Properties.Resources.filter;
            this.btnBuscar.Location = new System.Drawing.Point(208, 18);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(58, 50);
            this.btnBuscar.TabIndex = 2;
            this.toolTip1.SetToolTip(this.btnBuscar, "Filtrar ventas");
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.Maroon;
            this.btnLimpiar.Location = new System.Drawing.Point(272, 18);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(70, 48);
            this.btnLimpiar.TabIndex = 3;
            this.btnLimpiar.Text = "Limpiar";
            this.toolTip1.SetToolTip(this.btnLimpiar, "Limpiar selección");
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // tsAcciones
            // 
            this.tsAcciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(178)))));
            this.tsAcciones.Dock = System.Windows.Forms.DockStyle.None;
            this.tsAcciones.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsAcciones.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.tsAcciones.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNuevo,
            this.tsbEditar,
            this.tsbEliminar,
            this.tsSeparator,
            this.tsbGuardar,
            this.tsbImprimir});
            this.tsAcciones.Location = new System.Drawing.Point(440, 14);
            this.tsAcciones.Name = "tsAcciones";
            this.tsAcciones.Size = new System.Drawing.Size(229, 47);
            this.tsAcciones.TabIndex = 34;
            this.tsAcciones.Text = "toolStrip1";
            // 
            // tsbNuevo
            // 
            this.tsbNuevo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbNuevo.Image = ((System.Drawing.Image)(resources.GetObject("tsbNuevo.Image")));
            this.tsbNuevo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbNuevo.Name = "tsbNuevo";
            this.tsbNuevo.Size = new System.Drawing.Size(44, 44);
            this.tsbNuevo.ToolTipText = "Añadir nueva venta";
            this.tsbNuevo.Click += new System.EventHandler(this.tsbNuevo_Click);
            // 
            // tsbEditar
            // 
            this.tsbEditar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbEditar.Image = ((System.Drawing.Image)(resources.GetObject("tsbEditar.Image")));
            this.tsbEditar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbEditar.Name = "tsbEditar";
            this.tsbEditar.Size = new System.Drawing.Size(44, 44);
            this.tsbEditar.ToolTipText = "Editar venta actual";
            this.tsbEditar.Click += new System.EventHandler(this.tsbEditar_Click);
            // 
            // tsbEliminar
            // 
            this.tsbEliminar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbEliminar.Image = ((System.Drawing.Image)(resources.GetObject("tsbEliminar.Image")));
            this.tsbEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbEliminar.Name = "tsbEliminar";
            this.tsbEliminar.Size = new System.Drawing.Size(44, 44);
            this.tsbEliminar.ToolTipText = "Eliminar la venta actual";
            this.tsbEliminar.Click += new System.EventHandler(this.tsbEliminar_Click);
            // 
            // tsSeparator
            // 
            this.tsSeparator.Name = "tsSeparator";
            this.tsSeparator.Size = new System.Drawing.Size(6, 47);
            // 
            // tsbGuardar
            // 
            this.tsbGuardar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbGuardar.Image = ((System.Drawing.Image)(resources.GetObject("tsbGuardar.Image")));
            this.tsbGuardar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbGuardar.Name = "tsbGuardar";
            this.tsbGuardar.Size = new System.Drawing.Size(44, 44);
            this.tsbGuardar.ToolTipText = "Guardar cambios";
            this.tsbGuardar.Click += new System.EventHandler(this.tsbGuardar_Click);
            // 
            // tsbImprimir
            // 
            this.tsbImprimir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbImprimir.Image = ((System.Drawing.Image)(resources.GetObject("tsbImprimir.Image")));
            this.tsbImprimir.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbImprimir.Name = "tsbImprimir";
            this.tsbImprimir.Size = new System.Drawing.Size(44, 44);
            this.tsbImprimir.ToolTipText = "Imprimir factura de la venta actual";
            // 
            // bnVentas
            // 
            this.bnVentas.AddNewItem = null;
            this.bnVentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(178)))));
            this.bnVentas.BindingSource = this.ventasBindingSource;
            this.bnVentas.CountItem = this.lblTotalVentas;
            this.bnVentas.DeleteItem = null;
            this.bnVentas.Dock = System.Windows.Forms.DockStyle.None;
            this.bnVentas.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.bnVentas.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.bnVentas.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbPrimero,
            this.tsbAnterior,
            this.lblVentaTxt,
            this.txtPosicion,
            this.lblTotalVentas,
            this.tsbSiguiente,
            this.tsbUltimo});
            this.bnVentas.Location = new System.Drawing.Point(8, 14);
            this.bnVentas.MoveFirstItem = this.tsbPrimero;
            this.bnVentas.MoveLastItem = this.tsbUltimo;
            this.bnVentas.MoveNextItem = this.tsbSiguiente;
            this.bnVentas.MovePreviousItem = this.tsbAnterior;
            this.bnVentas.Name = "bnVentas";
            this.bnVentas.PositionItem = this.txtPosicion;
            this.bnVentas.Size = new System.Drawing.Size(319, 47);
            this.bnVentas.TabIndex = 33;
            this.bnVentas.Text = "bindingNavigator1";
            // 
            // lblTotalVentas
            // 
            this.lblTotalVentas.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTotalVentas.ForeColor = System.Drawing.Color.Maroon;
            this.lblTotalVentas.Name = "lblTotalVentas";
            this.lblTotalVentas.Size = new System.Drawing.Size(48, 44);
            this.lblTotalVentas.Text = "de {0}";
            this.lblTotalVentas.ToolTipText = "Total de ventas";
            // 
            // tsbPrimero
            // 
            this.tsbPrimero.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbPrimero.Image = ((System.Drawing.Image)(resources.GetObject("tsbPrimero.Image")));
            this.tsbPrimero.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbPrimero.Name = "tsbPrimero";
            this.tsbPrimero.Size = new System.Drawing.Size(44, 44);
            this.tsbPrimero.ToolTipText = "Ir a la primera venta";
            // 
            // tsbAnterior
            // 
            this.tsbAnterior.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbAnterior.Image = ((System.Drawing.Image)(resources.GetObject("tsbAnterior.Image")));
            this.tsbAnterior.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbAnterior.Name = "tsbAnterior";
            this.tsbAnterior.Size = new System.Drawing.Size(44, 44);
            this.tsbAnterior.ToolTipText = "Anterior";
            // 
            // lblVentaTxt
            // 
            this.lblVentaTxt.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblVentaTxt.ForeColor = System.Drawing.Color.Maroon;
            this.lblVentaTxt.Name = "lblVentaTxt";
            this.lblVentaTxt.Size = new System.Drawing.Size(46, 44);
            this.lblVentaTxt.Text = "Venta";
            // 
            // txtPosicion
            // 
            this.txtPosicion.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPosicion.ForeColor = System.Drawing.Color.Maroon;
            this.txtPosicion.Name = "txtPosicion";
            this.txtPosicion.Size = new System.Drawing.Size(44, 47);
            this.txtPosicion.Text = "0";
            this.txtPosicion.ToolTipText = "Venta actual";
            // 
            // tsbSiguiente
            // 
            this.tsbSiguiente.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbSiguiente.Image = ((System.Drawing.Image)(resources.GetObject("tsbSiguiente.Image")));
            this.tsbSiguiente.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSiguiente.Name = "tsbSiguiente";
            this.tsbSiguiente.Size = new System.Drawing.Size(44, 44);
            this.tsbSiguiente.ToolTipText = "Siguiente";
            // 
            // tsbUltimo
            // 
            this.tsbUltimo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbUltimo.Image = ((System.Drawing.Image)(resources.GetObject("tsbUltimo.Image")));
            this.tsbUltimo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbUltimo.Name = "tsbUltimo";
            this.tsbUltimo.Size = new System.Drawing.Size(44, 44);
            this.tsbUltimo.ToolTipText = "Ir a la última venta";
            // 
            // petSunriseDBDataSetBindingSource
            // 
            this.petSunriseDBDataSetBindingSource.DataSource = this.petSunriseDBDataSet;
            this.petSunriseDBDataSetBindingSource.Position = 0;
            // 
            // categoriasTableAdapter
            // 
            this.categoriasTableAdapter.ClearBeforeFill = true;
            // 
            // productosTableAdapter
            // 
            this.productosTableAdapter.ClearBeforeFill = true;
            // 
            // clientesTableAdapter
            // 
            this.clientesTableAdapter.ClearBeforeFill = true;
            // 
            // proveedoresTableAdapter
            // 
            this.proveedoresTableAdapter.ClearBeforeFill = true;
            // 
            // empleadosTableAdapter
            // 
            this.empleadosTableAdapter.ClearBeforeFill = true;
            // 
            // btnVolver
            // 
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.btnVolver.Location = new System.Drawing.Point(12, 331);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(94, 47);
            this.btnVolver.TabIndex = 7;
            this.btnVolver.Text = "Volver";
            this.toolTip1.SetToolTip(this.btnVolver, "Volver al Menú Principal");
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // formVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1104, 771);
            this.Controls.Add(this.pnlSuperior);
            this.Controls.Add(this.gbVentas);
            this.Controls.Add(this.grpDetalle);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "formVentas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pet Sunrise - Ventas";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.formVentas_FormClosing);
            this.Load += new System.EventHandler(this.formVentas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.petSunriseDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ventasBindingSource)).EndInit();
            this.gbVentas.ResumeLayout(false);
            this.pnlCamposMaestro.ResumeLayout(false);
            this.pnlCamposMaestro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.descuentoNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.taxNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientesBindingSource)).EndInit();
            this.grpDetalle.ResumeLayout(false);
            this.grpDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bnDetalle)).EndInit();
            this.bnDetalle.ResumeLayout(false);
            this.bnDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.detalleVentasBindingSource)).EndInit();
            this.tsDetalle.ResumeLayout(false);
            this.tsDetalle.PerformLayout();
            this.pnlLinea.ResumeLayout(false);
            this.pnlLinea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProducto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKProductosCategoriasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLineas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productosBindingSource)).EndInit();
            this.pnlSuperior.ResumeLayout(false);
            this.pnlSuperior.PerformLayout();
            this.grpBusqueda.ResumeLayout(false);
            this.grpBusqueda.PerformLayout();
            this.tsAcciones.ResumeLayout(false);
            this.tsAcciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bnVentas)).EndInit();
            this.bnVentas.ResumeLayout(false);
            this.bnVentas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.petSunriseDBDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private PetSunriseDBDataSet petSunriseDBDataSet;
        private System.Windows.Forms.BindingSource ventasBindingSource;
        private PetSunriseDBDataSetTableAdapters.VentasTableAdapter ventasTableAdapter;
        private PetSunriseDBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.GroupBox gbVentas;
        private System.Windows.Forms.Panel pnlCamposMaestro;
        private System.Windows.Forms.GroupBox grpDetalle;
        private System.Windows.Forms.TextBox importeTotalTextBox;
        private System.Windows.Forms.TextBox direccionVentaTextBox;
        private System.Windows.Forms.NumericUpDown descuentoNumericUpDown;
        private System.Windows.Forms.TextBox dniClienteTextBox;
        private System.Windows.Forms.ComboBox metodoPagoComboBox;
        private System.Windows.Forms.ComboBox estadoComboBox;
        private System.Windows.Forms.NumericUpDown taxNumericUpDown;
        private System.Windows.Forms.ComboBox idClienteComboBox;
        private System.Windows.Forms.Label idVentaLabel1;
        private System.Windows.Forms.TextBox notasTextBox;
        private System.Windows.Forms.DateTimePicker fechaVentaDateTimePicker;
        private System.Windows.Forms.TextBox importeBaseTextBox;
        private System.Windows.Forms.Panel pnlSuperior;
        private System.Windows.Forms.ToolStrip tsAcciones;
        private System.Windows.Forms.ToolStripButton tsbNuevo;
        private System.Windows.Forms.ToolStripButton tsbEditar;
        private System.Windows.Forms.ToolStripButton tsbEliminar;
        private System.Windows.Forms.ToolStripSeparator tsSeparator;
        private System.Windows.Forms.ToolStripButton tsbGuardar;
        private System.Windows.Forms.ToolStripButton tsbImprimir;
        private System.Windows.Forms.BindingNavigator bnVentas;
        private System.Windows.Forms.ToolStripLabel lblTotalVentas;
        private System.Windows.Forms.ToolStripButton tsbPrimero;
        private System.Windows.Forms.ToolStripButton tsbAnterior;
        private System.Windows.Forms.ToolStripLabel lblVentaTxt;
        private System.Windows.Forms.ToolStripTextBox txtPosicion;
        private System.Windows.Forms.ToolStripButton tsbSiguiente;
        private System.Windows.Forms.ToolStripButton tsbUltimo;
        private System.Windows.Forms.BindingSource detalleVentasBindingSource;
        private PetSunriseDBDataSetTableAdapters.DetalleVentasTableAdapter detalleVentasTableAdapter;
        private System.Windows.Forms.DataGridView dgvLineas;
        private System.Windows.Forms.BindingNavigator bnDetalle;
        private System.Windows.Forms.ToolStripButton tsbDPrimero;
        private System.Windows.Forms.ToolStripButton tsbDAnterior;
        private System.Windows.Forms.ToolStripButton tsbDSiguiente;
        private System.Windows.Forms.ToolStripButton tsbDUltimo;
        private System.Windows.Forms.ToolStrip tsDetalle;
        private System.Windows.Forms.ToolStripButton tsbDNuevo;
        private System.Windows.Forms.ToolStripButton tsbDEditar;
        private System.Windows.Forms.ToolStripButton tsbDEliminar;
        private System.Windows.Forms.Panel pnlLinea;
        private System.Windows.Forms.PictureBox picProducto;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.ComboBox cboProducto;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.TextBox txtPrecioUnitario;
        private System.Windows.Forms.TextBox txtTotalLinea;
        private System.Windows.Forms.Label lblCategoriaTxt;
        private System.Windows.Forms.Label lblProductoTxt;
        private System.Windows.Forms.Label lblCantidadTxt;
        private System.Windows.Forms.Label lblMarcaTxt;
        private System.Windows.Forms.Label lblPrecioTxt;
        private System.Windows.Forms.Label lblTotalLineaTxt;
        private System.Windows.Forms.Label lblEur3;
        private System.Windows.Forms.Label lblEur4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewComboBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewComboBoxColumn colMarca;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.Button btnVentaOk;
        private System.Windows.Forms.Button btnVentaCancel;
        private System.Windows.Forms.Button btnLineaOk;
        private System.Windows.Forms.Button btnLineaCancel;
        private System.Windows.Forms.Button btnTerminar;
        private System.Windows.Forms.BindingSource petSunriseDBDataSetBindingSource;
        private System.Windows.Forms.BindingSource categoriasBindingSource;
        private PetSunriseDBDataSetTableAdapters.CategoriasTableAdapter categoriasTableAdapter;
        private System.Windows.Forms.BindingSource fKProductosCategoriasBindingSource;
        private PetSunriseDBDataSetTableAdapters.ProductosTableAdapter productosTableAdapter;
        private System.Windows.Forms.BindingSource clientesBindingSource;
        private System.Windows.Forms.BindingSource productosBindingSource;
        private PetSunriseDBDataSetTableAdapters.ClientesTableAdapter clientesTableAdapter;
        private PetSunriseDBDataSetTableAdapters.ProveedoresTableAdapter proveedoresTableAdapter;
        private PetSunriseDBDataSetTableAdapters.EmpleadosTableAdapter empleadosTableAdapter;
        private System.Windows.Forms.GroupBox grpBusqueda;
        private System.Windows.Forms.ComboBox cboBuscarPor;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}