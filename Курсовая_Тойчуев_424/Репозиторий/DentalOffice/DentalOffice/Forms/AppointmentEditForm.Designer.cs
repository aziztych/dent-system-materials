namespace DentalOffice
{
    partial class AppointmentEditForm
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
            this.dentalOfficeDataSet = new DentalOffice.DentalOfficeDataSet();
            this.patientsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.patientsTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.PatientsTableAdapter();
            this.doctorsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.doctorsTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.DoctorsTableAdapter();
            this.appointmentsTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.AppointmentsTableAdapter();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cbPatient = new System.Windows.Forms.ComboBox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.cbDoctor = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblTime = new System.Windows.Forms.Label();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.lblDuration = new System.Windows.Forms.Label();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.lblComplaint = new System.Windows.Forms.Label();
            this.txtComplaint = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dentalOfficeDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.patientsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.doctorsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // dentalOfficeDataSet
            // 
            this.dentalOfficeDataSet.DataSetName = "DentalOfficeDataSet";
            this.dentalOfficeDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // patientsBindingSource
            // 
            this.patientsBindingSource.DataMember = "Patients";
            this.patientsBindingSource.DataSource = this.dentalOfficeDataSet;
            // 
            // patientsTableAdapter
            // 
            this.patientsTableAdapter.ClearBeforeFill = true;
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
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(520, 50);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.lblTitle);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(14, 11);
            this.lblTitle.Text = "Запись на приём";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblPatient
            // 
            this.lblPatient.AutoSize = true;
            this.lblPatient.Location = new System.Drawing.Point(20, 75);
            this.lblPatient.Text = "Пациент *";
            this.lblPatient.Name = "lblPatient";
            // 
            // cbPatient
            // 
            this.cbPatient.DataSource = this.patientsBindingSource;
            this.cbPatient.DisplayMember = "FullName";
            this.cbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPatient.Location = new System.Drawing.Point(170, 72);
            this.cbPatient.Size = new System.Drawing.Size(320, 25);
            this.cbPatient.ValueMember = "PatientId";
            this.cbPatient.Name = "cbPatient";
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Location = new System.Drawing.Point(20, 111);
            this.lblDoctor.Text = "Врач *";
            this.lblDoctor.Name = "lblDoctor";
            // 
            // cbDoctor
            // 
            this.cbDoctor.DataSource = this.doctorsBindingSource;
            this.cbDoctor.DisplayMember = "FullName";
            this.cbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDoctor.Location = new System.Drawing.Point(170, 108);
            this.cbDoctor.Size = new System.Drawing.Size(320, 25);
            this.cbDoctor.ValueMember = "DoctorId";
            this.cbDoctor.Name = "cbDoctor";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(20, 147);
            this.lblDate.Text = "Дата *";
            this.lblDate.Name = "lblDate";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(170, 144);
            this.dtpDate.Size = new System.Drawing.Size(140, 25);
            this.dtpDate.Name = "dtpDate";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(20, 183);
            this.lblTime.Text = "Время начала *";
            this.lblTime.Name = "lblTime";
            // 
            // dtpTime
            // 
            this.dtpTime.CustomFormat = "HH:mm";
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTime.Location = new System.Drawing.Point(170, 180);
            this.dtpTime.ShowUpDown = true;
            this.dtpTime.Size = new System.Drawing.Size(90, 25);
            this.dtpTime.Name = "dtpTime";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(20, 219);
            this.lblDuration.Text = "Длительность, мин *";
            this.lblDuration.Name = "lblDuration";
            // 
            // numDuration
            // 
            this.numDuration.Increment = new decimal(new int[] { 15, 0, 0, 0});
            this.numDuration.Location = new System.Drawing.Point(170, 216);
            this.numDuration.Maximum = new decimal(new int[] { 480, 0, 0, 0});
            this.numDuration.Minimum = new decimal(new int[] { 15, 0, 0, 0});
            this.numDuration.Size = new System.Drawing.Size(90, 25);
            this.numDuration.Value = new decimal(new int[] { 30, 0, 0, 0});
            this.numDuration.Name = "numDuration";
            // 
            // lblComplaint
            // 
            this.lblComplaint.AutoSize = true;
            this.lblComplaint.Location = new System.Drawing.Point(20, 255);
            this.lblComplaint.Text = "Жалобы";
            this.lblComplaint.Name = "lblComplaint";
            // 
            // txtComplaint
            // 
            this.txtComplaint.Location = new System.Drawing.Point(170, 252);
            this.txtComplaint.Size = new System.Drawing.Size(320, 60);
            this.txtComplaint.MaxLength = 500;
            this.txtComplaint.Multiline = true;
            this.txtComplaint.Name = "txtComplaint";
            // 
            // lblError
            // 
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((192)), ((57)), ((43)));
            this.lblError.Location = new System.Drawing.Point(20, 318);
            this.lblError.Size = new System.Drawing.Size(470, 40);
            this.lblError.Text = "";
            this.lblError.Name = "lblError";
            // 
            // btnSave
            // 
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Location = new System.Drawing.Point(270, 368);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Size = new System.Drawing.Size(100, 34);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Location = new System.Drawing.Point(390, 368);
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            // 
            // AppointmentEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 420);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblPatient);
            this.Controls.Add(this.cbPatient);
            this.Controls.Add(this.lblDoctor);
            this.Controls.Add(this.cbDoctor);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.dtpTime);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.numDuration);
            this.Controls.Add(this.lblComplaint);
            this.Controls.Add(this.txtComplaint);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "AppointmentEditForm";
            this.Text = "Запись на приём";
            this.Load += new System.EventHandler(this.AppointmentEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dentalOfficeDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.patientsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.doctorsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DentalOffice.DentalOfficeDataSet dentalOfficeDataSet;
        private System.Windows.Forms.BindingSource patientsBindingSource;
        private DentalOffice.DentalOfficeDataSetTableAdapters.PatientsTableAdapter patientsTableAdapter;
        private System.Windows.Forms.BindingSource doctorsBindingSource;
        private DentalOffice.DentalOfficeDataSetTableAdapters.DoctorsTableAdapter doctorsTableAdapter;
        private DentalOffice.DentalOfficeDataSetTableAdapters.AppointmentsTableAdapter appointmentsTableAdapter;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cbPatient;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.ComboBox cbDoctor;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown numDuration;
        private System.Windows.Forms.Label lblComplaint;
        private System.Windows.Forms.TextBox txtComplaint;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
