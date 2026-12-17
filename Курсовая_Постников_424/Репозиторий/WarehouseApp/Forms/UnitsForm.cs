using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Справочник единиц измерения (ФТ-14)
    public partial class UnitsForm : Form
    {
        public UnitsForm()
        {
            InitializeComponent();
        }

        private void UnitsForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.CanManageUsers) { Ui.NoRights(); Close(); return; }
            unitsTableAdapter.Fill(warehouseDataSet.Units);
            Ui.SetDefaults(warehouseDataSet.Units);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            WarehouseDataSet.UnitsRow u = warehouseDataSet.Units.NewUnitsRow();
            u.UnitName = "";
            warehouseDataSet.Units.AddUnitsRow(u);
            unitsBindingSource.Position = unitsBindingSource.Find("UnitId", u.UnitId);
            txtUnitName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanManageUsers) { Ui.NoRights(); return; }
            Validate();
            unitsBindingSource.EndEdit();
            foreach (WarehouseDataSet.UnitsRow u in warehouseDataSet.Units)
            {
                if (u.RowState != DataRowState.Added && u.RowState != DataRowState.Modified) continue;
                if (u.IsNull("UnitName") || u.UnitName.Trim() == "")
                {
                    Ui.ShowError("Укажите наименование единицы измерения.");
                    return;
                }
                u.UnitName = u.UnitName.Trim();
            }
            try
            {
                unitsTableAdapter.Update(warehouseDataSet.Units);
                Ui.ShowInfo("Изменения сохранены.");
            }
            catch (SqlException ex)
            {
                Ui.ShowError(ex.Number == 2627 || ex.Number == 2601 ? "Такая единица измерения уже есть." :
                             "Ошибка сохранения.\n" + ex.Message);
            }
        }

        // Единицу, которая используется в товарах, удалить нельзя
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanManageUsers) { Ui.NoRights(); return; }
            DataRowView view = unitsBindingSource.Current as DataRowView;
            if (view == null) return;
            WarehouseDataSet.UnitsRow u = (WarehouseDataSet.UnitsRow)view.Row;
            if (u.RowState == DataRowState.Added || u.RowState == DataRowState.Detached)
            {
                unitsBindingSource.RemoveCurrent();
                return;
            }
            int used = unitsTableAdapter.CountProducts(u.UnitId) ?? 0;
            if (used > 0)
            {
                Ui.ShowError("Единица «" + u.UnitName + "» используется в товарах (" + used + "), удалить её нельзя.");
                return;
            }
            if (!Ui.Ask("Удалить единицу «" + u.UnitName + "»?")) return;
            u.Delete();
            unitsTableAdapter.Update(warehouseDataSet.Units);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            unitsBindingSource.CancelEdit();
            warehouseDataSet.Units.RejectChanges();
        }
    }
}
