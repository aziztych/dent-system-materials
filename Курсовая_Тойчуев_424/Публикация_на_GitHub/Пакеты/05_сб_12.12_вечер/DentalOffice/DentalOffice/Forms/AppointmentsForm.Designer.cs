namespace DentalOffice
{
    partial class AppointmentsForm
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
            this.dentalOfficeDataSet = new DentalOffice.DentalOfficeDataSet();
            this.scheduleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.scheduleTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.ScheduleTableAdapter();
            this.doctorsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.doctorsTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.DoctorsTableAdapter();
            this.appointmentsTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.AppointmentsTableAdapter();
            this.scheduleDataGridView = new System.Windows.Forms.DataGridView();
            this.colStartTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEndTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatientPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoctorName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsPaid = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnCancelAppointment = new System.Windows.Forms.Button();
            this.btnNoShow = new System.Windows.Forms.Button();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnVisit = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.cbDoctor = new System.Windows.Forms.ComboBox();
            this.chkAllDoctors = new System.Windows.Forms.CheckBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnShow = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dentalOfficeDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scheduleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.doctorsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scheduleDataGridView)).BeginInit();
            this.flowButtons.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // dentalOfficeDataSet
            // 
            this.dentalOfficeDataSet.DataSetName = "DentalOfficeDataSet";
            this.dentalOfficeDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // scheduleBindingSource
            // 
            this.scheduleBindingSource.DataMember = "Schedule";
            this.scheduleBindingSource.DataSource = this.dentalOfficeDataSet;
            // 
            // scheduleTableAdapter
            // 
            this.scheduleTableAdapter.ClearBeforeFill = true;
            // 
            // doctorsBindingSource
            // 
            this.doctorsBindingSource.DataMember = "Doctors";
            this.doctorsBindingSource.DataSource = this.dentalOfficeDataSet;
            // 
            // doctorsTableAdapter
            // 
            this.doctorsTableAdapter.ClearBeforeFill = true;
            // 
            // appointmentsTableAdapter
            // 
            this.appointmentsTableAdapter.ClearBeforeFill = true;
            // 
            // scheduleDataGridView
            // 
            this.scheduleDataGridView.AllowUserToAddRows = false;
            this.scheduleDataGridView.AllowUserToDeleteRows = false;
            this.scheduleDataGridView.AutoGenerateColumns = false;
            this.scheduleDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.scheduleDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.scheduleDataGridView.DataSource = this.scheduleBindingSource;
            this.scheduleDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scheduleDataGridView.MultiSelect = false;
            this.scheduleDataGridView.RowHeadersVisible = false;
            this.scheduleDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.scheduleDataGridView.ReadOnly = true;
            this.scheduleDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStartTime,
            this.colEndTime,
            this.colPatientName,
            this.colPatientPhone,
            this.colDoctorName,
            this.colStatusName,
            this.colTotal,
            this.colIsPaid});
            this.scheduleDataGridView.Name = "scheduleDataGridView";
            this.scheduleDataGridView.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.scheduleDataGridView_CellFormatting);
            // 
            // colStartTime
            // 
            this.colStartTime.DataPropertyName = "StartTime";
            dataGridViewCellStyle1.Format = "dd.MM.yyyy HH:mm";
            this.colStartTime.DefaultCellStyle = dataGridViewCellStyle1;
            this.colStartTime.HeaderText = "Начало";
            this.colStartTime.Name = "colStartTime";
            this.colStartTime.Width = 130;
            // 
            // colEndTime
            // 
            this.colEndTime.DataPropertyName = "EndTime";
            dataGridViewCellStyle2.Format = "HH:mm";
            this.colEndTime.DefaultCellStyle = dataGridViewCellStyle2;
            this.colEndTime.HeaderText = "Конец";
            this.colEndTime.Name = "colEndTime";
            this.colEndTime.Width = 70;
            // 
            // colPatientName
            // 
            this.colPatientName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPatientName.DataPropertyName = "PatientName";
            this.colPatientName.HeaderText = "Пациент";
            this.colPatientName.Name = "colPatientName";
            // 
            // colPatientPhone
            // 
            this.colPatientPhone.DataPropertyName = "PatientPhone";
            this.colPatientPhone.HeaderText = "Телефон";
            this.colPatientPhone.Name = "colPatientPhone";
            this.colPatientPhone.Width = 140;
            // 
            // colDoctorName
            // 
            this.colDoctorName.DataPropertyName = "DoctorName";
            this.colDoctorName.HeaderText = "Врач";
            this.colDoctorName.Name = "colDoctorName";
            this.colDoctorName.Width = 160;
            // 
            // colStatusName
            // 
            this.colStatusName.DataPropertyName = "StatusName";
            this.colStatusName.HeaderText = "Состояние";
            this.colStatusName.Name = "colStatusName";
            this.colStatusName.Width = 110;
            // 
            // colTotal
            // 
            this.colTotal.DataPropertyName = "Total";
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTotal.DefaultCellStyle = dataGridViewCellStyle3;
            this.colTotal.HeaderText = "Сумма, руб.";
            this.colTotal.Name = "colTotal";
            this.colTotal.Width = 100;
            // 
            // colIsPaid
            // 
            this.colIsPaid.DataPropertyName = "IsPaid";
            this.colIsPaid.HeaderText = "Оплачен";
            this.colIsPaid.Name = "colIsPaid";
            this.colIsPaid.Width = 75;
            // 
            // flowButtons
            // 
            this.flowButtons.BackColor = System.Drawing.Color.FromArgb(((232)), ((241)), ((250)));
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowButtons.Padding = new System.Windows.Forms.Padding(8);
            this.flowButtons.Size = new System.Drawing.Size(1150, 52);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.Controls.Add(this.btnNew);
            this.flowButtons.Controls.Add(this.btnEdit);
            this.flowButtons.Controls.Add(this.btnCancelAppointment);
            this.flowButtons.Controls.Add(this.btnNoShow);
            this.flowButtons.Controls.Add(this.btnPay);
            this.flowButtons.Controls.Add(this.btnVisit);
            this.flowButtons.Controls.Add(this.btnClose);
            // 
            // btnNew
            // 
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Size = new System.Drawing.Size(145, 32);
            this.btnNew.Text = "Новая запись";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Name = "btnNew";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Size = new System.Drawing.Size(145, 32);
            this.btnEdit.Text = "Изменить";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCancelAppointment
            // 
            this.btnCancelAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelAppointment.Size = new System.Drawing.Size(145, 32);
            this.btnCancelAppointment.Text = "Отменить запись";
            this.btnCancelAppointment.UseVisualStyleBackColor = false;
            this.btnCancelAppointment.BackColor = System.Drawing.Color.White;
            this.btnCancelAppointment.Name = "btnCancelAppointment";
            this.btnCancelAppointment.Click += new System.EventHandler(this.btnCancelAppointment_Click);
            // 
            // btnNoShow
            // 
            this.btnNoShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNoShow.Size = new System.Drawing.Size(145, 32);
            this.btnNoShow.Text = "Неявка";
            this.btnNoShow.UseVisualStyleBackColor = false;
            this.btnNoShow.BackColor = System.Drawing.Color.White;
            this.btnNoShow.Name = "btnNoShow";
            this.btnNoShow.Click += new System.EventHandler(this.btnNoShow_Click);
            // 
            // btnPay
            // 
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.Size = new System.Drawing.Size(145, 32);
            this.btnPay.Text = "Отметить оплату";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnPay.ForeColor = System.Drawing.Color.White;
            this.btnPay.Name = "btnPay";
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // btnVisit
            // 
            this.btnVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisit.Size = new System.Drawing.Size(145, 32);
            this.btnVisit.Text = "Провести приём";
            this.btnVisit.UseVisualStyleBackColor = false;
            this.btnVisit.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnVisit.ForeColor = System.Drawing.Color.White;
            this.btnVisit.Name = "btnVisit";
            this.btnVisit.Click += new System.EventHandler(this.btnVisit_Click);
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Size = new System.Drawing.Size(145, 32);
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Name = "btnClose";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(((232)), ((241)), ((250)));
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Size = new System.Drawing.Size(1150, 50);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Controls.Add(this.lblDoctor);
            this.pnlFilter.Controls.Add(this.cbDoctor);
            this.pnlFilter.Controls.Add(this.chkAllDoctors);
            this.pnlFilter.Controls.Add(this.lblFrom);
            this.pnlFilter.Controls.Add(this.dtpFrom);
            this.pnlFilter.Controls.Add(this.lblTo);
            this.pnlFilter.Controls.Add(this.dtpTo);
            this.pnlFilter.Controls.Add(this.btnShow);
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Location = new System.Drawing.Point(12, 15);
            this.lblDoctor.Text = "Врач:";
            this.lblDoctor.Name = "lblDoctor";
            // 
            // cbDoctor
            // 
            this.cbDoctor.DataSource = this.doctorsBindingSource;
            this.cbDoctor.DisplayMember = "FullName";
            this.cbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDoctor.Location = new System.Drawing.Point(58, 12);
            this.cbDoctor.Size = new System.Drawing.Size(250, 25);
            this.cbDoctor.ValueMember = "DoctorId";
            this.cbDoctor.Name = "cbDoctor";
            // 
            // chkAllDoctors
            // 
            this.chkAllDoctors.AutoSize = true;
            this.chkAllDoctors.Checked = true;
            this.chkAllDoctors.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAllDoctors.Location = new System.Drawing.Point(320, 14);
            this.chkAllDoctors.Text = "Все врачи";
            this.chkAllDoctors.Name = "chkAllDoctors";
            this.chkAllDoctors.CheckedChanged += new System.EventHandler(this.chkAllDoctors_CheckedChanged);
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(430, 15);
            this.lblFrom.Text = "Период с";
            this.lblFrom.Name = "lblFrom";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(496, 12);
            this.dtpFrom.Size = new System.Drawing.Size(130, 25);
            this.dtpFrom.Name = "dtpFrom";
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(636, 15);
            this.lblTo.Text = "по";
            this.lblTo.Name = "lblTo";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(662, 12);
            this.dtpTo.Size = new System.Drawing.Size(130, 25);
            this.dtpTo.Name = "dtpTo";
            // 
            // btnShow
            // 
            this.btnShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShow.Size = new System.Drawing.Size(110, 32);
            this.btnShow.Text = "Показать";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Location = new System.Drawing.Point(808, 9);
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.Name = "btnShow";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1150, 50);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.lblTitle);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(14, 11);
            this.lblTitle.Text = "Расписание приёмов";
            this.lblTitle.Name = "lblTitle";
            // 
            // AppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1150, 640);
            this.Controls.Add(this.scheduleDataGridView);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1000, 500);
            this.Name = "AppointmentsForm";
            this.Text = "Расписание приёмов";
            this.Load += new System.EventHandler(this.AppointmentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dentalOfficeDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scheduleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.doctorsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scheduleDataGridView)).EndInit();
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DentalOffice.DentalOfficeDataSet dentalOfficeDataSet;
        private System.Windows.Forms.BindingSource scheduleBindingSource;
        private DentalOffice.DentalOfficeDataSetTableAdapters.ScheduleTableAdapter scheduleTableAdapter;
        private System.Windows.Forms.BindingSource doctorsBindingSource;
        private DentalOffice.DentalOfficeDataSetTableAdapters.DoctorsTableAdapter doctorsTableAdapter;
        private DentalOffice.DentalOfficeDataSetTableAdapters.AppointmentsTableAdapter appointmentsTableAdapter;
        private System.Windows.Forms.DataGridView scheduleDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStartTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEndTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatientName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatientPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoctorName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatusName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsPaid;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnCancelAppointment;
        private System.Windows.Forms.Button btnNoShow;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnVisit;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.ComboBox cbDoctor;
        private System.Windows.Forms.CheckBox chkAllDoctors;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
    }
}
