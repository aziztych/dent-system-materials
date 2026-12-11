namespace DentalOffice
{
    partial class DoctorsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dentalOfficeDataSet = new DentalOffice.DentalOfficeDataSet();
            this.doctorsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.doctorsTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.DoctorsTableAdapter();
            this.specialtiesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.specialtiesTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.SpecialtiesTableAdapter();
            this.doctorSpecialtiesTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.DoctorSpecialtiesTableAdapter();
            this.usersTableAdapter = new DentalOffice.DentalOfficeDataSetTableAdapters.UsersTableAdapter();
            this.tableAdapterManager = new DentalOffice.DentalOfficeDataSetTableAdapters.TableAdapterManager();
            this.doctorsDataGridView = new System.Windows.Forms.DataGridView();
            this.colLastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMiddleName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCabinet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblDoctorSpecialties = new System.Windows.Forms.Label();
            this.clbSpecialties = new System.Windows.Forms.CheckedListBox();
            this.lblSpecialties = new System.Windows.Forms.Label();
            this.pnlSpecialties = new System.Windows.Forms.Panel();
            this.specialtiesDataGridView = new System.Windows.Forms.DataGridView();
            this.colSpecialtyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAddSpecialty = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dentalOfficeDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.doctorsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.specialtiesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.doctorsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.specialtiesDataGridView)).BeginInit();
            this.flowButtons.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlSpecialties.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // dentalOfficeDataSet
            // 
            this.dentalOfficeDataSet.DataSetName = "DentalOfficeDataSet";
            this.dentalOfficeDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // doctorsBindingSource
            // 
            this.doctorsBindingSource.DataMember = "Doctors";
            this.doctorsBindingSource.DataSource = this.dentalOfficeDataSet;
            this.doctorsBindingSource.CurrentChanged += new System.EventHandler(this.doctorsBindingSource_CurrentChanged);
            // 
            // doctorsTableAdapter
            // 
            this.doctorsTableAdapter.ClearBeforeFill = true;
            // 
            // specialtiesBindingSource
            // 
            this.specialtiesBindingSource.DataMember = "Specialties";
            this.specialtiesBindingSource.DataSource = this.dentalOfficeDataSet;
            // 
            // specialtiesTableAdapter
            // 
            this.specialtiesTableAdapter.ClearBeforeFill = true;
            // 
            // doctorSpecialtiesTableAdapter
            // 
            this.doctorSpecialtiesTableAdapter.ClearBeforeFill = true;
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.DoctorsTableAdapter = this.doctorsTableAdapter;
            this.tableAdapterManager.SpecialtiesTableAdapter = this.specialtiesTableAdapter;
            this.tableAdapterManager.DoctorSpecialtiesTableAdapter = this.doctorSpecialtiesTableAdapter;
            this.tableAdapterManager.UpdateOrder = DentalOffice.DentalOfficeDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // doctorsDataGridView
            // 
            this.doctorsDataGridView.AllowUserToAddRows = false;
            this.doctorsDataGridView.AllowUserToDeleteRows = false;
            this.doctorsDataGridView.AutoGenerateColumns = false;
            this.doctorsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.doctorsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.doctorsDataGridView.DataSource = this.doctorsBindingSource;
            this.doctorsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.doctorsDataGridView.MultiSelect = false;
            this.doctorsDataGridView.RowHeadersVisible = false;
            this.doctorsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.doctorsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLastName,
            this.colFirstName,
            this.colMiddleName,
            this.colPhone,
            this.colCabinet,
            this.colIsActive});
            this.doctorsDataGridView.Name = "doctorsDataGridView";
            this.doctorsDataGridView.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.grid_DataError);
            // 
            // colLastName
            // 
            this.colLastName.DataPropertyName = "LastName";
            dataGridViewCellStyle1.DataSourceNullValue = "";
            this.colLastName.DefaultCellStyle = dataGridViewCellStyle1;
            this.colLastName.HeaderText = "Фамилия *";
            this.colLastName.Name = "colLastName";
            this.colLastName.Width = 130;
            // 
            // colFirstName
            // 
            this.colFirstName.DataPropertyName = "FirstName";
            dataGridViewCellStyle2.DataSourceNullValue = "";
            this.colFirstName.DefaultCellStyle = dataGridViewCellStyle2;
            this.colFirstName.HeaderText = "Имя *";
            this.colFirstName.Name = "colFirstName";
            this.colFirstName.Width = 110;
            // 
            // colMiddleName
            // 
            this.colMiddleName.DataPropertyName = "MiddleName";
            this.colMiddleName.HeaderText = "Отчество";
            this.colMiddleName.Name = "colMiddleName";
            this.colMiddleName.Width = 130;
            // 
            // colPhone
            // 
            this.colPhone.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPhone.DataPropertyName = "Phone";
            dataGridViewCellStyle3.DataSourceNullValue = "";
            this.colPhone.DefaultCellStyle = dataGridViewCellStyle3;
            this.colPhone.HeaderText = "Телефон *";
            this.colPhone.Name = "colPhone";
            // 
            // colCabinet
            // 
            this.colCabinet.DataPropertyName = "Cabinet";
            dataGridViewCellStyle4.DataSourceNullValue = "";
            this.colCabinet.DefaultCellStyle = dataGridViewCellStyle4;
            this.colCabinet.HeaderText = "Кабинет *";
            this.colCabinet.Name = "colCabinet";
            this.colCabinet.Width = 75;
            // 
            // colIsActive
            // 
            this.colIsActive.DataPropertyName = "IsActive";
            this.colIsActive.HeaderText = "Работает";
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.Width = 75;
            // 
            // flowButtons
            // 
            this.flowButtons.BackColor = System.Drawing.Color.FromArgb(((232)), ((241)), ((250)));
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowButtons.Padding = new System.Windows.Forms.Padding(8);
            this.flowButtons.Size = new System.Drawing.Size(1000, 52);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.Controls.Add(this.btnAdd);
            this.flowButtons.Controls.Add(this.btnDelete);
            this.flowButtons.Controls.Add(this.btnSave);
            this.flowButtons.Controls.Add(this.btnClose);
            // 
            // btnAdd
            // 
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Size = new System.Drawing.Size(145, 32);
            this.btnAdd.Text = "Добавить врача";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Size = new System.Drawing.Size(145, 32);
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Size = new System.Drawing.Size(145, 32);
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((232)), ((241)), ((250)));
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Size = new System.Drawing.Size(330, 476);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Controls.Add(this.lblDoctorSpecialties);
            this.pnlRight.Controls.Add(this.clbSpecialties);
            this.pnlRight.Controls.Add(this.lblSpecialties);
            this.pnlRight.Controls.Add(this.pnlSpecialties);
            this.pnlRight.Controls.Add(this.btnAddSpecialty);
            // 
            // lblDoctorSpecialties
            // 
            this.lblDoctorSpecialties.AutoSize = true;
            this.lblDoctorSpecialties.Location = new System.Drawing.Point(12, 10);
            this.lblDoctorSpecialties.Text = "Специальности выбранного врача:";
            this.lblDoctorSpecialties.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDoctorSpecialties.Name = "lblDoctorSpecialties";
            // 
            // clbSpecialties
            // 
            this.clbSpecialties.CheckOnClick = true;
            this.clbSpecialties.DataSource = this.specialtiesBindingSource;
            this.clbSpecialties.DisplayMember = "SpecialtyName";
            this.clbSpecialties.Location = new System.Drawing.Point(14, 36);
            this.clbSpecialties.Size = new System.Drawing.Size(302, 164);
            this.clbSpecialties.ValueMember = "SpecialtyId";
            this.clbSpecialties.Name = "clbSpecialties";
            this.clbSpecialties.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbSpecialties_ItemCheck);
            // 
            // lblSpecialties
            // 
            this.lblSpecialties.AutoSize = true;
            this.lblSpecialties.Location = new System.Drawing.Point(12, 214);
            this.lblSpecialties.Text = "Справочник специальностей:";
            this.lblSpecialties.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSpecialties.Name = "lblSpecialties";
            // 
            // pnlSpecialties
            // 
            this.pnlSpecialties.Location = new System.Drawing.Point(14, 240);
            this.pnlSpecialties.Size = new System.Drawing.Size(302, 170);
            this.pnlSpecialties.Name = "pnlSpecialties";
            this.pnlSpecialties.Controls.Add(this.specialtiesDataGridView);
            // 
            // specialtiesDataGridView
            // 
            this.specialtiesDataGridView.AllowUserToAddRows = false;
            this.specialtiesDataGridView.AllowUserToDeleteRows = false;
            this.specialtiesDataGridView.AutoGenerateColumns = false;
            this.specialtiesDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.specialtiesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.specialtiesDataGridView.DataSource = this.specialtiesBindingSource;
            this.specialtiesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.specialtiesDataGridView.MultiSelect = false;
            this.specialtiesDataGridView.RowHeadersVisible = false;
            this.specialtiesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.specialtiesDataGridView.ColumnHeadersVisible = false;
            this.specialtiesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSpecialtyName});
            this.specialtiesDataGridView.Name = "specialtiesDataGridView";
            this.specialtiesDataGridView.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.grid_DataError);
            // 
            // colSpecialtyName
            // 
            this.colSpecialtyName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSpecialtyName.DataPropertyName = "SpecialtyName";
            dataGridViewCellStyle5.DataSourceNullValue = "";
            this.colSpecialtyName.DefaultCellStyle = dataGridViewCellStyle5;
            this.colSpecialtyName.HeaderText = "Специальность";
            this.colSpecialtyName.Name = "colSpecialtyName";
            // 
            // btnAddSpecialty
            // 
            this.btnAddSpecialty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSpecialty.Size = new System.Drawing.Size(302, 32);
            this.btnAddSpecialty.Text = "Добавить специальность";
            this.btnAddSpecialty.UseVisualStyleBackColor = false;
            this.btnAddSpecialty.Location = new System.Drawing.Point(14, 420);
            this.btnAddSpecialty.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnAddSpecialty.ForeColor = System.Drawing.Color.White;
            this.btnAddSpecialty.Name = "btnAddSpecialty";
            this.btnAddSpecialty.Click += new System.EventHandler(this.btnAddSpecialty_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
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
            this.lblTitle.Text = "Врачи и специальности";
            this.lblTitle.Name = "lblTitle";
            // 
            // DoctorsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 580);
            this.Controls.Add(this.doctorsDataGridView);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1000, 580);
            this.Name = "DoctorsForm";
            this.Text = "Врачи и специальности";
            this.Load += new System.EventHandler(this.DoctorsForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DoctorsForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dentalOfficeDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.doctorsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.specialtiesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.doctorsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.specialtiesDataGridView)).EndInit();
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.pnlSpecialties.ResumeLayout(false);
            this.pnlSpecialties.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DentalOffice.DentalOfficeDataSet dentalOfficeDataSet;
        private System.Windows.Forms.BindingSource doctorsBindingSource;
        private DentalOffice.DentalOfficeDataSetTableAdapters.DoctorsTableAdapter doctorsTableAdapter;
        private System.Windows.Forms.BindingSource specialtiesBindingSource;
        private DentalOffice.DentalOfficeDataSetTableAdapters.SpecialtiesTableAdapter specialtiesTableAdapter;
        private DentalOffice.DentalOfficeDataSetTableAdapters.DoctorSpecialtiesTableAdapter doctorSpecialtiesTableAdapter;
        private DentalOffice.DentalOfficeDataSetTableAdapters.UsersTableAdapter usersTableAdapter;
        private DentalOffice.DentalOfficeDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView doctorsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMiddleName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCabinet;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsActive;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblDoctorSpecialties;
        private System.Windows.Forms.CheckedListBox clbSpecialties;
        private System.Windows.Forms.Label lblSpecialties;
        private System.Windows.Forms.Panel pnlSpecialties;
        private System.Windows.Forms.DataGridView specialtiesDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpecialtyName;
        private System.Windows.Forms.Button btnAddSpecialty;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
    }
}
