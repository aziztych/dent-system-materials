namespace WarehouseApp
{
    partial class ShipmentEditForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.warehouseDataSet = new WarehouseApp.WarehouseDataSet();
            this.shipmentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.shipmentsTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ShipmentsTableAdapter();
            this.shipmentItemsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.shipmentItemsTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ShipmentItemsTableAdapter();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productsTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ProductsTableAdapter();
            this.unitsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.unitsTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.UnitsTableAdapter();
            this.customersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.customersTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.CustomersTableAdapter();
            this.tableAdapterManager = new WarehouseApp.WarehouseDataSetTableAdapters.TableAdapterManager();
            this.itemsDataGridView = new System.Windows.Forms.DataGridView();
            this.colProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colShelf = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlLine = new System.Windows.Forms.Panel();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddLine = new System.Windows.Forms.Button();
            this.btnRemoveLine = new System.Windows.Forms.Button();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnPost = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHead = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblFirm = new System.Windows.Forms.Label();
            this.cboFirm = new System.Windows.Forms.ComboBox();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentItemsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unitsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.customersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.pnlLine.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlHead.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // warehouseDataSet
            // 
            this.warehouseDataSet.DataSetName = "WarehouseDataSet";
            this.warehouseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // shipmentsBindingSource
            // 
            this.shipmentsBindingSource.DataMember = "Shipments";
            this.shipmentsBindingSource.DataSource = this.warehouseDataSet;
            // 
            // shipmentsTableAdapter
            // 
            this.shipmentsTableAdapter.ClearBeforeFill = true;
            // 
            // shipmentItemsBindingSource
            // 
            this.shipmentItemsBindingSource.DataMember = "ShipmentItems";
            this.shipmentItemsBindingSource.DataSource = this.warehouseDataSet;
            // 
            // shipmentItemsTableAdapter
            // 
            this.shipmentItemsTableAdapter.ClearBeforeFill = true;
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
            // customersBindingSource
            // 
            this.customersBindingSource.DataMember = "Customers";
            this.customersBindingSource.DataSource = this.warehouseDataSet;
            // 
            // customersTableAdapter
            // 
            this.customersTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ShipmentsTableAdapter = this.shipmentsTableAdapter;
            this.tableAdapterManager.ShipmentItemsTableAdapter = this.shipmentItemsTableAdapter;
            this.tableAdapterManager.ProductsTableAdapter = this.productsTableAdapter;
            this.tableAdapterManager.UpdateOrder = WarehouseApp.WarehouseDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // itemsDataGridView
            // 
            this.itemsDataGridView.AllowUserToAddRows = false;
            this.itemsDataGridView.AllowUserToDeleteRows = false;
            this.itemsDataGridView.AutoGenerateColumns = false;
            this.itemsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.itemsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemsDataGridView.DataSource = this.shipmentItemsBindingSource;
            this.itemsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.itemsDataGridView.MultiSelect = false;
            this.itemsDataGridView.RowHeadersVisible = false;
            this.itemsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.itemsDataGridView.ReadOnly = true;
            this.itemsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProduct,
            this.colUnit,
            this.colShelf,
            this.colStock,
            this.colQuantity});
            this.itemsDataGridView.Name = "itemsDataGridView";
            this.itemsDataGridView.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.itemsDataGridView_CellFormatting);
            // 
            // colProduct
            // 
            this.colProduct.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colProduct.DataPropertyName = "";
            this.colProduct.HeaderText = "Товар";
            this.colProduct.Name = "colProduct";
            // 
            // colUnit
            // 
            this.colUnit.DataPropertyName = "";
            this.colUnit.HeaderText = "Ед. изм.";
            this.colUnit.Name = "colUnit";
            this.colUnit.Width = 90;
            // 
            // colShelf
            // 
            this.colShelf.DataPropertyName = "";
            this.colShelf.HeaderText = "Полка";
            this.colShelf.Name = "colShelf";
            this.colShelf.Width = 70;
            // 
            // colStock
            // 
            this.colStock.DataPropertyName = "";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colStock.DefaultCellStyle = dataGridViewCellStyle1;
            this.colStock.HeaderText = "На складе";
            this.colStock.Name = "colStock";
            this.colStock.Width = 100;
            // 
            // colQuantity
            // 
            this.colQuantity.DataPropertyName = "Quantity";
            dataGridViewCellStyle2.Format = "0.###";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colQuantity.DefaultCellStyle = dataGridViewCellStyle2;
            this.colQuantity.HeaderText = "Количество";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Width = 110;
            // 
            // pnlLine
            // 
            this.pnlLine.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.pnlLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLine.Size = new System.Drawing.Size(900, 52);
            this.pnlLine.Name = "pnlLine";
            this.pnlLine.Controls.Add(this.lblProduct);
            this.pnlLine.Controls.Add(this.cboProduct);
            this.pnlLine.Controls.Add(this.lblQuantity);
            this.pnlLine.Controls.Add(this.nudQuantity);
            this.pnlLine.Controls.Add(this.btnAddLine);
            this.pnlLine.Controls.Add(this.btnRemoveLine);
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(12, 17);
            this.lblProduct.Text = "Товар";
            this.lblProduct.Name = "lblProduct";
            // 
            // cboProduct
            // 
            this.cboProduct.DataSource = this.productsBindingSource;
            this.cboProduct.DisplayMember = "ProductName";
            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduct.FormattingEnabled = true;
            this.cboProduct.Location = new System.Drawing.Point(60, 14);
            this.cboProduct.Size = new System.Drawing.Size(330, 25);
            this.cboProduct.ValueMember = "ProductId";
            this.cboProduct.Name = "cboProduct";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(402, 17);
            this.lblQuantity.Text = "Количество";
            this.lblQuantity.Name = "lblQuantity";
            // 
            // nudQuantity
            // 
            this.nudQuantity.DecimalPlaces = 3;
            this.nudQuantity.Location = new System.Drawing.Point(486, 14);
            this.nudQuantity.Maximum = new decimal(new int[] {999999999, 0, 0, 196608});
            this.nudQuantity.Size = new System.Drawing.Size(140, 25);
            this.nudQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudQuantity.ThousandsSeparator = true;
            this.nudQuantity.Name = "nudQuantity";
            // 
            // btnAddLine
            // 
            this.btnAddLine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddLine.Size = new System.Drawing.Size(150, 32);
            this.btnAddLine.Text = "Добавить позицию";
            this.btnAddLine.UseVisualStyleBackColor = false;
            this.btnAddLine.Location = new System.Drawing.Point(636, 10);
            this.btnAddLine.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnAddLine.ForeColor = System.Drawing.Color.White;
            this.btnAddLine.Name = "btnAddLine";
            this.btnAddLine.Click += new System.EventHandler(this.btnAddLine_Click);
            // 
            // btnRemoveLine
            // 
            this.btnRemoveLine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveLine.Size = new System.Drawing.Size(96, 32);
            this.btnRemoveLine.Text = "Удалить";
            this.btnRemoveLine.UseVisualStyleBackColor = false;
            this.btnRemoveLine.Location = new System.Drawing.Point(792, 10);
            this.btnRemoveLine.BackColor = System.Drawing.Color.White;
            this.btnRemoveLine.Name = "btnRemoveLine";
            this.btnRemoveLine.Click += new System.EventHandler(this.btnRemoveLine_Click);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(900, 56);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Controls.Add(this.lblHint);
            this.pnlBottom.Controls.Add(this.btnPost);
            this.pnlBottom.Controls.Add(this.btnCancel);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Location = new System.Drawing.Point(12, 19);
            this.lblHint.Text = "Количество: для кг — до 3 знаков после запятой, для остальных единиц — целое";
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Name = "lblHint";
            // 
            // btnPost
            // 
            this.btnPost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPost.Size = new System.Drawing.Size(115, 32);
            this.btnPost.Text = "Провести";
            this.btnPost.UseVisualStyleBackColor = false;
            this.btnPost.Location = new System.Drawing.Point(640, 11);
            this.btnPost.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnPost.ForeColor = System.Drawing.Color.White;
            this.btnPost.Name = "btnPost";
            this.btnPost.Click += new System.EventHandler(this.btnPost_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Size = new System.Drawing.Size(115, 32);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Location = new System.Drawing.Point(763, 11);
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // pnlHead
            // 
            this.pnlHead.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.pnlHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHead.Size = new System.Drawing.Size(900, 56);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Controls.Add(this.lblDate);
            this.pnlHead.Controls.Add(this.dtpDate);
            this.pnlHead.Controls.Add(this.lblFirm);
            this.pnlHead.Controls.Add(this.cboFirm);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 19);
            this.lblDate.Text = "Дата";
            this.lblDate.Name = "lblDate";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(60, 16);
            this.dtpDate.Size = new System.Drawing.Size(130, 25);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.shipmentsBindingSource, "ShipmentDate", true));
            // 
            // lblFirm
            // 
            this.lblFirm.AutoSize = true;
            this.lblFirm.Location = new System.Drawing.Point(212, 19);
            this.lblFirm.Text = "Покупатель *";
            this.lblFirm.Name = "lblFirm";
            // 
            // cboFirm
            // 
            this.cboFirm.DataSource = this.customersBindingSource;
            this.cboFirm.DisplayMember = "CompanyName";
            this.cboFirm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFirm.FormattingEnabled = true;
            this.cboFirm.Location = new System.Drawing.Point(320, 16);
            this.cboFirm.Size = new System.Drawing.Size(360, 25);
            this.cboFirm.ValueMember = "CustomerId";
            this.cboFirm.Name = "cboFirm";
            this.cboFirm.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.shipmentsBindingSource, "CustomerId", true));
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(900, 50);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.lblTitle);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(14, 11);
            this.lblTitle.Text = "Новая расходная накладная покупателю";
            this.lblTitle.Name = "lblTitle";
            // 
            // ShipmentEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.itemsDataGridView);
            this.Controls.Add(this.pnlLine);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlHead);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(860, 520);
            this.Name = "ShipmentEditForm";
            this.Text = "Новая расходная накладная";
            this.Load += new System.EventHandler(this.ShipmentEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentItemsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unitsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.customersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.pnlLine.ResumeLayout(false);
            this.pnlLine.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private WarehouseApp.WarehouseDataSet warehouseDataSet;
        private System.Windows.Forms.BindingSource shipmentsBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.ShipmentsTableAdapter shipmentsTableAdapter;
        private System.Windows.Forms.BindingSource shipmentItemsBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.ShipmentItemsTableAdapter shipmentItemsTableAdapter;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.ProductsTableAdapter productsTableAdapter;
        private System.Windows.Forms.BindingSource unitsBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.UnitsTableAdapter unitsTableAdapter;
        private System.Windows.Forms.BindingSource customersBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.CustomersTableAdapter customersTableAdapter;
        private WarehouseApp.WarehouseDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView itemsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShelf;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.Panel pnlLine;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cboProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Button btnAddLine;
        private System.Windows.Forms.Button btnRemoveLine;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnPost;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlHead;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblFirm;
        private System.Windows.Forms.ComboBox cboFirm;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
    }
}
