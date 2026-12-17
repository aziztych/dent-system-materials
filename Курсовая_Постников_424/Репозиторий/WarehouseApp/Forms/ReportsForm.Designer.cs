namespace WarehouseApp
{
    partial class ReportsForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows Forms

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.warehouseDataSet = new WarehouseApp.WarehouseDataSet();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productsTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ProductsTableAdapter();
            this.unitsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.unitsTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.UnitsTableAdapter();
            this.suppliersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.suppliersTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.SuppliersTableAdapter();
            this.receiptListBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.receiptListTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ReceiptListTableAdapter();
            this.shipmentListBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.shipmentListTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ShipmentListTableAdapter();
            this.receiptLinesTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ReceiptLinesTableAdapter();
            this.shipmentLinesTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ShipmentLinesTableAdapter();
            this.supplierProductsTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.SupplierProductsTableAdapter();
            this.reportDataGridView = new System.Windows.Forms.DataGridView();
            this.pnlParams = new System.Windows.Forms.Panel();
            this.lblReport = new System.Windows.Forms.Label();
            this.cboReport = new System.Windows.Forms.ComboBox();
            this.lblParam = new System.Windows.Forms.Label();
            this.cboSupplier = new System.Windows.Forms.ComboBox();
            this.cboReceipt = new System.Windows.Forms.ComboBox();
            this.cboShipment = new System.Windows.Forms.ComboBox();
            this.btnBuild = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unitsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.suppliersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.receiptListBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentListBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reportDataGridView)).BeginInit();
            this.pnlParams.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // warehouseDataSet
            // 
            this.warehouseDataSet.DataSetName = "WarehouseDataSet";
            this.warehouseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // productsBindingSource
            // 
            this.productsBindingSource.DataMember = "Products";
            this.productsBindingSource.DataSource = this.warehouseDataSet;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // unitsBindingSource
            // 
            this.unitsBindingSource.DataMember = "Units";
            this.unitsBindingSource.DataSource = this.warehouseDataSet;
            // 
            // unitsTableAdapter
            // 
            this.unitsTableAdapter.ClearBeforeFill = true;
            // 
            // suppliersBindingSource
            // 
            this.suppliersBindingSource.DataMember = "Suppliers";
            this.suppliersBindingSource.DataSource = this.warehouseDataSet;
            // 
            // suppliersTableAdapter
            // 
            this.suppliersTableAdapter.ClearBeforeFill = true;
            // 
            // receiptListBindingSource
            // 
            this.receiptListBindingSource.DataMember = "ReceiptList";
            this.receiptListBindingSource.DataSource = this.warehouseDataSet;
            // 
            // receiptListTableAdapter
            // 
            this.receiptListTableAdapter.ClearBeforeFill = true;
            // 
            // shipmentListBindingSource
            // 
            this.shipmentListBindingSource.DataMember = "ShipmentList";
            this.shipmentListBindingSource.DataSource = this.warehouseDataSet;
            // 
            // shipmentListTableAdapter
            // 
            this.shipmentListTableAdapter.ClearBeforeFill = true;
            // 
            // receiptLinesTableAdapter
            // 
            this.receiptLinesTableAdapter.ClearBeforeFill = true;
            // 
            // shipmentLinesTableAdapter
            // 
            this.shipmentLinesTableAdapter.ClearBeforeFill = true;
            // 
            // supplierProductsTableAdapter
            // 
            this.supplierProductsTableAdapter.ClearBeforeFill = true;
            // 
            // reportDataGridView
            // 
            this.reportDataGridView.AllowUserToAddRows = false;
            this.reportDataGridView.AllowUserToDeleteRows = false;
            this.reportDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.reportDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.reportDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportDataGridView.ReadOnly = true;
            this.reportDataGridView.RowHeadersVisible = false;
            this.reportDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.reportDataGridView.Name = "reportDataGridView";
            // 
            // pnlParams
            // 
            this.pnlParams.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.pnlParams.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlParams.Size = new System.Drawing.Size(330, 540);
            this.pnlParams.Name = "pnlParams";
            this.pnlParams.Controls.Add(this.lblReport);
            this.pnlParams.Controls.Add(this.cboReport);
            this.pnlParams.Controls.Add(this.lblParam);
            this.pnlParams.Controls.Add(this.cboSupplier);
            this.pnlParams.Controls.Add(this.cboReceipt);
            this.pnlParams.Controls.Add(this.cboShipment);
            this.pnlParams.Controls.Add(this.btnBuild);
            this.pnlParams.Controls.Add(this.btnPrint);
            this.pnlParams.Controls.Add(this.lblSummary);
            // 
            // lblReport
            // 
            this.lblReport.AutoSize = true;
            this.lblReport.Location = new System.Drawing.Point(14, 16);
            this.lblReport.Text = "Отчёт";
            this.lblReport.Name = "lblReport";
            // 
            // cboReport
            // 
            this.cboReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReport.FormattingEnabled = true;
            this.cboReport.Location = new System.Drawing.Point(14, 38);
            this.cboReport.Size = new System.Drawing.Size(300, 25);
            this.cboReport.Name = "cboReport";
            this.cboReport.SelectedIndexChanged += new System.EventHandler(this.cboReport_SelectedIndexChanged);
            // 
            // lblParam
            // 
            this.lblParam.AutoSize = true;
            this.lblParam.Location = new System.Drawing.Point(14, 78);
            this.lblParam.Text = "Поставщик";
            this.lblParam.Name = "lblParam";
            // 
            // cboSupplier
            // 
            this.cboSupplier.DataSource = this.suppliersBindingSource;
            this.cboSupplier.DisplayMember = "CompanyName";
            this.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier.FormattingEnabled = true;
            this.cboSupplier.Location = new System.Drawing.Point(14, 100);
            this.cboSupplier.Size = new System.Drawing.Size(300, 25);
            this.cboSupplier.ValueMember = "SupplierId";
            this.cboSupplier.Name = "cboSupplier";
            // 
            // cboReceipt
            // 
            this.cboReceipt.DataSource = this.receiptListBindingSource;
            this.cboReceipt.DisplayMember = "ReceiptId";
            this.cboReceipt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReceipt.FormattingEnabled = true;
            this.cboReceipt.Location = new System.Drawing.Point(14, 100);
            this.cboReceipt.Size = new System.Drawing.Size(300, 25);
            this.cboReceipt.ValueMember = "ReceiptId";
            this.cboReceipt.Name = "cboReceipt";
            this.cboReceipt.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cboDocument_Format);
            // 
            // cboShipment
            // 
            this.cboShipment.DataSource = this.shipmentListBindingSource;
            this.cboShipment.DisplayMember = "ShipmentId";
            this.cboShipment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboShipment.FormattingEnabled = true;
            this.cboShipment.Location = new System.Drawing.Point(14, 100);
            this.cboShipment.Size = new System.Drawing.Size(300, 25);
            this.cboShipment.ValueMember = "ShipmentId";
            this.cboShipment.Name = "cboShipment";
            this.cboShipment.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cboDocument_Format);
            // 
            // btnBuild
            // 
            this.btnBuild.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuild.Size = new System.Drawing.Size(145, 32);
            this.btnBuild.Text = "Сформировать";
            this.btnBuild.UseVisualStyleBackColor = false;
            this.btnBuild.Location = new System.Drawing.Point(14, 146);
            this.btnBuild.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnBuild.ForeColor = System.Drawing.Color.White;
            this.btnBuild.Name = "btnBuild";
            this.btnBuild.Click += new System.EventHandler(this.btnBuild_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Size = new System.Drawing.Size(145, 32);
            this.btnPrint.Text = "Печать";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Location = new System.Drawing.Point(169, 146);
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // lblSummary
            // 
            this.lblSummary.Location = new System.Drawing.Point(14, 196);
            this.lblSummary.Size = new System.Drawing.Size(300, 120);
            this.lblSummary.Text = "";
            this.lblSummary.Name = "lblSummary";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1100, 50);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.lblTitle);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(14, 11);
            this.lblTitle.Text = "Отчёты по складу";
            this.lblTitle.Name = "lblTitle";
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.reportDataGridView);
            this.Controls.Add(this.pnlParams);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1000, 560);
            this.Name = "ReportsForm";
            this.Text = "Отчёты";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unitsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.suppliersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.receiptListBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentListBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reportDataGridView)).EndInit();
            this.pnlParams.ResumeLayout(false);
            this.pnlParams.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private WarehouseApp.WarehouseDataSet warehouseDataSet;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.ProductsTableAdapter productsTableAdapter;
        private System.Windows.Forms.BindingSource unitsBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.UnitsTableAdapter unitsTableAdapter;
        private System.Windows.Forms.BindingSource suppliersBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.SuppliersTableAdapter suppliersTableAdapter;
        private System.Windows.Forms.BindingSource receiptListBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.ReceiptListTableAdapter receiptListTableAdapter;
        private System.Windows.Forms.BindingSource shipmentListBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.ShipmentListTableAdapter shipmentListTableAdapter;
        private WarehouseApp.WarehouseDataSetTableAdapters.ReceiptLinesTableAdapter receiptLinesTableAdapter;
        private WarehouseApp.WarehouseDataSetTableAdapters.ShipmentLinesTableAdapter shipmentLinesTableAdapter;
        private WarehouseApp.WarehouseDataSetTableAdapters.SupplierProductsTableAdapter supplierProductsTableAdapter;
        private System.Windows.Forms.DataGridView reportDataGridView;
        private System.Windows.Forms.Panel pnlParams;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.ComboBox cboReport;
        private System.Windows.Forms.Label lblParam;
        private System.Windows.Forms.ComboBox cboSupplier;
        private System.Windows.Forms.ComboBox cboReceipt;
        private System.Windows.Forms.ComboBox cboShipment;
        private System.Windows.Forms.Button btnBuild;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
    }
}
