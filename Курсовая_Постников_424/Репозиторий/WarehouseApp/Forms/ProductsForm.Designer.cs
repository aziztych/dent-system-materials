namespace WarehouseApp
{
    partial class ProductsForm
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
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productsTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ProductsTableAdapter();
            this.unitsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.unitsTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.UnitsTableAdapter();
            this.productsDataGridView = new System.Windows.Forms.DataGridView();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colShelf = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMinQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cboUnit = new System.Windows.Forms.ComboBox();
            this.lblShelf = new System.Windows.Forms.Label();
            this.txtShelf = new System.Windows.Forms.TextBox();
            this.lblMin = new System.Windows.Forms.Label();
            this.nudMinQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantityCaption = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblQuantityHint = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblRequired = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unitsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinQuantity)).BeginInit();
            this.pnlEdit.SuspendLayout();
            this.pnlSearch.SuspendLayout();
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
            this.productsBindingSource.CurrentChanged += new System.EventHandler(this.productsBindingSource_CurrentChanged);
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
            // productsDataGridView
            // 
            this.productsDataGridView.AllowUserToAddRows = false;
            this.productsDataGridView.AllowUserToDeleteRows = false;
            this.productsDataGridView.AutoGenerateColumns = false;
            this.productsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.productsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.productsDataGridView.DataSource = this.productsBindingSource;
            this.productsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productsDataGridView.MultiSelect = false;
            this.productsDataGridView.RowHeadersVisible = false;
            this.productsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.productsDataGridView.ReadOnly = true;
            this.productsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProductName,
            this.colUnitName,
            this.colShelf,
            this.colQuantity,
            this.colMinQuantity});
            this.productsDataGridView.Name = "productsDataGridView";
            // 
            // colProductName
            // 
            this.colProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colProductName.DataPropertyName = "ProductName";
            this.colProductName.HeaderText = "Наименование";
            this.colProductName.Name = "colProductName";
            // 
            // colUnitName
            // 
            this.colUnitName.DataPropertyName = "UnitName";
            this.colUnitName.HeaderText = "Ед. изм.";
            this.colUnitName.Name = "colUnitName";
            this.colUnitName.Width = 80;
            // 
            // colShelf
            // 
            this.colShelf.DataPropertyName = "Shelf";
            this.colShelf.HeaderText = "Полка";
            this.colShelf.Name = "colShelf";
            this.colShelf.Width = 70;
            // 
            // colQuantity
            // 
            this.colQuantity.DataPropertyName = "Quantity";
            dataGridViewCellStyle1.Format = "0.###";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colQuantity.DefaultCellStyle = dataGridViewCellStyle1;
            this.colQuantity.HeaderText = "Количество";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Width = 110;
            // 
            // colMinQuantity
            // 
            this.colMinQuantity.DataPropertyName = "MinQuantity";
            dataGridViewCellStyle2.Format = "0.###";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colMinQuantity.DefaultCellStyle = dataGridViewCellStyle2;
            this.colMinQuantity.HeaderText = "Мин. остаток";
            this.colMinQuantity.Name = "colMinQuantity";
            this.colMinQuantity.Width = 110;
            // 
            // pnlEdit
            // 
            this.pnlEdit.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.pnlEdit.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlEdit.Size = new System.Drawing.Size(380, 540);
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Controls.Add(this.lblProductName);
            this.pnlEdit.Controls.Add(this.txtProductName);
            this.pnlEdit.Controls.Add(this.lblUnit);
            this.pnlEdit.Controls.Add(this.cboUnit);
            this.pnlEdit.Controls.Add(this.lblShelf);
            this.pnlEdit.Controls.Add(this.txtShelf);
            this.pnlEdit.Controls.Add(this.lblMin);
            this.pnlEdit.Controls.Add(this.nudMinQuantity);
            this.pnlEdit.Controls.Add(this.lblQuantityCaption);
            this.pnlEdit.Controls.Add(this.lblQuantity);
            this.pnlEdit.Controls.Add(this.lblQuantityHint);
            this.pnlEdit.Controls.Add(this.btnAdd);
            this.pnlEdit.Controls.Add(this.btnSave);
            this.pnlEdit.Controls.Add(this.btnCancel);
            this.pnlEdit.Controls.Add(this.btnDelete);
            this.pnlEdit.Controls.Add(this.lblRequired);
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(14, 19);
            this.lblProductName.Text = "Наименование *";
            this.lblProductName.Name = "lblProductName";
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(14, 42);
            this.txtProductName.Size = new System.Drawing.Size(350, 25);
            this.txtProductName.MaxLength = 150;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productsBindingSource, "ProductName", false));
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(14, 81);
            this.lblUnit.Text = "Единица измерения *";
            this.lblUnit.Name = "lblUnit";
            // 
            // cboUnit
            // 
            this.cboUnit.DataSource = this.unitsBindingSource;
            this.cboUnit.DisplayMember = "UnitName";
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.FormattingEnabled = true;
            this.cboUnit.Location = new System.Drawing.Point(190, 78);
            this.cboUnit.Size = new System.Drawing.Size(174, 25);
            this.cboUnit.ValueMember = "UnitId";
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productsBindingSource, "UnitId", true));
            // 
            // lblShelf
            // 
            this.lblShelf.AutoSize = true;
            this.lblShelf.Location = new System.Drawing.Point(14, 117);
            this.lblShelf.Text = "Полка (место хранения) *";
            this.lblShelf.Name = "lblShelf";
            // 
            // txtShelf
            // 
            this.txtShelf.Location = new System.Drawing.Point(190, 114);
            this.txtShelf.Size = new System.Drawing.Size(100, 25);
            this.txtShelf.MaxLength = 10;
            this.txtShelf.Name = "txtShelf";
            this.txtShelf.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productsBindingSource, "Shelf", false));
            // 
            // lblMin
            // 
            this.lblMin.AutoSize = true;
            this.lblMin.Location = new System.Drawing.Point(14, 153);
            this.lblMin.Text = "Минимальный остаток";
            this.lblMin.Name = "lblMin";
            // 
            // nudMinQuantity
            // 
            this.nudMinQuantity.DecimalPlaces = 3;
            this.nudMinQuantity.Location = new System.Drawing.Point(190, 150);
            this.nudMinQuantity.Maximum = new decimal(new int[] {999999999, 0, 0, 196608});
            this.nudMinQuantity.Size = new System.Drawing.Size(174, 25);
            this.nudMinQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudMinQuantity.ThousandsSeparator = true;
            this.nudMinQuantity.Name = "nudMinQuantity";
            this.nudMinQuantity.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productsBindingSource, "MinQuantity", true));
            // 
            // lblQuantityCaption
            // 
            this.lblQuantityCaption.AutoSize = true;
            this.lblQuantityCaption.Location = new System.Drawing.Point(14, 189);
            this.lblQuantityCaption.Text = "Количество на складе";
            this.lblQuantityCaption.Name = "lblQuantityCaption";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblQuantity.Location = new System.Drawing.Point(190, 189);
            this.lblQuantity.Text = "0";
            this.lblQuantity.Name = "lblQuantity";
            // 
            // lblQuantityHint
            // 
            this.lblQuantityHint.AutoSize = true;
            this.lblQuantityHint.Location = new System.Drawing.Point(14, 214);
            this.lblQuantityHint.Text = "Количество меняется только приходом и расходом";
            this.lblQuantityHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblQuantityHint.Name = "lblQuantityHint";
            // 
            // btnAdd
            // 
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Size = new System.Drawing.Size(112, 32);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Location = new System.Drawing.Point(14, 256);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSave
            // 
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Size = new System.Drawing.Size(112, 32);
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Location = new System.Drawing.Point(132, 256);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Size = new System.Drawing.Size(112, 32);
            this.btnCancel.Text = "Отменить";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Location = new System.Drawing.Point(250, 256);
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Size = new System.Drawing.Size(148, 32);
            this.btnDelete.Text = "Удалить товар";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Location = new System.Drawing.Point(14, 296);
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblRequired
            // 
            this.lblRequired.AutoSize = true;
            this.lblRequired.Location = new System.Drawing.Point(14, 342);
            this.lblRequired.Text = "* — обязательные поля";
            this.lblRequired.ForeColor = System.Drawing.Color.DimGray;
            this.lblRequired.Name = "lblRequired";
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Size = new System.Drawing.Size(1100, 50);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Controls.Add(this.lblSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.btnFind);
            this.pnlSearch.Controls.Add(this.btnShowAll);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(12, 15);
            this.lblSearch.Text = "Часть наименования:";
            this.lblSearch.Name = "lblSearch";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(160, 12);
            this.txtSearch.Size = new System.Drawing.Size(250, 25);
            this.txtSearch.MaxLength = 150;
            this.txtSearch.Name = "txtSearch";
            // 
            // btnFind
            // 
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Size = new System.Drawing.Size(100, 32);
            this.btnFind.Text = "Найти";
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Location = new System.Drawing.Point(420, 9);
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Name = "btnFind";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // btnShowAll
            // 
            this.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAll.Size = new System.Drawing.Size(120, 32);
            this.btnShowAll.Text = "Все товары";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Location = new System.Drawing.Point(528, 9);
            this.btnShowAll.BackColor = System.Drawing.Color.White;
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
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
            this.lblTitle.Text = "Товары и остатки на складе";
            this.lblTitle.Name = "lblTitle";
            // 
            // ProductsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.productsDataGridView);
            this.Controls.Add(this.pnlEdit);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1000, 560);
            this.Name = "ProductsForm";
            this.Text = "Товары и остатки";
            this.Load += new System.EventHandler(this.ProductsForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ProductsForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unitsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinQuantity)).EndInit();
            this.pnlEdit.ResumeLayout(false);
            this.pnlEdit.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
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
        private System.Windows.Forms.DataGridView productsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShelf;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMinQuantity;
        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cboUnit;
        private System.Windows.Forms.Label lblShelf;
        private System.Windows.Forms.TextBox txtShelf;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.NumericUpDown nudMinQuantity;
        private System.Windows.Forms.Label lblQuantityCaption;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblQuantityHint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblRequired;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
    }
}
