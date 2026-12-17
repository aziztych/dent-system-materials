using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Поставщики и покупатели: название фирмы, адрес, телефон; поиск по части названия (ФТ-05, ФТ-06)
    public partial class FirmsForm : Form
    {
        public FirmsForm()
        {
            InitializeComponent();
        }

        private void FirmsForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.CanViewFirms) { Ui.NoRights(); Close(); return; }
            try
            {
                suppliersTableAdapter.Fill(warehouseDataSet.Suppliers);
                customersTableAdapter.Fill(warehouseDataSet.Customers);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить данные фирм.\n" + ex.Message);
            }
            // Изменять сведения о фирмах может менеджер, кладовщик — только просмотр и поиск
            bool edit = CurrentUser.CanEditFirms;
            foreach (Control c in new Control[] { supBtnAdd, supBtnSave, supBtnCancel, supBtnDelete,
                                                  cusBtnAdd, cusBtnSave, cusBtnCancel, cusBtnDelete })
                c.Visible = edit;
            foreach (TextBox t in new[] { supTxtName, supTxtAddress, supTxtPhone, cusTxtName, cusTxtAddress, cusTxtPhone })
                t.ReadOnly = !edit;
            Ui.SetDefaults(warehouseDataSet.Suppliers);
            Ui.SetDefaults(warehouseDataSet.Customers);
        }

        private bool SuppliersTab { get { return tabFirms.SelectedTab == tabSuppliers; } }

        private void tabFirms_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        // Поиск фирмы по части названия на текущей вкладке
        private void btnFind_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim();
            int found;
            if (SuppliersTab)
            {
                suppliersTableAdapter.FillBySearch(warehouseDataSet.Suppliers, text);
                found = warehouseDataSet.Suppliers.Count;
            }
            else
            {
                customersTableAdapter.FillBySearch(warehouseDataSet.Customers, text);
                found = warehouseDataSet.Customers.Count;
            }
            if (found == 0)
                Ui.ShowInfo("Фирмы, в названии которых есть «" + text + "», не найдены.");
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            if (SuppliersTab) suppliersTableAdapter.Fill(warehouseDataSet.Suppliers);
            else customersTableAdapter.Fill(warehouseDataSet.Customers);
        }

        // Проверка реквизитов фирмы: название, адрес, телефон (цифры, пробелы, + ( ) -, не меньше 5 цифр)
        public static string CheckFirm(string name, string address, string phone)
        {
            if (name.Trim() == "") return "Укажите название фирмы.";
            if (address.Trim() == "") return "Укажите адрес фирмы «" + name.Trim() + "».";
            if (!Regex.IsMatch(phone.Trim(), @"^[0-9+() -]+$") || Regex.Replace(phone, @"\D", "").Length < 5)
                return "Телефон фирмы «" + name.Trim() + "» указан неверно: допускаются цифры, пробел, +, скобки и дефис.";
            return null;
        }

        private void FirmsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Validate();
            suppliersBindingSource.EndEdit();
            customersBindingSource.EndEdit();
            if (CurrentUser.CanEditFirms && Ui.HasRealChanges(warehouseDataSet) &&
                !Ui.Ask("Есть несохранённые изменения. Закрыть без сохранения?"))
                e.Cancel = true;
        }

        // ---------- Поставщики
        private void supBtnAdd_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditFirms) { Ui.NoRights(); return; }
            WarehouseDataSet.SuppliersRow f = warehouseDataSet.Suppliers.NewSuppliersRow();
            f.CompanyName = "";
            f.Address = "";
            f.Phone = "";
            warehouseDataSet.Suppliers.AddSuppliersRow(f);
            suppliersBindingSource.Position = suppliersBindingSource.Find("SupplierId", f.SupplierId);
            supTxtName.Focus();
        }

        private void supBtnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditFirms) { Ui.NoRights(); return; }
            Validate();
            suppliersBindingSource.EndEdit();
            foreach (WarehouseDataSet.SuppliersRow f in warehouseDataSet.Suppliers)
            {
                if (f.RowState != DataRowState.Added && f.RowState != DataRowState.Modified) continue;
                string error = CheckFirm(f.IsNull("CompanyName") ? "" : f.CompanyName, f.IsNull("Address") ? "" : f.Address,
                                         f.IsNull("Phone") ? "" : f.Phone);
                if (error != null)
                {
                    suppliersBindingSource.Position = suppliersBindingSource.Find("SupplierId", f.SupplierId);
                    Ui.ShowError(error);
                    return;
                }
                f.CompanyName = f.CompanyName.Trim();
                f.Address = f.Address.Trim();
                f.Phone = f.Phone.Trim();
            }
            try
            {
                suppliersTableAdapter.Update(warehouseDataSet.Suppliers);
                Ui.ShowInfo("Изменения сохранены.");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    Ui.ShowError("Поставщик с таким названием уже есть.");
                else
                    Ui.ShowError("Ошибка сохранения.\n" + ex.Message);
            }
        }

        private void supBtnCancel_Click(object sender, EventArgs e)
        {
            suppliersBindingSource.CancelEdit();
            warehouseDataSet.Suppliers.RejectChanges();
        }

        // Фирму, с которой есть документы, удалить нельзя
        private void supBtnDelete_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditFirms) { Ui.NoRights(); return; }
            DataRowView view = suppliersBindingSource.Current as DataRowView;
            if (view == null) return;
            WarehouseDataSet.SuppliersRow f = (WarehouseDataSet.SuppliersRow)view.Row;
            if (f.RowState == DataRowState.Added || f.RowState == DataRowState.Detached)
            {
                suppliersBindingSource.RemoveCurrent();
                return;
            }
            int docs = suppliersTableAdapter.CountDocuments(f.SupplierId) ?? 0;
            if (docs > 0)
            {
                Ui.ShowError("Фирму «" + f.CompanyName + "» нельзя удалить: по ней оформлены документы (приходов: " + docs + ").");
                return;
            }
            if (!Ui.Ask("Удалить фирму «" + f.CompanyName + "»?")) return;
            f.Delete();
            try
            {
                suppliersTableAdapter.Update(warehouseDataSet.Suppliers);
            }
            catch (Exception ex)
            {
                warehouseDataSet.Suppliers.RejectChanges();
                Ui.ShowError("Не удалось удалить фирму.\n" + ex.Message);
            }
        }

        // ---------- Покупатели
        private void cusBtnAdd_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditFirms) { Ui.NoRights(); return; }
            WarehouseDataSet.CustomersRow f = warehouseDataSet.Customers.NewCustomersRow();
            f.CompanyName = "";
            f.Address = "";
            f.Phone = "";
            warehouseDataSet.Customers.AddCustomersRow(f);
            customersBindingSource.Position = customersBindingSource.Find("CustomerId", f.CustomerId);
            cusTxtName.Focus();
        }

        private void cusBtnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditFirms) { Ui.NoRights(); return; }
            Validate();
            customersBindingSource.EndEdit();
            foreach (WarehouseDataSet.CustomersRow f in warehouseDataSet.Customers)
            {
                if (f.RowState != DataRowState.Added && f.RowState != DataRowState.Modified) continue;
                string error = CheckFirm(f.IsNull("CompanyName") ? "" : f.CompanyName, f.IsNull("Address") ? "" : f.Address,
                                         f.IsNull("Phone") ? "" : f.Phone);
                if (error != null)
                {
                    customersBindingSource.Position = customersBindingSource.Find("CustomerId", f.CustomerId);
                    Ui.ShowError(error);
                    return;
                }
                f.CompanyName = f.CompanyName.Trim();
                f.Address = f.Address.Trim();
                f.Phone = f.Phone.Trim();
            }
            try
            {
                customersTableAdapter.Update(warehouseDataSet.Customers);
                Ui.ShowInfo("Изменения сохранены.");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    Ui.ShowError("Покупатель с таким названием уже есть.");
                else
                    Ui.ShowError("Ошибка сохранения.\n" + ex.Message);
            }
        }

        private void cusBtnCancel_Click(object sender, EventArgs e)
        {
            customersBindingSource.CancelEdit();
            warehouseDataSet.Customers.RejectChanges();
        }

        // Фирму, с которой есть документы, удалить нельзя
        private void cusBtnDelete_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanEditFirms) { Ui.NoRights(); return; }
            DataRowView view = customersBindingSource.Current as DataRowView;
            if (view == null) return;
            WarehouseDataSet.CustomersRow f = (WarehouseDataSet.CustomersRow)view.Row;
            if (f.RowState == DataRowState.Added || f.RowState == DataRowState.Detached)
            {
                customersBindingSource.RemoveCurrent();
                return;
            }
            int docs = customersTableAdapter.CountDocuments(f.CustomerId) ?? 0;
            if (docs > 0)
            {
                Ui.ShowError("Фирму «" + f.CompanyName + "» нельзя удалить: по ней оформлены документы (расходных накладных: " + docs + ").");
                return;
            }
            if (!Ui.Ask("Удалить фирму «" + f.CompanyName + "»?")) return;
            f.Delete();
            try
            {
                customersTableAdapter.Update(warehouseDataSet.Customers);
            }
            catch (Exception ex)
            {
                warehouseDataSet.Customers.RejectChanges();
                Ui.ShowError("Не удалось удалить фирму.\n" + ex.Message);
            }
        }
    }
}
