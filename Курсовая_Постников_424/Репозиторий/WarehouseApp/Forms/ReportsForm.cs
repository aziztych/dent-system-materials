using System;
using System.Data;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Шесть отчётов по складу: просмотр на экране и печать (ФТ-11, ФТ-12)
    public partial class ReportsForm : Form
    {
        private ReportData current;

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.CanViewReports) { Ui.NoRights(); Close(); return; }
            try
            {
                unitsTableAdapter.Fill(warehouseDataSet.Units);
                suppliersTableAdapter.Fill(warehouseDataSet.Suppliers);
                receiptListTableAdapter.Fill(warehouseDataSet.ReceiptList);
                shipmentListTableAdapter.Fill(warehouseDataSet.ShipmentList);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить данные.\n" + ex.Message);
            }
            cboReport.Items.AddRange(ReportBuilder.Names);
            cboReport.SelectedIndex = 0;
        }

        // Параметр отчёта показывается только для отчётов 4–6
        private void cboReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = cboReport.SelectedIndex;
            cboSupplier.Visible = i == 3;
            cboReceipt.Visible = i == 4;
            cboShipment.Visible = i == 5;
            lblParam.Visible = i >= 3;
            lblParam.Text = i == 3 ? "Поставщик" : i == 4 ? "Приход" : "Расходная накладная";
            current = null;
            reportDataGridView.DataSource = null;
            lblSummary.Text = "";
        }

        // Документ в списке: «№ 5 от 05.12.2026 — фирма»
        private void cboDocument_Format(object sender, ListControlConvertEventArgs e)
        {
            DataRowView view = e.ListItem as DataRowView;
            if (view == null) return;
            DateTime date = (DateTime)view[1];
            e.Value = "№ " + view[0] + " от " + date.ToString("dd.MM.yyyy") + " — " + view["CompanyName"];
        }

        public ReportData Build()
        {
            switch (cboReport.SelectedIndex)
            {
                case 0:
                    productsTableAdapter.Fill(warehouseDataSet.Products);
                    return ReportBuilder.AllProducts(warehouseDataSet.Products);
                case 1:
                    productsTableAdapter.FillInStock(warehouseDataSet.Products);
                    return ReportBuilder.Inventory(warehouseDataSet.Products);
                case 2:
                    productsTableAdapter.FillToReplenish(warehouseDataSet.Products);
                    return ReportBuilder.Replenish(warehouseDataSet.Products);
                case 3:
                    if (cboSupplier.SelectedValue == null) { Ui.ShowError("Выберите поставщика."); return null; }
                    int supplierId = (int)cboSupplier.SelectedValue;
                    supplierProductsTableAdapter.Fill(warehouseDataSet.SupplierProducts, supplierId);
                    return ReportBuilder.SupplierProducts(warehouseDataSet.Suppliers.FindBySupplierId(supplierId),
                                                          warehouseDataSet.SupplierProducts);
                case 4:
                    if (cboReceipt.SelectedValue == null) { Ui.ShowError("Выберите приход."); return null; }
                    int receiptId = (int)cboReceipt.SelectedValue;
                    receiptLinesTableAdapter.FillByDocument(warehouseDataSet.ReceiptLines, receiptId);
                    return ReportBuilder.ReceiptDocument(warehouseDataSet.ReceiptList.FindByReceiptId(receiptId),
                                                         warehouseDataSet.ReceiptLines);
                case 5:
                    if (cboShipment.SelectedValue == null) { Ui.ShowError("Выберите расходную накладную."); return null; }
                    int shipmentId = (int)cboShipment.SelectedValue;
                    shipmentLinesTableAdapter.FillByDocument(warehouseDataSet.ShipmentLines, shipmentId);
                    return ReportBuilder.ShipmentDocument(warehouseDataSet.ShipmentList.FindByShipmentId(shipmentId),
                                                          warehouseDataSet.ShipmentLines);
            }
            return null;
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            try
            {
                current = Build();
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось сформировать отчёт.\n" + ex.Message);
                return;
            }
            if (current == null) return;

            // Отчёт показывается в таблице в том же виде, что и на печати
            DataTable table = new DataTable();
            foreach (ReportColumn c in current.Columns)
                table.Columns.Add(c.Header);
            foreach (string[] row in current.Rows)
                table.Rows.Add(row);
            reportDataGridView.DataSource = table;
            for (int i = 0; i < current.Columns.Count; i++)
            {
                DataGridViewColumn col = reportDataGridView.Columns[i];
                col.FillWeight = current.Columns[i].Width;
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (current.Columns[i].Right)
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            lblSummary.Text = current.Title + "\n" + string.Join("\n", current.HeaderLines) + "\n" + current.Footer;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (current == null) btnBuild_Click(sender, e);
            if (current == null) return;
            new ReportPrinter(current).ShowPreview(this);
        }

        public ReportData Current { get { return current; } }
    }
}
