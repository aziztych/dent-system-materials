using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Оформление и проведение прихода товара от поставщика (ФТ-07, ФТ-08).
    // Документ и новые остатки товаров сохраняются в одной транзакции (TableAdapterManager.UpdateAll).
    public partial class ReceiptEditForm : Form
    {
        private const bool IsShipment = false;
        private WarehouseDataSet.ReceiptsRow document;

        public int PostedId { get; private set; }

        public ReceiptEditForm()
        {
            InitializeComponent();
        }

        private void ReceiptEditForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.CanPostDocuments) { Ui.NoRights(); Close(); return; }
            try
            {
                unitsTableAdapter.Fill(warehouseDataSet.Units);
                productsTableAdapter.Fill(warehouseDataSet.Products);
                suppliersTableAdapter.Fill(warehouseDataSet.Suppliers);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить данные.\n" + ex.Message);
                Close();
                return;
            }

            // Значения шапки документа по умолчанию
            warehouseDataSet.Receipts.ReceiptDateColumn.DefaultValue = DateTime.Today;
            warehouseDataSet.Receipts.SupplierIdColumn.DefaultValue = 0;
            warehouseDataSet.Receipts.UserIdColumn.DefaultValue = CurrentUser.UserId;

            document = warehouseDataSet.Receipts.NewReceiptsRow();
            document.ReceiptDate = DateTime.Today;
            document.SupplierId = 0;                       // фирма выбирается пользователем
            document.UserId = CurrentUser.UserId;
            warehouseDataSet.Receipts.AddReceiptsRow(document);
            receiptsBindingSource.Position = 0;
            cboFirm.SelectedIndex = -1;
            cboProduct.SelectedIndex = -1;
        }

        private WarehouseDataSet.ProductsRow Product(object id)
        {
            if (!(id is int)) return null;
            return warehouseDataSet.Products.FindByProductId((int)id);
        }

        // Наименование, единица измерения, полка и текущее количество товара в строке позиции
        private void itemsDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colQuantity.Index) return;
            DataRowView view = itemsDataGridView.Rows[e.RowIndex].DataBoundItem as DataRowView;
            WarehouseDataSet.ProductsRow p = view == null ? null : Product(view["ProductId"]);
            if (p == null) return;
            if (e.ColumnIndex == colProduct.Index) e.Value = p.ProductName;
            else if (e.ColumnIndex == colUnit.Index) e.Value = p.UnitName;
            else if (e.ColumnIndex == colShelf.Index) e.Value = p.Shelf;
            else e.Value = Ui.Qty(p.Quantity);
            e.FormattingApplied = true;
        }

        // Добавление позиции: выбранный товар и количество
        private void btnAddLine_Click(object sender, EventArgs e)
        {
            WarehouseDataSet.ProductsRow p = Product(cboProduct.SelectedValue);
            if (p == null) { Ui.ShowError("Выберите товар."); return; }
            if (nudQuantity.Value <= 0) { Ui.ShowError("Количество должно быть больше нуля."); return; }
            foreach (WarehouseDataSet.ReceiptItemsRow item in document.GetReceiptItemsRows())
            {
                if (item.RowState != DataRowState.Deleted && item.ProductId == p.ProductId)
                {
                    Ui.ShowError("Товар «" + p.ProductName + "» уже есть в документе. Чтобы изменить количество, " +
                                 "удалите строку и добавьте её заново.");
                    return;
                }
            }
            WarehouseDataSet.ReceiptItemsRow line = warehouseDataSet.ReceiptItems.NewReceiptItemsRow();
            line.ReceiptId = document.ReceiptId;
            line.ProductId = p.ProductId;
            line.Quantity = nudQuantity.Value;
            warehouseDataSet.ReceiptItems.AddReceiptItemsRow(line);
            cboProduct.SelectedIndex = -1;
            nudQuantity.Value = 0;
        }

        private void btnRemoveLine_Click(object sender, EventArgs e)
        {
            DataRowView view = receiptItemsBindingSource.Current as DataRowView;
            if (view == null) { Ui.ShowError("Выберите строку позиции."); return; }
            view.Row.Delete();
        }

        // Позиции документа в виде, удобном для проверки
        private List<DocumentLine> CollectLines()
        {
            List<DocumentLine> lines = new List<DocumentLine>();
            foreach (WarehouseDataSet.ReceiptItemsRow item in document.GetReceiptItemsRows())
            {
                if (item.RowState == DataRowState.Deleted || item.RowState == DataRowState.Detached) continue;
                DocumentLine line = new DocumentLine();
                WarehouseDataSet.ProductsRow p = warehouseDataSet.Products.FindByProductId(item.ProductId);
                if (p != null)
                {
                    line.ProductId = p.ProductId;
                    line.ProductName = p.ProductName;
                    line.UnitName = p.UnitName;
                    line.Stock = p.Quantity;
                }
                line.Quantity = item.Quantity;
                lines.Add(line);
            }
            return lines;
        }

        private void btnPost_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanPostDocuments) { Ui.NoRights(); return; }
            Validate();
            receiptItemsBindingSource.EndEdit();
            receiptsBindingSource.EndEdit();

            if (document.SupplierId <= 0 || warehouseDataSet.Suppliers.FindBySupplierId(document.SupplierId) == null)
            {
                Ui.ShowError("Выберите поставщика.");
                return;
            }
            if (document.ReceiptDate > DateTime.Today)
            {
                Ui.ShowError("Дата документа не может быть позже текущей.");
                return;
            }

            List<DocumentLine> lines = CollectLines();
            List<string> errors = StockCalculator.CheckLines(lines, IsShipment);
            if (errors.Count > 0)
            {
                Ui.ShowError("Документ не проведён:\n" + string.Join("\n", errors));
                return;
            }
            if (!Ui.Ask("Провести приход? После проведения документ изменить нельзя.")) return;

            // Пересчёт количества каждого товара
            foreach (DocumentLine line in lines)
            {
                WarehouseDataSet.ProductsRow p = warehouseDataSet.Products.FindByProductId(line.ProductId);
                p.Quantity = StockCalculator.NewStock(p.Quantity, line.Quantity, IsShipment);
            }

            try
            {
                tableAdapterManager.UpdateAll(warehouseDataSet);
                PostedId = document.ReceiptId;
                Ui.ShowInfo("Приход № " + PostedId + " проведён. Позиций: " + lines.Count + ".");
                DialogResult = DialogResult.OK;
            }
            catch (DBConcurrencyException)
            {
                // Остаток товара изменил другой пользователь: транзакция отменена, остатки перечитываются
                warehouseDataSet.Products.RejectChanges();
                productsTableAdapter.Fill(warehouseDataSet.Products);
                itemsDataGridView.Invalidate();
                Ui.ShowError("Пока документ оформлялся, количество товаров изменилось. Документ не проведён, " +
                             "остатки обновлены — проверьте позиции и проведите документ ещё раз.");
            }
            catch (SqlException ex)
            {
                warehouseDataSet.Products.RejectChanges();
                Ui.ShowError("Документ не проведён, изменения отменены.\n" + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
