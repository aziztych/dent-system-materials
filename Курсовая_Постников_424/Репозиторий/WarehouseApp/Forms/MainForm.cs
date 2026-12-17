using System;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Главное окно: разделы, доступные роли пользователя (ФТ-02)
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = CurrentUser.FullName + " — " + CurrentUser.RoleName;
            btnProducts.Visible = true;                         // просмотр товаров доступен всем ролям
            btnReceipts.Visible = CurrentUser.CanViewDocuments;
            btnShipments.Visible = CurrentUser.CanViewDocuments;
            btnFirms.Visible = CurrentUser.CanViewFirms;
            btnReports.Visible = CurrentUser.CanViewReports;
            btnUsers.Visible = CurrentUser.CanManageUsers;
            btnUnits.Visible = CurrentUser.CanManageUsers;
        }

        private void Open(Form form)
        {
            using (form)
                form.ShowDialog(this);
        }

        private void btnProducts_Click(object sender, EventArgs e) { Open(new ProductsForm()); }
        private void btnReceipts_Click(object sender, EventArgs e) { Open(new ReceiptsForm()); }
        private void btnShipments_Click(object sender, EventArgs e) { Open(new ShipmentsForm()); }
        private void btnFirms_Click(object sender, EventArgs e) { Open(new FirmsForm()); }
        private void btnReports_Click(object sender, EventArgs e) { Open(new ReportsForm()); }
        private void btnUsers_Click(object sender, EventArgs e) { Open(new UsersForm()); }
        private void btnUnits_Click(object sender, EventArgs e) { Open(new UnitsForm()); }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
