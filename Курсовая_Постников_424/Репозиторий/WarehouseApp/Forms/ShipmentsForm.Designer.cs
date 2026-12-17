namespace WarehouseApp
{
    partial class ShipmentsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.warehouseDataSet = new WarehouseApp.WarehouseDataSet();
            this.shipmentListBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.shipmentListTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ShipmentListTableAdapter();
            this.shipmentLinesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.shipmentLinesTableAdapter = new WarehouseApp.WarehouseDataSetTableAdapters.ShipmentLinesTableAdapter();
            this.listDataGridView = new System.Windows.Forms.DataGridView();
            this.colNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFirm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlLines = new System.Windows.Forms.Panel();
            this.linesDataGridView = new System.Windows.Forms.DataGridView();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colShelf = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLines = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentListBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentLinesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.listDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.linesDataGridView)).BeginInit();
            this.pnlLines.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // warehouseDataSet
            // 
            this.warehouseDataSet.DataSetName = "WarehouseDataSet";
            this.warehouseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // shipmentListBindingSource
            // 
            this.shipmentListBindingSource.DataMember = "ShipmentList";
            this.shipmentListBindingSource.DataSource = this.warehouseDataSet;
            this.shipmentListBindingSource.CurrentChanged += new System.EventHandler(this.shipmentListBindingSource_CurrentChanged);
            // 
            // shipmentListTableAdapter
            // 
            this.shipmentListTableAdapter.ClearBeforeFill = true;
            // 
            // shipmentLinesBindingSource
            // 
            this.shipmentLinesBindingSource.DataMember = "ShipmentLines";
            this.shipmentLinesBindingSource.DataSource = this.warehouseDataSet;
            // 
            // shipmentLinesTableAdapter
            // 
            this.shipmentLinesTableAdapter.ClearBeforeFill = true;
            // 
            // listDataGridView
            // 
            this.listDataGridView.AllowUserToAddRows = false;
            this.listDataGridView.AllowUserToDeleteRows = false;
            this.listDataGridView.AutoGenerateColumns = false;
            this.listDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.listDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.listDataGridView.DataSource = this.shipmentListBindingSource;
            this.listDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listDataGridView.MultiSelect = false;
            this.listDataGridView.RowHeadersVisible = false;
            this.listDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.listDataGridView.ReadOnly = true;
            this.listDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumber,
            this.colDate,
            this.colFirm,
            this.colUser,
            this.colItemCount});
            this.listDataGridView.Name = "listDataGridView";
            // 
            // colNumber
            // 
            this.colNumber.DataPropertyName = "ShipmentId";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNumber.DefaultCellStyle = dataGridViewCellStyle1;
            this.colNumber.HeaderText = "№";
            this.colNumber.Name = "colNumber";
            this.colNumber.Width = 70;
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "ShipmentDate";
            dataGridViewCellStyle2.Format = "dd.MM.yyyy";
            this.colDate.DefaultCellStyle = dataGridViewCellStyle2;
            this.colDate.HeaderText = "Дата";
            this.colDate.Name = "colDate";
            this.colDate.Width = 100;
            // 
            // colFirm
            // 
            this.colFirm.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colFirm.DataPropertyName = "CompanyName";
            this.colFirm.HeaderText = "Покупатель";
            this.colFirm.Name = "colFirm";
            // 
            // colUser
            // 
            this.colUser.DataPropertyName = "UserName";
            this.colUser.HeaderText = "Оформил";
            this.colUser.Name = "colUser";
            this.colUser.Width = 200;
            // 
            // colItemCount
            // 
            this.colItemCount.DataPropertyName = "ItemCount";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colItemCount.DefaultCellStyle = dataGridViewCellStyle3;
            this.colItemCount.HeaderText = "Позиций";
            this.colItemCount.Name = "colItemCount";
            this.colItemCount.Width = 80;
            // 
            // pnlLines
            // 
            this.pnlLines.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLines.Size = new System.Drawing.Size(1000, 230);
            this.pnlLines.Name = "pnlLines";
            this.pnlLines.Controls.Add(this.linesDataGridView);
            this.pnlLines.Controls.Add(this.lblLines);
            // 
            // linesDataGridView
            // 
            this.linesDataGridView.AllowUserToAddRows = false;
            this.linesDataGridView.AllowUserToDeleteRows = false;
            this.linesDataGridView.AutoGenerateColumns = false;
            this.linesDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.linesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.linesDataGridView.DataSource = this.shipmentLinesBindingSource;
            this.linesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.linesDataGridView.MultiSelect = false;
            this.linesDataGridView.RowHeadersVisible = false;
            this.linesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.linesDataGridView.ReadOnly = true;
            this.linesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProductName,
            this.colUnitName,
            this.colShelf,
            this.colQuantity});
            this.linesDataGridView.Name = "linesDataGridView";
            // 
            // colProductName
            // 
            this.colProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colProductName.DataPropertyName = "ProductName";
            this.colProductName.HeaderText = "Товар";
            this.colProductName.Name = "colProductName";
            // 
            // colUnitName
            // 
            this.colUnitName.DataPropertyName = "UnitName";
            this.colUnitName.HeaderText = "Ед. изм.";
            this.colUnitName.Name = "colUnitName";
            this.colUnitName.Width = 90;
            // 
            // colShelf
            // 
            this.colShelf.DataPropertyName = "Shelf";
            this.colShelf.HeaderText = "Полка";
            this.colShelf.Name = "colShelf";
            this.colShelf.Width = 80;
            // 
            // colQuantity
            // 
            this.colQuantity.DataPropertyName = "Quantity";
            dataGridViewCellStyle4.Format = "0.###";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colQuantity.DefaultCellStyle = dataGridViewCellStyle4;
            this.colQuantity.HeaderText = "Количество";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Width = 120;
            // 
            // lblLines
            // 
            this.lblLines.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.lblLines.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLines.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLines.Padding = new System.Windows.Forms.Padding(8, 5, 0, 0);
            this.lblLines.Size = new System.Drawing.Size(1000, 28);
            this.lblLines.Text = "Позиции выбранного расходной накладной";
            this.lblLines.Name = "lblLines";
            // 
            // pnlButtons
            // 
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlButtons.Size = new System.Drawing.Size(1000, 50);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Controls.Add(this.btnNew);
            this.pnlButtons.Controls.Add(this.btnPrint);
            this.pnlButtons.Controls.Add(this.btnRefresh);
            // 
            // btnNew
            // 
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Size = new System.Drawing.Size(170, 32);
            this.btnNew.Text = "Новая накладная";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Location = new System.Drawing.Point(12, 9);
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Name = "btnNew";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Size = new System.Drawing.Size(170, 32);
            this.btnPrint.Text = "Печать документа";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Location = new System.Drawing.Point(190, 9);
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Size = new System.Drawing.Size(110, 32);
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Location = new System.Drawing.Point(368, 9);
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1000, 50);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.lblTitle);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(14, 11);
            this.lblTitle.Text = "Журнал расходных накладных";
            this.lblTitle.Name = "lblTitle";
            // 
            // ShipmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.listDataGridView);
            this.Controls.Add(this.pnlLines);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "ShipmentsForm";
            this.Text = "Расход товара";
            this.Load += new System.EventHandler(this.ShipmentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentListBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.shipmentLinesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.listDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.linesDataGridView)).EndInit();
            this.pnlLines.ResumeLayout(false);
            this.pnlLines.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private WarehouseApp.WarehouseDataSet warehouseDataSet;
        private System.Windows.Forms.BindingSource shipmentListBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.ShipmentListTableAdapter shipmentListTableAdapter;
        private System.Windows.Forms.BindingSource shipmentLinesBindingSource;
        private WarehouseApp.WarehouseDataSetTableAdapters.ShipmentLinesTableAdapter shipmentLinesTableAdapter;
        private System.Windows.Forms.DataGridView listDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFirm;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCount;
        private System.Windows.Forms.Panel pnlLines;
        private System.Windows.Forms.DataGridView linesDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShelf;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.Label lblLines;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
    }
}
