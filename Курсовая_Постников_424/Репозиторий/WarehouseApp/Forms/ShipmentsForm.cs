using System;
using System.Data;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Журнал расходных накладных: документы и их позиции, печать документа (ФТ-09, ФТ-12)
    public partial class ShipmentsForm : Form
    {
        public ShipmentsForm()
        {
            InitializeComponent();
        }

        private void ShipmentsForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.CanViewDocuments) { Ui.NoRights(); Close(); return; }
            btnNew.Visible = CurrentUser.CanPostDocuments;
            LoadList(0);
        }

        private void LoadList(int selectId)
        {
            try
            {
                shipmentListTableAdapter.Fill(warehouseDataSet.ShipmentList);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить документы.\n" + ex.Message);
                return;
            }
            if (selectId > 0)
                shipmentListBindingSource.Position = shipmentListBindingSource.Find("ShipmentId", selectId);
            ShowLines();
        }

        private WarehouseDataSet.ShipmentListRow CurrentDocument()
        {
            DataRowView view = shipmentListBindingSource.Current as DataRowView;
            return view == null ? null : (WarehouseDataSet.ShipmentListRow)view.Row;
        }

        private void ShowLines()
        {
            WarehouseDataSet.ShipmentListRow doc = CurrentDocument();
            if (doc == null)
                warehouseDataSet.ShipmentLines.Clear();
            else
                shipmentLinesTableAdapter.FillByDocument(warehouseDataSet.ShipmentLines, doc.ShipmentId);
        }

        private void shipmentListBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            ShowLines();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanPostDocuments) { Ui.NoRights(); return; }
            using (ShipmentEditForm form = new ShipmentEditForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadList(form.PostedId);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            WarehouseDataSet.ShipmentListRow doc = CurrentDocument();
            if (doc == null) { Ui.ShowError("Выберите документ."); return; }
            new ReportPrinter(ReportBuilder.ShipmentDocument(doc, warehouseDataSet.ShipmentLines)).ShowPreview(this);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            WarehouseDataSet.ShipmentListRow doc = CurrentDocument();
            LoadList(doc == null ? 0 : doc.ShipmentId);
        }
    }
}
