using System;
using System.Windows.Forms;

namespace DentalOffice
{
    // Создание и изменение записи на приём (ФТ-05, ФТ-06, ФТ-07)
    public partial class AppointmentEditForm : Form
    {
        private int appointmentId;   // 0 — новая запись
        private int patientId;       // пациент, выбранный в картотеке

        public AppointmentEditForm(int appointmentId, int patientId)
        {
            InitializeComponent();
            this.appointmentId = appointmentId;
            this.patientId = patientId;
        }

        private void AppointmentEditForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); Close(); return; }

            try
            {
                patientsTableAdapter.Fill(dentalOfficeDataSet.Patients);
                doctorsTableAdapter.FillActive(dentalOfficeDataSet.Doctors);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить данные.\n" + ex.Message);
                Close();
                return;
            }

            if (appointmentId > 0)
            {
                // Изменение: заполняем поля из существующей записи
                appointmentsTableAdapter.FillById(dentalOfficeDataSet.Appointments, appointmentId);
                DentalOfficeDataSet.AppointmentsRow row = dentalOfficeDataSet.Appointments[0];
                Text = "Изменение записи";
                lblTitle.Text = "Изменение записи";
                cbPatient.SelectedValue = row.PatientId;
                cbDoctor.SelectedValue = row.DoctorId;
                dtpDate.Value = row.StartTime.Date;
                dtpTime.Value = row.StartTime;
                numDuration.Value = (decimal)(row.EndTime - row.StartTime).TotalMinutes;
                txtComplaint.Text = row.IsComplaintNull() ? "" : row.Complaint;
            }
            else
            {
                // Новая запись: ближайший целый час
                if (patientId > 0)
                    cbPatient.SelectedValue = patientId;
                DateTime next = DateTime.Today.AddHours(DateTime.Now.Hour + 1);
                if (next.Hour < AppointmentValidator.WorkStartHour)
                    next = DateTime.Today.AddHours(AppointmentValidator.WorkStartHour);
                if (next.Hour >= AppointmentValidator.WorkEndHour)
                    next = DateTime.Today.AddDays(1).AddHours(AppointmentValidator.WorkStartHour);
                dtpDate.Value = next.Date;
                dtpTime.Value = next;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); return; }

            if (cbPatient.SelectedValue == null || cbDoctor.SelectedValue == null)
            {
                lblError.Text = "Выберите пациента и врача.";
                return;
            }

            int doctorId = (int)cbDoctor.SelectedValue;
            DateTime start = dtpDate.Value.Date.AddHours(dtpTime.Value.Hour).AddMinutes(dtpTime.Value.Minute);
            int minutes = (int)numDuration.Value;
            DateTime end = start.AddMinutes(minutes);

            // Сколько запланированных записей врача пересекается с новым интервалом
            int overlaps = appointmentsTableAdapter.CountOverlaps(doctorId, appointmentId, start, end) ?? 0;

            string error = AppointmentValidator.Check(start, minutes, DateTime.Now, overlaps);
            if (error != null)
            {
                lblError.Text = error;
                return;
            }

            DentalOfficeDataSet.AppointmentsRow row;
            if (appointmentId == 0)
            {
                row = dentalOfficeDataSet.Appointments.NewAppointmentsRow();
                row.StatusId = Statuses.Planned;      // новая запись — «Запланирован»
                row.UserId = CurrentUser.UserId;      // кто записал
                row.IsPaid = false;
                row.CreatedAt = DateTime.Now;
            }
            else
            {
                row = dentalOfficeDataSet.Appointments[0];
                if (row.StatusId != Statuses.Planned)
                {
                    lblError.Text = "Изменить можно только запланированную запись.";
                    return;
                }
            }

            row.PatientId = (int)cbPatient.SelectedValue;
            row.DoctorId = doctorId;
            row.StartTime = start;
            row.EndTime = end;
            if (txtComplaint.Text.Trim() == "")
                row.SetComplaintNull();
            else
                row.Complaint = txtComplaint.Text.Trim();

            if (appointmentId == 0)
                dentalOfficeDataSet.Appointments.AddAppointmentsRow(row);

            try
            {
                appointmentsTableAdapter.Update(dentalOfficeDataSet.Appointments);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                dentalOfficeDataSet.Appointments.RejectChanges();
                lblError.Text = "Ошибка сохранения: " + ex.Message;
            }
        }
    }
}
