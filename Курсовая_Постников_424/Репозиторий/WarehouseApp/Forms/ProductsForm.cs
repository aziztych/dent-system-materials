using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Товары: наименование, единица измерения, полка, количество (ФТ-03, ФТ-04)
    public partial class ProductsForm : Form
    {
        public ProductsForm()
        {
            InitializeComponent();
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            try
            {
                unitsTableAdapter.Fill(warehouseDataSet.Units);
                productsTableAdapter.Fill(warehouseDataSet.Products);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить товары.\n" + ex.Message);
            }

            // Изменять товары может только кладовщик, остальные роли — просмотр
            bool edit = CurrentUser.CanEditProducts;
            btnAdd.Visible = btnSave.Visible = btnCancel.Visible = btnDelete.Visible = edit;
            txtProductName.ReadOnly = txtShelf.ReadOnly = !edit;
            cboUnit.Enabled = nudMinQuantity.Enabled = edit;
            productsDataGridView.CellFormatting += productsDataGridView_CellFormatting;
            Ui.SetDefaults(warehouseDataSet.Products);
            if (warehouseDataSet.Units.Count > 0)
                warehouseDataSet.Products.UnitIdColumn.DefaultValue = warehouseDataSet.Units[0].UnitId;
        }

        private WarehouseDataSet.ProductsRow CurrentProduct()
        {
            DataRowView view = productsBindingSource.Current as DataRowView;
            return view == null ? null : (WarehouseDataSet.ProductsRow)view.Row;
        }

        private void productsBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            WarehouseDataSet.ProductsRow p = CurrentProduct();
            lblQuantity.Text = p == null || p.IsNull("Quantity") ? "" :
                Ui.Qty(p.Quantity) + " " + (p.IsNull("UnitName") ? "" : p.UnitName);
        }

        // Товары с остатком ниже минимального выделяются цветом
        private void productsDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataRowView view = productsDataGridView.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null || view.Row.RowState == DataRowState.Deleted) return;
            WarehouseDataSet.ProductsRow p = (WarehouseDataSet.ProductsRow)view.Row;
            if (!p.IsNull("Quantity") && !p.IsNull("MinQuantity") && p.Quantity < p.MinQuantity)
                e.CellStyle.BackColor = Ui.LowStock;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (Ui.HasRealChanges(warehouseDataSet) &&
                !Ui.Ask("Есть несохранённые изменения. Выполнить поиск без сохранения?"))
                return;
            productsTableAdapter.FillBySearch(warehouseDataSet.Products, txtSearch.Text.Trim());
            if (warehouseDataSet.Products.Count == 0)
                Ui.ShowInfo("Товары, содержащие «" + txtSearch.Text.Trim() + "», не найдены.");
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            productsTableAdapter.Fill(warehouseDataSet.Products);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditProducts) { Ui.NoRights(); return; }
            if (warehouseDataSet.Units.Count == 0) { Ui.ShowError("Сначала заполните справочник единиц измерения."); return; }
            WarehouseDataSet.ProductsRow p = warehouseDataSet.Products.NewProductsRow();
            p.ProductName = "";
            p.Shelf = "";
            p.UnitId = warehouseDataSet.Units[0].UnitId;
            p.Quantity = 0;              // новый товар появляется на складе только после прихода
            p.MinQuantity = 0;
            warehouseDataSet.Products.AddProductsRow(p);
            productsBindingSource.Position = productsBindingSource.Find("ProductId", p.ProductId);
            txtProductName.Focus();
        }

        private string CheckProduct(WarehouseDataSet.ProductsRow p)
        {
            if (p.IsNull("ProductName") || p.ProductName.Trim() == "")
                return "Укажите наименование товара.";
            if (p.IsNull("Shelf") || p.Shelf.Trim() == "")
                return "Укажите полку, на которой хранится товар «" + p.ProductName + "».";
            if (p.MinQuantity < 0)
                return "Минимальный остаток не может быть отрицательным.";
            return null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditProducts) { Ui.NoRights(); return; }
            Validate();
            productsBindingSource.EndEdit();

            foreach (WarehouseDataSet.ProductsRow p in warehouseDataSet.Products)
            {
                if (p.RowState != DataRowState.Added && p.RowState != DataRowState.Modified) continue;
                string error = CheckProduct(p);
                if (error != null)
                {
                    productsBindingSource.Position = productsBindingSource.Find("ProductId", p.ProductId);
                    Ui.ShowError(error);
                    return;
                }
                p.ProductName = p.ProductName.Trim();
                p.Shelf = p.Shelf.Trim().ToUpper();
            }

            try
            {
                productsTableAdapter.Update(warehouseDataSet.Products);
                Ui.ShowInfo("Изменения сохранены.");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    Ui.ShowError("Товар с таким наименованием уже есть.");
                else
                    Ui.ShowError("Ошибка сохранения.\n" + ex.Message);
            }
            catch (DBConcurrencyException)
            {
                Ui.ShowError("Количество товара изменилось после открытия формы (проведён документ). " +
                             "Данные будут обновлены, повторите изменение.");
                productsTableAdapter.Fill(warehouseDataSet.Products);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            productsBindingSource.CancelEdit();
            warehouseDataSet.Products.RejectChanges();
        }

        // Товар, по которому уже были приходы или расходы, удалить нельзя
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditProducts) { Ui.NoRights(); return; }
            WarehouseDataSet.ProductsRow p = CurrentProduct();
            if (p == null) return;
            if (p.RowState == DataRowState.Added || p.RowState == DataRowState.Detached)
            {
                productsBindingSource.RemoveCurrent();
                return;
            }

            int moves = productsTableAdapter.CountMovements(p.ProductId) ?? 0;
            if (moves > 0)
            {
                Ui.ShowError("Товар «" + p.ProductName + "» нельзя удалить: он указан в документах прихода и расхода " +
                             "(строк: " + moves + ").");
                return;
            }
            if (!Ui.Ask("Удалить товар «" + p.ProductName + "»?")) return;
            p.Delete();
            try
            {
                productsTableAdapter.Update(warehouseDataSet.Products);
            }
            catch (Exception ex)
            {
                warehouseDataSet.Products.RejectChanges();
                Ui.ShowError("Не удалось удалить товар.\n" + ex.Message);
            }
        }

        private void ProductsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Validate();
            productsBindingSource.EndEdit();
            if (CurrentUser.CanEditProducts && Ui.HasRealChanges(warehouseDataSet) &&
                !Ui.Ask("Есть несохранённые изменения. Закрыть без сохранения?"))
                e.Cancel = true;
        }
    }
}
