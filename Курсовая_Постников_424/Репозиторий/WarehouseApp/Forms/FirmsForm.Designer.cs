namespace WarehouseApp
{
    partial class FirmsForm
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
            this.suppliersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.suppliersTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.SuppliersTableAdapter();
            this.customersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.customersTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.CustomersTableAdapter();
            this.tabFirms = new System.Windows.Forms.TabControl();
            this.tabSuppliers = new System.Windows.Forms.TabPage();
            this.supDataGridView = new System.Windows.Forms.DataGridView();
            this.supColName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.supColAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.supColPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.supPnlEdit = new System.Windows.Forms.Panel();
            this.supLblName = new System.Windows.Forms.Label();
            this.supTxtName = new System.Windows.Forms.TextBox();
            this.supLblAddress = new System.Windows.Forms.Label();
            this.supTxtAddress = new System.Windows.Forms.TextBox();
            this.supLblPhone = new System.Windows.Forms.Label();
            this.supTxtPhone = new System.Windows.Forms.TextBox();
            this.supBtnAdd = new System.Windows.Forms.Button();
            this.supBtnSave = new System.Windows.Forms.Button();
            this.supBtnCancel = new System.Windows.Forms.Button();
            this.supBtnDelete = new System.Windows.Forms.Button();
            this.tabCustomers = new System.Windows.Forms.TabPage();
            this.cusDataGridView = new System.Windows.Forms.DataGridView();
            this.cusColName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cusColAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cusColPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cusPnlEdit = new System.Windows.Forms.Panel();
            this.cusLblName = new System.Windows.Forms.Label();
            this.cusTxtName = new System.Windows.Forms.TextBox();
            this.cusLblAddress = new System.Windows.Forms.Label();
            this.cusTxtAddress = new System.Windows.Forms.TextBox();
            this.cusLblPhone = new System.Windows.Forms.Label();
            this.cusTxtPhone = new System.Windows.Forms.TextBox();
            this.cusBtnAdd = new System.Windows.Forms.Button();
            this.cusBtnSave = new System.Windows.Forms.Button();
            this.cusBtnCancel = new System.Windows.Forms.Button();
            this.cusBtnDelete = new System.Windows.Forms.Button();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.suppliersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.customersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.supDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cusDataGridView)).BeginInit();
            this.tabFirms.SuspendLayout();
            this.tabSuppliers.SuspendLayout();
            this.supPnlEdit.SuspendLayout();
            this.tabCustomers.SuspendLayout();
            this.cusPnlEdit.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // warehouseDataSet
            // 
            this.warehouseDataSet.DataSetName = "WarehouseDataSet";
            this.warehouseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            // customersBindingSource
            // 
            this.customersBindingSource.DataMember = "Customers";
            this.customersBindingSource.DataSource = this.warehouseDataSet;
            // 
            // customersTableAdapter
            // 
            this.customersTableAdapter.ClearBeforeFill = true;
            // 
            // tabFirms
            // 
            this.tabFirms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabFirms.SelectedIndex = 0;
            this.tabFirms.Name = "tabFirms";
            this.tabFirms.Controls.Add(this.tabSuppliers);
            this.tabFirms.Controls.Add(this.tabCustomers);
            this.tabFirms.SelectedIndexChanged += new System.EventHandler(this.tabFirms_SelectedIndexChanged);
            // 
            // tabSuppliers
            // 
            this.tabSuppliers.Padding = new System.Windows.Forms.Padding(3);
            this.tabSuppliers.Text = "Поставщики";
            this.tabSuppliers.UseVisualStyleBackColor = true;
            this.tabSuppliers.Name = "tabSuppliers";
            this.tabSuppliers.Controls.Add(this.supDataGridView);
            this.tabSuppliers.Controls.Add(this.supPnlEdit);
            // 
            // supDataGridView
            // 
            this.supDataGridView.AllowUserToAddRows = false;
            this.supDataGridView.AllowUserToDeleteRows = false;
            this.supDataGridView.AutoGenerateColumns = false;
            this.supDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.supDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.supDataGridView.DataSource = this.suppliersBindingSource;
            this.supDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.supDataGridView.MultiSelect = false;
            this.supDataGridView.RowHeadersVisible = false;
            this.supDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.supDataGridView.ReadOnly = true;
            this.supDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.supColName,
            this.supColAddress,
            this.supColPhone});
            this.supDataGridView.Name = "supDataGridView";
            // 
            // supColName
            // 
            this.supColName.DataPropertyName = "CompanyName";
            this.supColName.HeaderText = "Название фирмы";
            this.supColName.Name = "supColName";
            this.supColName.Width = 260;
            // 
            // supColAddress
            // 
            this.supColAddress.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.supColAddress.DataPropertyName = "Address";
            this.supColAddress.HeaderText = "Адрес";
            this.supColAddress.Name = "supColAddress";
            // 
            // supColPhone
            // 
            this.supColPhone.DataPropertyName = "Phone";
            this.supColPhone.HeaderText = "Телефон";
            this.supColPhone.Name = "supColPhone";
            this.supColPhone.Width = 150;
            // 
            // supPnlEdit
            // 
            this.supPnlEdit.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.supPnlEdit.Dock = System.Windows.Forms.DockStyle.Right;
            this.supPnlEdit.Size = new System.Drawing.Size(370, 450);
            this.supPnlEdit.Name = "supPnlEdit";
            this.supPnlEdit.Controls.Add(this.supLblName);
            this.supPnlEdit.Controls.Add(this.supTxtName);
            this.supPnlEdit.Controls.Add(this.supLblAddress);
            this.supPnlEdit.Controls.Add(this.supTxtAddress);
            this.supPnlEdit.Controls.Add(this.supLblPhone);
            this.supPnlEdit.Controls.Add(this.supTxtPhone);
            this.supPnlEdit.Controls.Add(this.supBtnAdd);
            this.supPnlEdit.Controls.Add(this.supBtnSave);
            this.supPnlEdit.Controls.Add(this.supBtnCancel);
            this.supPnlEdit.Controls.Add(this.supBtnDelete);
            // 
            // supLblName
            // 
            this.supLblName.AutoSize = true;
            this.supLblName.Location = new System.Drawing.Point(14, 16);
            this.supLblName.Text = "Название фирмы *";
            this.supLblName.Name = "supLblName";
            // 
            // supTxtName
            // 
            this.supTxtName.Location = new System.Drawing.Point(14, 38);
            this.supTxtName.Size = new System.Drawing.Size(340, 25);
            this.supTxtName.MaxLength = 150;
            this.supTxtName.Name = "supTxtName";
            this.supTxtName.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.suppliersBindingSource, "CompanyName", false));
            // 
            // supLblAddress
            // 
            this.supLblAddress.AutoSize = true;
            this.supLblAddress.Location = new System.Drawing.Point(14, 74);
            this.supLblAddress.Text = "Адрес *";
            this.supLblAddress.Name = "supLblAddress";
            // 
            // supTxtAddress
            // 
            this.supTxtAddress.Location = new System.Drawing.Point(14, 96);
            this.supTxtAddress.Size = new System.Drawing.Size(340, 25);
            this.supTxtAddress.MaxLength = 200;
            this.supTxtAddress.Name = "supTxtAddress";
            this.supTxtAddress.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.suppliersBindingSource, "Address", false));
            // 
            // supLblPhone
            // 
            this.supLblPhone.AutoSize = true;
            this.supLblPhone.Location = new System.Drawing.Point(14, 132);
            this.supLblPhone.Text = "Телефон *";
            this.supLblPhone.Name = "supLblPhone";
            // 
            // supTxtPhone
            // 
            this.supTxtPhone.Location = new System.Drawing.Point(14, 154);
            this.supTxtPhone.Size = new System.Drawing.Size(200, 25);
            this.supTxtPhone.MaxLength = 20;
            this.supTxtPhone.Name = "supTxtPhone";
            this.supTxtPhone.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.suppliersBindingSource, "Phone", false));
            // 
            // supBtnAdd
            // 
            this.supBtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.supBtnAdd.Size = new System.Drawing.Size(112, 32);
            this.supBtnAdd.Text = "Добавить";
            this.supBtnAdd.UseVisualStyleBackColor = false;
            this.supBtnAdd.Location = new System.Drawing.Point(14, 198);
            this.supBtnAdd.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.supBtnAdd.ForeColor = System.Drawing.Color.White;
            this.supBtnAdd.Name = "supBtnAdd";
            this.supBtnAdd.Click += new System.EventHandler(this.supBtnAdd_Click);
            // 
            // supBtnSave
            // 
            this.supBtnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.supBtnSave.Size = new System.Drawing.Size(112, 32);
            this.supBtnSave.Text = "Сохранить";
            this.supBtnSave.UseVisualStyleBackColor = false;
            this.supBtnSave.Location = new System.Drawing.Point(132, 198);
            this.supBtnSave.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.supBtnSave.ForeColor = System.Drawing.Color.White;
            this.supBtnSave.Name = "supBtnSave";
            this.supBtnSave.Click += new System.EventHandler(this.supBtnSave_Click);
            // 
            // supBtnCancel
            // 
            this.supBtnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.supBtnCancel.Size = new System.Drawing.Size(112, 32);
            this.supBtnCancel.Text = "Отменить";
            this.supBtnCancel.UseVisualStyleBackColor = false;
            this.supBtnCancel.Location = new System.Drawing.Point(250, 198);
            this.supBtnCancel.BackColor = System.Drawing.Color.White;
            this.supBtnCancel.Name = "supBtnCancel";
            this.supBtnCancel.Click += new System.EventHandler(this.supBtnCancel_Click);
            // 
            // supBtnDelete
            // 
            this.supBtnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.supBtnDelete.Size = new System.Drawing.Size(112, 32);
            this.supBtnDelete.Text = "Удалить";
            this.supBtnDelete.UseVisualStyleBackColor = false;
            this.supBtnDelete.Location = new System.Drawing.Point(14, 238);
            this.supBtnDelete.BackColor = System.Drawing.Color.White;
            this.supBtnDelete.Name = "supBtnDelete";
            this.supBtnDelete.Click += new System.EventHandler(this.supBtnDelete_Click);
            // 
            // tabCustomers
            // 
            this.tabCustomers.Padding = new System.Windows.Forms.Padding(3);
            this.tabCustomers.Text = "Покупатели";
            this.tabCustomers.UseVisualStyleBackColor = true;
            this.tabCustomers.Name = "tabCustomers";
            this.tabCustomers.Controls.Add(this.cusDataGridView);
            this.tabCustomers.Controls.Add(this.cusPnlEdit);
            // 
            // cusDataGridView
            // 
            this.cusDataGridView.AllowUserToAddRows = false;
            this.cusDataGridView.AllowUserToDeleteRows = false;
            this.cusDataGridView.AutoGenerateColumns = false;
            this.cusDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.cusDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.cusDataGridView.DataSource = this.customersBindingSource;
            this.cusDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cusDataGridView.MultiSelect = false;
            this.cusDataGridView.RowHeadersVisible = false;
            this.cusDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.cusDataGridView.ReadOnly = true;
            this.cusDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cusColName,
            this.cusColAddress,
            this.cusColPhone});
            this.cusDataGridView.Name = "cusDataGridView";
            // 
            // cusColName
            // 
            this.cusColName.DataPropertyName = "CompanyName";
            this.cusColName.HeaderText = "Название фирмы";
            this.cusColName.Name = "cusColName";
            this.cusColName.Width = 260;
            // 
            // cusColAddress
            // 
            this.cusColAddress.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.cusColAddress.DataPropertyName = "Address";
            this.cusColAddress.HeaderText = "Адрес";
            this.cusColAddress.Name = "cusColAddress";
            // 
            // cusColPhone
            // 
            this.cusColPhone.DataPropertyName = "Phone";
            this.cusColPhone.HeaderText = "Телефон";
            this.cusColPhone.Name = "cusColPhone";
            this.cusColPhone.Width = 150;
            // 
            // cusPnlEdit
            // 
            this.cusPnlEdit.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.cusPnlEdit.Dock = System.Windows.Forms.DockStyle.Right;
            this.cusPnlEdit.Size = new System.Drawing.Size(370, 450);
            this.cusPnlEdit.Name = "cusPnlEdit";
            this.cusPnlEdit.Controls.Add(this.cusLblName);
            this.cusPnlEdit.Controls.Add(this.cusTxtName);
            this.cusPnlEdit.Controls.Add(this.cusLblAddress);
            this.cusPnlEdit.Controls.Add(this.cusTxtAddress);
            this.cusPnlEdit.Controls.Add(this.cusLblPhone);
            this.cusPnlEdit.Controls.Add(this.cusTxtPhone);
            this.cusPnlEdit.Controls.Add(this.cusBtnAdd);
            this.cusPnlEdit.Controls.Add(this.cusBtnSave);
            this.cusPnlEdit.Controls.Add(this.cusBtnCancel);
            this.cusPnlEdit.Controls.Add(this.cusBtnDelete);
            // 
            // cusLblName
            // 
            this.cusLblName.AutoSize = true;
            this.cusLblName.Location = new System.Drawing.Point(14, 16);
            this.cusLblName.Text = "Название фирмы *";
            this.cusLblName.Name = "cusLblName";
            // 
            // cusTxtName
            // 
            this.cusTxtName.Location = new System.Drawing.Point(14, 38);
            this.cusTxtName.Size = new System.Drawing.Size(340, 25);
            this.cusTxtName.MaxLength = 150;
            this.cusTxtName.Name = "cusTxtName";
            this.cusTxtName.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.customersBindingSource, "CompanyName", false));
            // 
            // cusLblAddress
            // 
            this.cusLblAddress.AutoSize = true;
            this.cusLblAddress.Location = new System.Drawing.Point(14, 74);
            this.cusLblAddress.Text = "Адрес *";
            this.cusLblAddress.Name = "cusLblAddress";
            // 
            // cusTxtAddress
            // 
            this.cusTxtAddress.Location = new System.Drawing.Point(14, 96);
            this.cusTxtAddress.Size = new System.Drawing.Size(340, 25);
            this.cusTxtAddress.MaxLength = 200;
            this.cusTxtAddress.Name = "cusTxtAddress";
            this.cusTxtAddress.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.customersBindingSource, "Address", false));
            // 
            // cusLblPhone
            // 
            this.cusLblPhone.AutoSize = true;
            this.cusLblPhone.Location = new System.Drawing.Point(14, 132);
            this.cusLblPhone.Text = "Телефон *";
            this.cusLblPhone.Name = "cusLblPhone";
            // 
            // cusTxtPhone
            // 
            this.cusTxtPhone.Location = new System.Drawing.Point(14, 154);
            this.cusTxtPhone.Size = new System.Drawing.Size(200, 25);
            this.cusTxtPhone.MaxLength = 20;
            this.cusTxtPhone.Name = "cusTxtPhone";
            this.cusTxtPhone.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.customersBindingSource, "Phone", false));
            // 
            // cusBtnAdd
            // 
            this.cusBtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cusBtnAdd.Size = new System.Drawing.Size(112, 32);
            this.cusBtnAdd.Text = "Добавить";
            this.cusBtnAdd.UseVisualStyleBackColor = false;
            this.cusBtnAdd.Location = new System.Drawing.Point(14, 198);
            this.cusBtnAdd.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.cusBtnAdd.ForeColor = System.Drawing.Color.White;
            this.cusBtnAdd.Name = "cusBtnAdd";
            this.cusBtnAdd.Click += new System.EventHandler(this.cusBtnAdd_Click);
            // 
            // cusBtnSave
            // 
            this.cusBtnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cusBtnSave.Size = new System.Drawing.Size(112, 32);
            this.cusBtnSave.Text = "Сохранить";
            this.cusBtnSave.UseVisualStyleBackColor = false;
            this.cusBtnSave.Location = new System.Drawing.Point(132, 198);
            this.cusBtnSave.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.cusBtnSave.ForeColor = System.Drawing.Color.White;
            this.cusBtnSave.Name = "cusBtnSave";
            this.cusBtnSave.Click += new System.EventHandler(this.cusBtnSave_Click);
            // 
            // cusBtnCancel
            // 
            this.cusBtnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cusBtnCancel.Size = new System.Drawing.Size(112, 32);
            this.cusBtnCancel.Text = "Отменить";
            this.cusBtnCancel.UseVisualStyleBackColor = false;
            this.cusBtnCancel.Location = new System.Drawing.Point(250, 198);
            this.cusBtnCancel.BackColor = System.Drawing.Color.White;
            this.cusBtnCancel.Name = "cusBtnCancel";
            this.cusBtnCancel.Click += new System.EventHandler(this.cusBtnCancel_Click);
            // 
            // cusBtnDelete
            // 
            this.cusBtnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cusBtnDelete.Size = new System.Drawing.Size(112, 32);
            this.cusBtnDelete.Text = "Удалить";
            this.cusBtnDelete.UseVisualStyleBackColor = false;
            this.cusBtnDelete.Location = new System.Drawing.Point(14, 238);
            this.cusBtnDelete.BackColor = System.Drawing.Color.White;
            this.cusBtnDelete.Name = "cusBtnDelete";
            this.cusBtnDelete.Click += new System.EventHandler(this.cusBtnDelete_Click);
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
            this.lblSearch.Text = "Часть названия фирмы:";
            this.lblSearch.Name = "lblSearch";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(178, 12);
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
            this.btnFind.Location = new System.Drawing.Point(438, 9);
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Name = "btnFind";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // btnShowAll
            // 
            this.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAll.Size = new System.Drawing.Size(130, 32);
            this.btnShowAll.Text = "Показать все";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Location = new System.Drawing.Point(546, 9);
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
            this.lblTitle.Text = "Поставщики и покупатели";
            this.lblTitle.Name = "lblTitle";
            // 
            // FirmsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.tabFirms);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1000, 540);
            this.Name = "FirmsForm";
            this.Text = "Поставщики и покупатели";
            this.Load += new System.EventHandler(this.FirmsForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FirmsForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.suppliersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.customersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.supDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cusDataGridView)).EndInit();
            this.tabFirms.ResumeLayout(false);
            this.tabFirms.PerformLayout();
            this.tabSuppliers.ResumeLayout(false);
            this.tabSuppliers.PerformLayout();
            this.supPnlEdit.ResumeLayout(false);
            this.supPnlEdit.PerformLayout();
            this.tabCustomers.ResumeLayout(false);
            this.tabCustomers.PerformLayout();
            this.cusPnlEdit.ResumeLayout(false);
            this.cusPnlEdit.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private WarehouseApp.WarehouseDataSet warehouseDataSet;
        private System.Windows.Forms.BindingSource suppliersBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.SuppliersTableAdapter suppliersTableAdapter;
        private System.Windows.Forms.BindingSource customersBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.CustomersTableAdapter customersTableAdapter;
        private System.Windows.Forms.TabControl tabFirms;
        private System.Windows.Forms.TabPage tabSuppliers;
        private System.Windows.Forms.DataGridView supDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn supColName;
        private System.Windows.Forms.DataGridViewTextBoxColumn supColAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn supColPhone;
        private System.Windows.Forms.Panel supPnlEdit;
        private System.Windows.Forms.Label supLblName;
        private System.Windows.Forms.TextBox supTxtName;
        private System.Windows.Forms.Label supLblAddress;
        private System.Windows.Forms.TextBox supTxtAddress;
        private System.Windows.Forms.Label supLblPhone;
        private System.Windows.Forms.TextBox supTxtPhone;
        private System.Windows.Forms.Button supBtnAdd;
        private System.Windows.Forms.Button supBtnSave;
        private System.Windows.Forms.Button supBtnCancel;
        private System.Windows.Forms.Button supBtnDelete;
        private System.Windows.Forms.TabPage tabCustomers;
        private System.Windows.Forms.DataGridView cusDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn cusColName;
        private System.Windows.Forms.DataGridViewTextBoxColumn cusColAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn cusColPhone;
        private System.Windows.Forms.Panel cusPnlEdit;
        private System.Windows.Forms.Label cusLblName;
        private System.Windows.Forms.TextBox cusTxtName;
        private System.Windows.Forms.Label cusLblAddress;
        private System.Windows.Forms.TextBox cusTxtAddress;
        private System.Windows.Forms.Label cusLblPhone;
        private System.Windows.Forms.TextBox cusTxtPhone;
        private System.Windows.Forms.Button cusBtnAdd;
        private System.Windows.Forms.Button cusBtnSave;
        private System.Windows.Forms.Button cusBtnCancel;
        private System.Windows.Forms.Button cusBtnDelete;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
    }
}
