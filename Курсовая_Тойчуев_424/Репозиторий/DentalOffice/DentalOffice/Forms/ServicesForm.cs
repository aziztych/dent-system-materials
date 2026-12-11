using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DentalOffice
{
    // Справочник услуг и цен (ФТ-15)
    public partial class ServicesForm : Form
    {
        public ServicesForm()
        {
            InitializeComponent();
        }

        private void ServicesForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); Close(); return; }
            try
            {
                servicesTableAdapter.Fill(dentalOfficeDataSet.Services);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить услуги.\n" + ex.Message);
            }
        }

        private DentalOfficeDataSet.ServicesRow CurrentService()
        {
            DataRowView view = servicesBindingSource.Current as DataRowView;
            if (view == null) return null;
            return (DentalOfficeDataSet.ServicesRow)view.Row;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); return; }

            DentalOfficeDataSet.ServicesRow row = dentalOfficeDataSet.Services.NewServicesRow();
            row.ServiceName = "";
            row.Price = 0;
            row.DurationMinutes = 30;
            row.IsActive = true;
            dentalOfficeDataSet.Services.AddServicesRow(row);

            servicesBindingSource.Position = servicesBindingSource.Find("ServiceId", row.ServiceId);
            servicesDataGridView.CurrentCell = servicesDataGridView.CurrentRow.Cells[colServiceName.Index];
            servicesDataGridView.BeginEdit(true);
        }

        // Услугу, которая уже оказывалась, не удаляем, а делаем неактивной
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); return; }

            DentalOfficeDataSet.ServicesRow service = CurrentService();
            if (service == null) return;

            if (service.RowState == DataRowState.Added)
            {
                service.Delete();
                return;
            }

            int used = servicesTableAdapter.CountUsage(service.ServiceId) ?? 0;
            if (used > 0)
            {
                service.IsActive = false;
                Ui.ShowInfo("Услуга уже есть в проведённых приёмах (строк: " + used + "), поэтому она не удалена, " +
                            "а сделана неактивной.\nНажмите «Сохранить».");
                return;
            }

            if (Ui.Ask("Удалить услугу «" + service.ServiceName + "»?"))
                service.Delete();
        }

        // Проверка одной услуги: название, цена, длительность
        private string CheckService(DentalOfficeDataSet.ServicesRow row)
        {
            if (row.ServiceName.Trim() == "")
                return "Укажите название услуги.";
            if (row.Price <= 0)
                return "Цена услуги «" + row.ServiceName + "» должна быть больше нуля.";
            if (row.DurationMinutes < 5 || row.DurationMinutes > 480)
                return "Длительность услуги «" + row.ServiceName + "» должна быть от 5 до 480 минут.";
            return null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); return; }

            Validate();
            servicesBindingSource.EndEdit();

            foreach (DentalOfficeDataSet.ServicesRow row in dentalOfficeDataSet.Services)
            {
                if (row.RowState != DataRowState.Added && row.RowState != DataRowState.Modified)
                    continue;
                string error = CheckService(row);
                if (error != null)
                {
                    servicesBindingSource.Position = servicesBindingSource.Find("ServiceId", row.ServiceId);
                    Ui.ShowError(error);
                    return;
                }
            }

            try
            {
                servicesTableAdapter.Update(dentalOfficeDataSet.Services);
                Ui.ShowInfo("Изменения сохранены.");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    Ui.ShowError("Услуга с таким названием уже есть.");
                else
                    Ui.ShowError("Ошибка сохранения.\n" + ex.Message);
            }
        }

        // Неактивные услуги показываем серым
        private void servicesDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataRowView view = servicesDataGridView.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view != null && view.Row.RowState != DataRowState.Deleted && !(bool)view["IsActive"])
                e.CellStyle.ForeColor = System.Drawing.Color.Gray;
        }

        private void servicesDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
            Ui.ShowError("Цена и длительность вводятся числом, название не может быть пустым.");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ServicesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CurrentUser.IsAdmin && dentalOfficeDataSet.HasChanges() &&
                !Ui.Ask("Есть несохранённые изменения. Закрыть без сохранения?"))
                e.Cancel = true;
        }
    }
}
