using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DentalOffice
{
    // Картотека пациентов: поиск, добавление, изменение, история посещений
    // (ФТ-03, ФТ-04, ФТ-14)
    public partial class PatientsForm : Form
    {
        private int startPatientId;   // пациент, которого нужно показать сразу (из формы приёма)

        public PatientsForm() : this(0)
        {
        }

        public PatientsForm(int patientId)
        {
            InitializeComponent();
            startPatientId = patientId;
        }

        private void PatientsForm_Load(object sender, EventArgs e)
        {
            // Изменять картотеку может только регистратор, врач только просматривает
            bool canEdit = CurrentUser.IsRegistrar;
            foreach (Control c in pnlEdit.Controls)
            {
                if (c is TextBox) ((TextBox)c).ReadOnly = !canEdit;
            }
            dtpBirthDate.Enabled = canEdit;
            btnAdd.Visible = canEdit;
            btnSave.Visible = canEdit;
            btnCancel.Visible = canEdit;
            btnNewAppointment.Visible = canEdit;

            LoadAll();

            if (startPatientId > 0)
                patientsBindingSource.Position = patientsBindingSource.Find("PatientId", startPatientId);
        }

        private void LoadAll()
        {
            try
            {
                patientsTableAdapter.Fill(dentalOfficeDataSet.Patients);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить пациентов.\n" + ex.Message);
            }
        }

        // Есть ли несохранённые изменения.
        // Сравниваем значения как текст: пустое поле и NULL считаем одинаковыми
        private bool HasChanges()
        {
            patientsBindingSource.EndEdit();
            foreach (DataRow row in dentalOfficeDataSet.Patients.Rows)
            {
                if (row.RowState == DataRowState.Added || row.RowState == DataRowState.Deleted)
                    return true;
                if (row.RowState != DataRowState.Modified)
                    continue;
                foreach (DataColumn col in dentalOfficeDataSet.Patients.Columns)
                {
                    string before = Convert.ToString(row[col, DataRowVersion.Original]);
                    string after = Convert.ToString(row[col]);
                    if (!col.ReadOnly && before.Trim() != after.Trim())
                        return true;
                }
            }
            return false;
        }

        // Поиск по части фамилии или телефона (ФТ-04)
        private void btnFind_Click(object sender, EventArgs e)
        {
            if (HasChanges())
            {
                Ui.ShowError("Сначала сохраните или отмените изменения.");
                return;
            }
            string text = txtSearch.Text.Trim();
            if (text == "")
            {
                LoadAll();
                return;
            }
            patientsTableAdapter.FillBySearch(dentalOfficeDataSet.Patients, text);
            if (patientsBindingSource.Count == 0)
                Ui.ShowInfo("Пациенты не найдены.");
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            if (HasChanges())
            {
                Ui.ShowError("Сначала сохраните или отмените изменения.");
                return;
            }
            txtSearch.Clear();
            LoadAll();
        }

        // При выборе пациента загружаем историю его посещений (ФТ-14)
        private void patientsBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            dentalOfficeDataSet.Schedule.Clear();
            DataRowView view = patientsBindingSource.Current as DataRowView;
            if (view == null || view.IsNew)
                return;
            DentalOfficeDataSet.PatientsRow patient = (DentalOfficeDataSet.PatientsRow)view.Row;
            if (patient.RowState == DataRowState.Added)
                return;   // новый пациент ещё не сохранён
            try
            {
                scheduleTableAdapter.FillByPatient(dentalOfficeDataSet.Schedule, patient.PatientId);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить историю.\n" + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); return; }

            // Новая карточка с пустыми полями
            DentalOfficeDataSet.PatientsRow row = dentalOfficeDataSet.Patients.NewPatientsRow();
            row.LastName = "";
            row.FirstName = "";
            row.Phone = "";
            row.BirthDate = DateTime.Today.AddYears(-30);
            row.RegistrationDate = DateTime.Today;
            dentalOfficeDataSet.Patients.AddPatientsRow(row);

            patientsBindingSource.Position = patientsBindingSource.Find("PatientId", row.PatientId);
            txtLastName.Focus();
        }

        // Проверка обязательных полей карточки (ФТ-03)
        private string CheckPatient(DentalOfficeDataSet.PatientsRow row)
        {
            if (row.LastName.Trim() == "" || row.FirstName.Trim() == "")
                return "Укажите фамилию и имя пациента.";
            if (row.Phone.Trim() == "")
                return "Укажите телефон пациента.";
            if (row.BirthDate > DateTime.Today || row.BirthDate.Year < 1900)
                return "Дата рождения указана неверно.";
            return null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); return; }

            Validate();
            patientsBindingSource.EndEdit();

            // Проверяем только новые и изменённые карточки
            foreach (DentalOfficeDataSet.PatientsRow row in dentalOfficeDataSet.Patients)
            {
                if (row.RowState != DataRowState.Added && row.RowState != DataRowState.Modified)
                    continue;
                // Пустые необязательные поля сохраняем как NULL
                foreach (string col in new string[] { "MiddleName", "Address", "Allergies" })
                {
                    if (Convert.ToString(row[col]).Trim() == "")
                        row[col] = DBNull.Value;
                }
                string error = CheckPatient(row);
                if (error != null)
                {
                    patientsBindingSource.Position = patientsBindingSource.Find("PatientId", row.PatientId);
                    Ui.ShowError(error);
                    return;
                }
            }

            try
            {
                int count = patientsTableAdapter.Update(dentalOfficeDataSet.Patients);
                Ui.ShowInfo("Сохранено карточек: " + count + ".");
            }
            catch (SqlException ex)
            {
                Ui.ShowError("Ошибка сохранения.\n" + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            patientsBindingSource.CancelEdit();
            dentalOfficeDataSet.Patients.RejectChanges();
        }

        // Запись выбранного пациента на приём
        private void btnNewAppointment_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsRegistrar) { Ui.NoRights(); return; }

            DataRowView view = patientsBindingSource.Current as DataRowView;
            if (view == null || HasChanges())
            {
                Ui.ShowError("Выберите сохранённую карточку пациента.");
                return;
            }
            int patientId = ((DentalOfficeDataSet.PatientsRow)view.Row).PatientId;
            using (AppointmentEditForm form = new AppointmentEditForm(0, patientId))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    patientsBindingSource_CurrentChanged(null, EventArgs.Empty);
            }
        }

        private void PatientsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CurrentUser.IsRegistrar && HasChanges() &&
                !Ui.Ask("Есть несохранённые изменения. Закрыть без сохранения?"))
                e.Cancel = true;
        }
    }
}
