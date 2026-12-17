using System;
using System.Data;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Журнал приходов товара: документы и их позиции, печать документа (ФТ-07, ФТ-12)
    public partial class ReceiptsForm : Form
    {
        public ReceiptsForm()
        {
            InitializeComponent();
        }

        private void ReceiptsForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.CanViewDocuments) { Ui.NoRights(); Close(); return; }
            btnNew.Visible = CurrentUser.CanPostDocuments;
            LoadList(0);
        }

        private void LoadList(int selectId)
        {
            try
            {
                receiptListTableAdapter.Fill(warehouseDataSet.ReceiptList);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить документы.\n" + ex.Message);
                return;
            }
            if (selectId > 0)
                receiptListBindingSource.Position = receiptListBindingSource.Find("ReceiptId", selectId);
            ShowLines();
        }

        private WarehouseDataSet.ReceiptListRow CurrentDocument()
        {
            DataRowView view = receiptListBindingSource.Current as DataRowView;
            return view == null ? null : (WarehouseDataSet.ReceiptListRow)view.Row;
        }

        private void ShowLines()
        {
            WarehouseDataSet.ReceiptListRow doc = CurrentDocument();
            if (doc == null)
                warehouseDataSet.ReceiptLines.Clear();
            else
                receiptLinesTableAdapter.FillByDocument(warehouseDataSet.ReceiptLines, doc.ReceiptId);
        }

        private void receiptListBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            ShowLines();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanPostDocuments) { Ui.NoRights(); return; }
            using (ReceiptEditForm form = new ReceiptEditForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadList(form.PostedId);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            WarehouseDataSet.ReceiptListRow doc = CurrentDocument();
            if (doc == null) { Ui.ShowError("Выберите документ."); return; }
            new ReportPrinter(ReportBuilder.ReceiptDocument(doc, warehouseDataSet.ReceiptLines)).ShowPreview(this);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            WarehouseDataSet.ReceiptListRow doc = CurrentDocument();
            LoadList(doc == null ? 0 : doc.ReceiptId);
        }
    }
}
