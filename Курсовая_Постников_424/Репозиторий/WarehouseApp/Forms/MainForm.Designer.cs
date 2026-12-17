namespace WarehouseApp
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
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnReceipts = new System.Windows.Forms.Button();
            this.btnShipments = new System.Windows.Forms.Button();
            this.btnFirms = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnUnits = new System.Windows.Forms.Button();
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
            this.flowMenu.Controls.Add(this.btnProducts);
            this.flowMenu.Controls.Add(this.btnReceipts);
            this.flowMenu.Controls.Add(this.btnShipments);
            this.flowMenu.Controls.Add(this.btnFirms);
            this.flowMenu.Controls.Add(this.btnReports);
            this.flowMenu.Controls.Add(this.btnUsers);
            this.flowMenu.Controls.Add(this.btnUnits);
            // 
            // btnProducts
            // 
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Size = new System.Drawing.Size(285, 56);
            this.btnProducts.Text = "Товары и остатки";
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnReceipts
            // 
            this.btnReceipts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceipts.Size = new System.Drawing.Size(285, 56);
            this.btnReceipts.Text = "Приход товара";
            this.btnReceipts.UseVisualStyleBackColor = false;
            this.btnReceipts.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnReceipts.ForeColor = System.Drawing.Color.White;
            this.btnReceipts.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnReceipts.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReceipts.Name = "btnReceipts";
            this.btnReceipts.Click += new System.EventHandler(this.btnReceipts_Click);
            // 
            // btnShipments
            // 
            this.btnShipments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShipments.Size = new System.Drawing.Size(285, 56);
            this.btnShipments.Text = "Расход товара";
            this.btnShipments.UseVisualStyleBackColor = false;
            this.btnShipments.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnShipments.ForeColor = System.Drawing.Color.White;
            this.btnShipments.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnShipments.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnShipments.Name = "btnShipments";
            this.btnShipments.Click += new System.EventHandler(this.btnShipments_Click);
            // 
            // btnFirms
            // 
            this.btnFirms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFirms.Size = new System.Drawing.Size(285, 56);
            this.btnFirms.Text = "Поставщики и покупатели";
            this.btnFirms.UseVisualStyleBackColor = false;
            this.btnFirms.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnFirms.ForeColor = System.Drawing.Color.White;
            this.btnFirms.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnFirms.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnFirms.Name = "btnFirms";
            this.btnFirms.Click += new System.EventHandler(this.btnFirms_Click);
            // 
            // btnReports
            // 
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Size = new System.Drawing.Size(285, 56);
            this.btnReports.Text = "Отчёты";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReports.Name = "btnReports";
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Size = new System.Drawing.Size(285, 56);
            this.btnUsers.Text = "Пользователи";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnUnits
            // 
            this.btnUnits.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnits.Size = new System.Drawing.Size(285, 56);
            this.btnUnits.Text = "Единицы измерения";
            this.btnUnits.UseVisualStyleBackColor = false;
            this.btnUnits.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.btnUnits.ForeColor = System.Drawing.Color.White;
            this.btnUnits.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.btnUnits.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnUnits.Name = "btnUnits";
            this.btnUnits.Click += new System.EventHandler(this.btnUnits_Click);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((234)), ((244)), ((239)));
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(700, 54);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Controls.Add(this.lblHint);
            this.pnlBottom.Controls.Add(this.btnExit);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(24, 18);
            this.lblHint.Text = "Показаны разделы, доступные вашей роли";
            this.lblHint.Name = "lblHint";
            // 
            // btnExit
            // 
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Size = new System.Drawing.Size(110, 32);
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Location = new System.Drawing.Point(566, 11);
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.Name = "btnExit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((38)), ((110)), ((90)));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(700, 74);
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
            this.lblTitle.Text = "Складской учёт";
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
            this.ClientSize = new System.Drawing.Size(700, 470);
            this.Controls.Add(this.flowMenu);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "MainForm";
            this.Text = "Складской учёт";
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
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnReceipts;
        private System.Windows.Forms.Button btnShipments;
        private System.Windows.Forms.Button btnFirms;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnUnits;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
    }
}
