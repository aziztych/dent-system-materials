namespace DentalOffice
{
    partial class MainForm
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
            this.flowMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPatients = new System.Windows.Forms.Button();
            this.btnSchedule = new System.Windows.Forms.Button();
            this.btnDoctors = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.flowMenu.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowMenu
            // 
            this.flowMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowMenu.Padding = new System.Windows.Forms.Padding(24, 20, 24, 10);
            this.flowMenu.Name = "flowMenu";
            this.flowMenu.Controls.Add(this.btnPatients);
            this.flowMenu.Controls.Add(this.btnSchedule);
            this.flowMenu.Controls.Add(this.btnDoctors);
            this.flowMenu.Controls.Add(this.btnServices);
            this.flowMenu.Controls.Add(this.btnUsers);
            this.flowMenu.Controls.Add(this.btnReport);
            // 
            // btnPatients
            // 
            this.btnPatients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatients.Size = new System.Drawing.Size(285, 56);
            this.btnPatients.Text = "Пациенты";
            this.btnPatients.UseVisualStyleBackColor = false;
            this.btnPatients.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnPatients.ForeColor = System.Drawing.Color.White;
            this.btnPatients.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnPatients.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPatients.Name = "btnPatients";
            this.btnPatients.Click += new System.EventHandler(this.btnPatients_Click);
            // 
            // btnSchedule
            // 
            this.btnSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSchedule.Size = new System.Drawing.Size(285, 56);
            this.btnSchedule.Text = "Расписание приёмов";
            this.btnSchedule.UseVisualStyleBackColor = false;
            this.btnSchedule.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnSchedule.ForeColor = System.Drawing.Color.White;
            this.btnSchedule.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnSchedule.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSchedule.Name = "btnSchedule";
            this.btnSchedule.Click += new System.EventHandler(this.btnSchedule_Click);
            // 
            // btnDoctors
            // 
            this.btnDoctors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoctors.Size = new System.Drawing.Size(285, 56);
            this.btnDoctors.Text = "Врачи и специальности";
            this.btnDoctors.UseVisualStyleBackColor = false;
            this.btnDoctors.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnDoctors.ForeColor = System.Drawing.Color.White;
            this.btnDoctors.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnDoctors.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDoctors.Name = "btnDoctors";
            this.btnDoctors.Click += new System.EventHandler(this.btnDoctors_Click);
            // 
            // btnServices
            // 
            this.btnServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServices.Size = new System.Drawing.Size(285, 56);
            this.btnServices.Text = "Услуги и цены";
            this.btnServices.UseVisualStyleBackColor = false;
            this.btnServices.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnServices.ForeColor = System.Drawing.Color.White;
            this.btnServices.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnServices.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnServices.Name = "btnServices";
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Size = new System.Drawing.Size(285, 56);
            this.btnUsers.Text = "Пользователи";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnReport
            // 
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.Size = new System.Drawing.Size(285, 56);
            this.btnReport.Text = "Отчёт по приёмам";
            this.btnReport.UseVisualStyleBackColor = false;
            this.btnReport.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.btnReport.ForeColor = System.Drawing.Color.White;
            this.btnReport.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnReport.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReport.Name = "btnReport";
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((232)), ((241)), ((250)));
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(640, 54);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Controls.Add(this.lblHint);
            this.pnlBottom.Controls.Add(this.btnExit);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(24, 18);
            this.lblHint.Text = "Доступны только разделы, разрешённые вашей роли";
            this.lblHint.Name = "lblHint";
            // 
            // btnExit
            // 
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Size = new System.Drawing.Size(110, 32);
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Location = new System.Drawing.Point(506, 11);
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.Name = "btnExit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((31)), ((111)), ((178)));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(640, 74);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblUser);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(22, 8);
            this.lblTitle.Text = "Офис стоматолога";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Location = new System.Drawing.Point(24, 44);
            this.lblUser.Text = "";
            this.lblUser.Name = "lblUser";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(640, 440);
            this.Controls.Add(this.flowMenu);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "MainForm";
            this.Text = "Офис стоматолога";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.flowMenu.ResumeLayout(false);
            this.flowMenu.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowMenu;
        private System.Windows.Forms.Button btnPatients;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Button btnDoctors;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
    }
}
