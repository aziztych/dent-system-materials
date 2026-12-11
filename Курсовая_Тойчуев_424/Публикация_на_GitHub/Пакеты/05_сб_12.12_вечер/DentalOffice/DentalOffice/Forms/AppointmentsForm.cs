using System;
using System.Data;
using System.Windows.Forms;

namespace DentalOffice
{
    // Расписание приёмов: фильтр по врачу и дате, изменение состояния записи
    // (ФТ-05, ФТ-08, ФТ-09, ФТ-10, ФТ-13)
    public partial class AppointmentsForm : Form
    {
        public AppointmentsForm()
        {
            InitializeComponent();
        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today.AddDays(7);

            // Кнопки регистратора и врача
            btnNew.Visible = CurrentUser.IsRegistrar;
            btnEdit.Visible = CurrentUser.IsRegistrar;
            btnCancelAppointment.Visible = CurrentUser.IsRegistrar;
            btnNoShow.Visible = CurrentUser.IsRegistrar;
            btnPay.Visible = CurrentUser.IsRegistrar;
            btnVisit.Visible = CurrentUser.IsDoctor;

            try
            {
                doctorsTableAdapter.Fill(dentalOfficeDataSet.Doctors);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить список врачей.\n" + ex.Message);
                return;
            }

            // Врач видит только свои записи (ФТ-10)
            if (CurrentUser.IsDoctor)
            {
                chkAllDoctors.Checked = false;
                chkAllDoctors.Enabled = false;
                cbDoctor.SelectedValue = CurrentUser.DoctorId;
            }
            cbDoctor.Enabled = !chkAllDoctors.Checked && !CurrentUser.IsDoctor;

            LoadSchedule();
        }

        private void chkAllDoctors_CheckedChanged(object sender, EventArgs e)
        {
            cbDoctor.Enabled = !chkAllDoctors.Checked && !CurrentUser.IsDoctor;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            LoadSchedule();
        }

        // Загрузка расписания по фильтру (ФТ-09)
        private void LoadSchedule()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                Ui.ShowError("Дата начала периода больше даты окончания.");
                return;
            }

            int doctorId = 0;   // 0 — все врачи
            if (CurrentUser.IsDoctor)
                doctorId = CurrentUser.DoctorId;
            else if (!chkAllDoctors.Checked && cbDoctor.SelectedValue != null)
                doctorId = (int)cbDoctor.SelectedValue;

            try
            {
                scheduleTableAdapter.FillByFilter(dentalOfficeDataSet.Schedule, doctorId,
                    dtpFrom.Value.Date, dtpTo.Value.Date);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить расписание.\n" + ex.Message);
            }
        }

        // Цвет строки зависит от состояния записи
        private void scheduleDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataRowView view = scheduleDataGridView.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null)
                return;
            int status = (int)view["StatusId"];
            if (status == Statuses.Done)
                e.CellStyle.BackColor = Ui.DoneRow;
            else if (status == Statuses.Canceled)
                e.CellStyle.BackColor = Ui.CanceledRow;
            else if (status == Statuses.NoShow)
                e.CellStyle.BackColor = Ui.NoShowRow;
        }

        // Выбранная в таблице запись или null
        private DentalOfficeDataSet.ScheduleRow SelectedRow()
        {
            DataRowView view = scheduleBindingSource.Current as DataRowView;
            if (view == null)
            {
                Ui.ShowError("Выберите запись в расписании.");
                return null;
            }
            return (DentalOfficeDataSet.ScheduleRow)view.Row;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); return; }
            using (AppointmentEditForm form = new AppointmentEditForm(0, 0))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadSchedule();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); return; }
            DentalOfficeDataSet.ScheduleRow row = SelectedRow();
            if (row == null) return;
            if (row.StatusId != Statuses.Planned)
            {
                Ui.ShowError("Изменить можно только запланированную запись.");
                return;
            }
            using (AppointmentEditForm form = new AppointmentEditForm(row.AppointmentId, 0))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadSchedule();
            }
        }

        // Смена состояния записи. Запись не удаляется (ФТ-08)
        private void SetStatus(int appointmentId, int statusId)
        {
            appointmentsTableAdapter.FillById(dentalOfficeDataSet.Appointments, appointmentId);
            dentalOfficeDataSet.Appointments[0].StatusId = statusId;
            appointmentsTableAdapter.Update(dentalOfficeDataSet.Appointments);
            LoadSchedule();
        }

        private void btnCancelAppointment_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); return; }
            DentalOfficeDataSet.ScheduleRow row = SelectedRow();
            if (row == null) return;
            if (row.StatusId != Statuses.Planned)
            {
                Ui.ShowError("Отменить можно только запланированную запись.");
                return;
            }
            if (Ui.Ask("Отменить запись пациента " + row.PatientName + " на " +
                       row.StartTime.ToString("dd.MM.yyyy HH:mm") + "?"))
                SetStatus(row.AppointmentId, Statuses.Canceled);
        }

        private void btnNoShow_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); return; }
            DentalOfficeDataSet.ScheduleRow row = SelectedRow();
            if (row == null) return;
            if (row.StatusId != Statuses.Planned)
            {
                Ui.ShowError("Неявку можно отметить только для запланированной записи.");
                return;
            }
            if (row.StartTime > DateTime.Now)
            {
                Ui.ShowError("Время приёма ещё не наступило.");
                return;
            }
            if (Ui.Ask("Отметить неявку пациента " + row.PatientName + "?"))
                SetStatus(row.AppointmentId, Statuses.NoShow);
        }

        // Оплата только для завершённого приёма (ФТ-13)
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); return; }
            DentalOfficeDataSet.ScheduleRow row = SelectedRow();
            if (row == null) return;
            if (row.StatusId != Statuses.Done)
            {
                Ui.ShowError("Оплату можно отметить только для завершённого приёма.");
                return;
            }
            if (row.IsPaid)
            {
                Ui.ShowInfo("Приём уже оплачен.");
                return;
            }
            if (!Ui.Ask("Отметить оплату приёма на сумму " + row.Total.ToString("N2") + " руб.?"))
                return;

            appointmentsTableAdapter.FillById(dentalOfficeDataSet.Appointments, row.AppointmentId);
            dentalOfficeDataSet.Appointments[0].IsPaid = true;
            appointmentsTableAdapter.Update(dentalOfficeDataSet.Appointments);
            LoadSchedule();
        }

        // Проведение приёма — только своей запланированной записи (ФТ-10, ФТ-11)
        private void btnVisit_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsDoctor) { Ui.NoRights(); return; }
            DentalOfficeDataSet.ScheduleRow row = SelectedRow();
            if (row == null) return;
            if (row.DoctorId != CurrentUser.DoctorId)
            {
                Ui.ShowError("Это запись другого врача.");
                return;
            }
            if (row.StatusId != Statuses.Planned)
            {
                Ui.ShowError("Провести можно только запланированный приём.");
                return;
            }
            if (row.StartTime.Date != DateTime.Today)
            {
                Ui.ShowError("Провести приём можно только в день приёма.");
                return;
            }
            using (VisitForm form = new VisitForm(row.AppointmentId))
            {
                form.ShowDialog(this);
            }
            LoadSchedule();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
