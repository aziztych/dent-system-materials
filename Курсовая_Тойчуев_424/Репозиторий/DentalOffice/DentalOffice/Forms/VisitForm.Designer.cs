namespace DentalOffice
{
    partial class VisitForm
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
            this.dentalOfficeDataSet = new DentalOffice.DentalOfficeDataSet();
            this.appointmentServicesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.appointmentServicesTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.AppointmentServicesTableAdapter();
            this.servicesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.servicesTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.ServicesTableAdapter();
            this.appointmentsTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.AppointmentsTableAdapter();
            this.patientsTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.PatientsTableAdapter();
            this.tableAdapterManager = new DentalOffice.DentalOfficeDataSetTableAdapters.TableAdapterManager();
            this.servicesDataGridView = new System.Windows.Forms.DataGridView();
            this.colService = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colTooth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineSum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblServices = new System.Windows.Forms.Label();
            this.pnlText = new System.Windows.Forms.Panel();
            this.lblComplaint = new System.Windows.Forms.Label();
            this.txtComplaint = new System.Windows.Forms.TextBox();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.lblPatient = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblAllergies = new System.Windows.Forms.Label();
            this.btnHistory = new System.Windows.Forms.Button();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnFinish = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dentalOfficeDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.appointmentServicesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.servicesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.servicesDataGridView)).BeginInit();
            this.pnlText.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // dentalOfficeDataSet
            // 
            this.dentalOfficeDataSet.DataSetName = "DentalOfficeDataSet";
            this.dentalOfficeDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // appointmentServicesBindingSource
            // 
            this.appointmentServicesBindingSource.DataMember = "AppointmentServices";
            this.appointmentServicesBindingSource.DataSource = this.dentalOfficeDataSet;
            this.appointmentServicesBindingSource.ListChanged += new System.ComponentModel.ListChangedEventHandler(this.appointmentServicesBindingSource_ListChanged);
            // 
            // appointmentServicesTableAdapter
            // 
            this.appointmentServicesTableAdapter.ClearBeforeFill = true;
            // 
            // servicesBindingSource
            // 
            this.servicesBindingSource.DataMember = "Services";
            this.servicesBindingSource.DataSource = this.dentalOfficeDataSet;
            // 
            // servicesTableAdapter
            // 
            this.servicesTableAdapter.ClearBeforeFill = true;
            // 
            // appointmentsTableAdapter
            // 
            this.appointmentsTableAdapter.ClearBeforeFill = true;
            // 
            // patientsTableAdapter
            // 
            this.patientsTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.AppointmentsTableAdapter = this.appointmentsTableAdapter;
            this.tableAdapterManager.AppointmentServicesTableAdapter = this.appointmentServicesTableAdapter;
            this.tableAdapterManager.UpdateOrder = DentalOffice.DentalOfficeDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // servicesDataGridView
            // 
            this.servicesDataGridView.AllowUserToAddRows = true;
            this.servicesDataGridView.AllowUserToDeleteRows = true;
            this.servicesDataGridView.AutoGenerateColumns = false;
            this.servicesDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.servicesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.servicesDataGridView.DataSource = this.appointmentServicesBindingSource;
            this.servicesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.servicesDataGridView.MultiSelect = false;
            this.servicesDataGridView.RowHeadersVisible = false;
            this.servicesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.servicesDataGridView.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.servicesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colService,
            this.colTooth,
            this.colQuantity,
            this.colPrice,
            this.colLineSum});
            this.servicesDataGridView.Name = "servicesDataGridView";
            this.servicesDataGridView.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.servicesDataGridView_CellValueChanged);
            this.servicesDataGridView.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.servicesDataGridView_DataError);
            // 
            // colService
            // 
            this.colService.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colService.DataPropertyName = "ServiceId";
            this.colService.HeaderText = "Услуга";
            this.colService.DataSource = this.servicesBindingSource;
            this.colService.DisplayMember = "ServiceName";
            this.colService.ValueMember = "ServiceId";
            this.colService.Name = "colService";
            // 
            // colTooth
            // 
            this.colTooth.DataPropertyName = "ToothNumber";
            this.colTooth.HeaderText = "Зуб";
            this.colTooth.Name = "colTooth";
            this.colTooth.Width = 70;
            // 
            // colQuantity
            // 
            this.colQuantity.DataPropertyName = "Quantity";
            this.colQuantity.HeaderText = "Кол-во";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Width = 80;
            // 
            // colPrice
            // 
            this.colPrice.DataPropertyName = "Price";
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrice.DefaultCellStyle = dataGridViewCellStyle1;
            this.colPrice.HeaderText = "Цена, руб.";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            this.colPrice.Width = 110;
            // 
            // colLineSum
            // 
            this.colLineSum.DataPropertyName = "LineSum";
            dataGridViewCellStyle2.Format = "N2";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colLineSum.DefaultCellStyle = dataGridViewCellStyle2;
            this.colLineSum.HeaderText = "Сумма, руб.";
            this.colLineSum.Name = "colLineSum";
            this.colLineSum.ReadOnly = true;
            this.colLineSum.Width = 110;
            // 
            // lblServices
            // 
            this.lblServices.BackColor = System.Drawing.Color.FromArgb(((232)), ((241)), ((250)));
            this.lblServices.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblServices.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblServices.Padding = new System.Windows.Forms.Padding(8, 5, 0, 0);
            this.lblServices.Size = new System.Drawing.Size(900, 28);
            this.lblServices.Text = "Оказанные услуги (номер зуба 11–48, для общих услуг можно не указывать)";
            this.lblServices.Name = "lblServices";
            // 
            // pnlText
            // 
            this.pnlText.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlText.Size = new System.Drawing.Size(900, 150);
            this.pnlText.Name = "pnlText";
            this.pnlText.Controls.Add(this.lblComplaint);
            this.pnlText.Controls.Add(this.txtComplaint);
            this.pnlText.Controls.Add(this.lblDiagnosis);
            this.pnlText.Controls.Add(this.txtDiagnosis);
            // 
            // lblComplaint
            // 
            this.lblComplaint.AutoSize = true;
            this.lblComplaint.Location = new System.Drawing.Point(14, 8);
            this.lblComplaint.Text = "Жалобы";
            this.lblComplaint.Name = "lblComplaint";
            // 
            // txtComplaint
            // 
            this.txtComplaint.Location = new System.Drawing.Point(14, 30);
            this.txtComplaint.Size = new System.Drawing.Size(420, 108);
            this.txtComplaint.MaxLength = 500;
            this.txtComplaint.Multiline = true;
            this.txtComplaint.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComplaint.Name = "txtComplaint";
            // 
            // lblDiagnosis
            // 
            this.lblDiagnosis.AutoSize = true;
            this.lblDiagnosis.Location = new System.Drawing.Point(450, 8);
            this.lblDiagnosis.Text = "Диагноз *";
            this.lblDiagnosis.Name = "lblDiagnosis";
            // 
            // txtDiagnosis
            // 
            this.txtDiagnosis.Location = new System.Drawing.Point(450, 30);
            this.txtDiagnosis.Size = new System.Drawing.Size(430, 108);
            this.txtDiagnosis.MaxLength = 500;
            this.txtDiagnosis.Multiline = true;
            this.txtDiagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDiagnosis.Name = "txtDiagnosis";
            // 
            // pnlInfo
            // 
            this.pnlInfo.BackColor = System.Drawing.Color.FromArgb(((232)), ((241)), ((250)));
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInfo.Size = new System.Drawing.Size(900, 92);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Controls.Add(this.lblPatient);
            this.pnlInfo.Controls.Add(this.lblTime);
            this.pnlInfo.Controls.Add(this.lblAllergies);
            this.pnlInfo.Controls.Add(this.btnHistory);
            // 
            // lblPatient
            // 
            this.lblPatient.AutoSize = true;
            this.lblPatient.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPatient.Location = new System.Drawing.Point(14, 8);
            this.lblPatient.Text = "";
            this.lblPatient.Name = "lblPatient";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(16, 36);
            this.lblTime.Text = "";
            this.lblTime.Name = "lblTime";
            // 
            // lblAllergies
            // 
            this.lblAllergies.AutoSize = true;
            this.lblAllergies.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAllergies.ForeColor = System.Drawing.Color.FromArgb(((192)), ((57)), ((43)));
            this.lblAllergies.Location = new System.Drawing.Point(16, 62);
            this.lblAllergies.Text = "";
            this.lblAllergies.Name = "lblAllergies";
            // 
            // btnHistory
            // 
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Size = new System.Drawing.Size(168, 32);
            this.btnHistory.Text = "История посещений";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Location = new System.Drawing.Point(716, 10);
            this.btnHistory.BackColor = System.Drawing.Color.White;
            this.btnHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((232)), ((241)), ((250)));
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(900, 56);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Controls.Add(this.lblTotal);
            this.pnlBottom.Controls.Add(this.btnFinish);
            this.pnlBottom.Controls.Add(this.btnClose);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotal.Location = new System.Drawing.Point(14, 16);
            this.lblTotal.Text = "Итого: 0,00 руб.";
            this.lblTotal.Name = "lblTotal";
            // 
            // btnFinish
            // 
            this.btnFinish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinish.Size = new System.Drawing.Size(170, 34);
            this.btnFinish.Text = "Завершить приём";
            this.btnFinish.UseVisualStyleBackColor = false;
            this.btnFinish.Location = new System.Drawing.Point(590, 11);
            this.btnFinish.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnFinish.ForeColor = System.Drawing.Color.White;
            this.btnFinish.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Size = new System.Drawing.Size(114, 34);
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Location = new System.Drawing.Point(770, 11);
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Name = "btnClose";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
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
            this.lblTitle.Text = "Проведение приёма";
            this.lblTitle.Name = "lblTitle";
            // 
            // VisitForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 660);
            this.Controls.Add(this.servicesDataGridView);
            this.Controls.Add(this.lblServices);
            this.Controls.Add(this.pnlText);
            this.Controls.Add(this.pnlInfo);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "VisitForm";
            this.Text = "Проведение приёма";
            this.Load += new System.EventHandler(this.VisitForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.VisitForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dentalOfficeDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.appointmentServicesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.servicesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.servicesDataGridView)).EndInit();
            this.pnlText.ResumeLayout(false);
            this.pnlText.PerformLayout();
            this.pnlInfo.ResumeLayout(false);
            this.pnlInfo.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DentalOffice.DentalOfficeDataSet dentalOfficeDataSet;
        private System.Windows.Forms.BindingSource appointmentServicesBindingSource;
        private DentalOffice.DentalOfficeDataSetTableAdapters.AppointmentServicesTableAdapter appointmentServicesTableAdapter;
        private System.Windows.Forms.BindingSource servicesBindingSource;
        private DentalOffice.DentalOfficeDataSetTableAdapters.ServicesTableAdapter servicesTableAdapter;
        private DentalOffice.DentalOfficeDataSetTableAdapters.AppointmentsTableAdapter appointmentsTableAdapter;
        private DentalOffice.DentalOfficeDataSetTableAdapters.PatientsTableAdapter patientsTableAdapter;
        private DentalOffice.DentalOfficeDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView servicesDataGridView;
        private System.Windows.Forms.DataGridViewComboBoxColumn colService;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTooth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineSum;
        private System.Windows.Forms.Label lblServices;
        private System.Windows.Forms.Panel pnlText;
        private System.Windows.Forms.Label lblComplaint;
        private System.Windows.Forms.TextBox txtComplaint;
        private System.Windows.Forms.Label lblDiagnosis;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblAllergies;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnFinish;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
    }
}
