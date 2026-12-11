using System;
using System.Data;
using System.Windows.Forms;

namespace DentalOffice
{
    // Проведение приёма: жалобы, диагноз, оказанные услуги и стоимость
    // (ФТ-10, ФТ-11, ФТ-12)
    public partial class VisitForm : Form
    {
        private int appointmentId;
        private DentalOfficeDataSet.AppointmentsRow appointment;
        private bool finished;   // приём сохранён

        public VisitForm(int appointmentId)
        {
            InitializeComponent();
            this.appointmentId = appointmentId;
        }

        private void VisitForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.IsDoctor) { Ui.NoRights(); Close(); return; }

            appointmentsTableAdapter.FillById(dentalOfficeDataSet.Appointments, appointmentId);
            if (dentalOfficeDataSet.Appointments.Count == 0)
            {
                Ui.ShowError("Запись не найдена.");
                Close();
                return;
            }
            appointment = dentalOfficeDataSet.Appointments[0];

            // Врач проводит только свои приёмы (ФТ-10)
            if (appointment.DoctorId != CurrentUser.DoctorId)
            {
                Ui.ShowError("Это запись другого врача.");
                Close();
                return;
            }
            if (appointment.StatusId != Statuses.Planned)
            {
                Ui.ShowError("Приём уже проведён или запись отменена.");
                Close();
                return;
            }
            if (appointment.StartTime.Date != DateTime.Today)
            {
                Ui.ShowError("Провести приём можно только в день приёма.");
                Close();
                return;
            }

            // Сведения о пациенте
            patientsTableAdapter.Fill(dentalOfficeDataSet.Patients);
            DentalOfficeDataSet.PatientsRow patient = dentalOfficeDataSet.Patients.FindByPatientId(appointment.PatientId);
            lblPatient.Text = "Пациент: " + patient.FullName + ", " + patient.BirthDate.ToString("dd.MM.yyyy") + " г. р.";
            lblTime.Text = "Приём: " + appointment.StartTime.ToString("dd.MM.yyyy HH:mm") + " – " +
                           appointment.EndTime.ToString("HH:mm");
            if (patient.IsAllergiesNull() || patient.Allergies.Trim() == "")
            {
                lblAllergies.Text = "Аллергии не указаны";
                lblAllergies.ForeColor = System.Drawing.Color.DimGray;
            }
            else
                lblAllergies.Text = "Аллергии: " + patient.Allergies;

            txtComplaint.Text = appointment.IsComplaintNull() ? "" : appointment.Complaint;

            // Прайс-лист (только активные услуги) и строки приёма
            servicesTableAdapter.FillActive(dentalOfficeDataSet.Services);
            appointmentServicesTableAdapter.FillByAppointment(dentalOfficeDataSet.AppointmentServices, appointmentId);

            // Значения по умолчанию для новой строки
            dentalOfficeDataSet.AppointmentServices.AppointmentIdColumn.DefaultValue = appointmentId;
            dentalOfficeDataSet.AppointmentServices.QuantityColumn.DefaultValue = 1;
            dentalOfficeDataSet.AppointmentServices.PriceColumn.DefaultValue = 0m;

            UpdateTotal();
        }

        // Пересчёт итоговой суммы (ФТ-12)
        private void UpdateTotal()
        {
            decimal total = VisitCalculator.Total(dentalOfficeDataSet.AppointmentServices);
            lblTotal.Text = "Итого: " + total.ToString("N2") + " руб.";
        }

        private void appointmentServicesBindingSource_ListChanged(object sender, System.ComponentModel.ListChangedEventArgs e)
        {
            UpdateTotal();
        }

        // При выборе услуги подставляем цену из прайс-листа (цена фиксируется, ФТ-11)
        private void servicesDataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || servicesDataGridView.Columns[e.ColumnIndex] != colService)
                return;
            DataRowView view = servicesDataGridView.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null || view["ServiceId"] == DBNull.Value)
                return;

            DentalOfficeDataSet.ServicesRow service =
                dentalOfficeDataSet.Services.FindByServiceId((int)view["ServiceId"]);
            if (service != null)
            {
                view["Price"] = service.Price;
                servicesDataGridView.InvalidateRow(e.RowIndex);
            }
        }

        // Ошибка ввода в таблице: показываем понятное сообщение вместо исключения
        private void servicesDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
            if (e.Exception is NoNullAllowedException)
                Ui.ShowError("Выберите услугу в строке " + (e.RowIndex + 1) + ".");
            else
                Ui.ShowError("В столбцах «Зуб» и «Кол-во» вводятся только целые числа.");
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            // Просмотр истории посещений пациента (расширение «extend» на диаграмме)
            using (PatientsForm form = new PatientsForm(appointment.PatientId))
            {
                form.ShowDialog(this);
            }
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsDoctor || appointment.DoctorId != CurrentUser.DoctorId)
            {
                Ui.NoRights();
                return;
            }

            Validate();
            servicesDataGridView.EndEdit();
            // Новую строку, в которой не выбрана услуга, не сохраняем
            DataRowView current = appointmentServicesBindingSource.Current as DataRowView;
            if (current != null && current.IsNew && current["ServiceId"] == DBNull.Value)
                appointmentServicesBindingSource.CancelEdit();
            else
                appointmentServicesBindingSource.EndEdit();

            // Проверяем каждую строку с услугой
            int lineCount = 0;
            foreach (DentalOfficeDataSet.AppointmentServicesRow line in dentalOfficeDataSet.AppointmentServices)
            {
                if (line.RowState == DataRowState.Deleted)
                    continue;
                lineCount++;
                int? tooth = null;
                if (!line.IsToothNumberNull())
                    tooth = line.ToothNumber;
                string lineError = VisitCalculator.CheckLine(tooth, line.Quantity);
                if (lineError != null)
                {
                    Ui.ShowError("Строка " + lineCount + ": " + lineError);
                    return;
                }
            }

            string error = VisitCalculator.CheckVisit(txtDiagnosis.Text, lineCount);
            if (error != null)
            {
                Ui.ShowError(error);
                return;
            }

            decimal total = VisitCalculator.Total(dentalOfficeDataSet.AppointmentServices);
            if (!Ui.Ask("Завершить приём? Стоимость: " + total.ToString("N2") + " руб."))
                return;

            if (txtComplaint.Text.Trim() == "")
                appointment.SetComplaintNull();
            else
                appointment.Complaint = txtComplaint.Text.Trim();
            appointment.Diagnosis = txtDiagnosis.Text.Trim();
            appointment.StatusId = Statuses.Done;

            // Запись и услуги сохраняются в одной транзакции
            try
            {
                tableAdapterManager.UpdateAll(dentalOfficeDataSet);
                finished = true;
                Ui.ShowInfo("Приём завершён. Стоимость: " + total.ToString("N2") + " руб.");
                Close();
            }
            catch (Exception ex)
            {
                appointment.RejectChanges();
                Ui.ShowError("Не удалось сохранить приём, изменения не записаны.\n" + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void VisitForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (finished || appointment == null)
                return;
            bool changed = dentalOfficeDataSet.AppointmentServices.GetChanges() != null || txtDiagnosis.Text != "";
            if (changed && !Ui.Ask("Приём не завершён, введённые данные не сохранятся. Закрыть?"))
                e.Cancel = true;
        }
    }
}
