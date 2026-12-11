using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DentalOffice
{
    // Справочник врачей и специальностей (ФТ-15)
    public partial class DoctorsForm : Form
    {
        private bool showingChecks;   // идёт заполнение списка специальностей

        public DoctorsForm()
        {
            InitializeComponent();
        }

        private void DoctorsForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); Close(); return; }

            try
            {
                doctorsTableAdapter.Fill(dentalOfficeDataSet.Doctors);
                specialtiesTableAdapter.Fill(dentalOfficeDataSet.Specialties);
                doctorSpecialtiesTableAdapter.Fill(dentalOfficeDataSet.DoctorSpecialties);
                usersTableAdapter.Fill(dentalOfficeDataSet.Users);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить данные.\n" + ex.Message);
            }
            ShowSpecialties();
        }

        private DentalOfficeDataSet.DoctorsRow CurrentDoctor()
        {
            DataRowView view = doctorsBindingSource.Current as DataRowView;
            if (view == null) return null;
            return (DentalOfficeDataSet.DoctorsRow)view.Row;
        }

        // Связь врача со специальностью (в том числе удалённая, но ещё не сохранённая)
        private DentalOfficeDataSet.DoctorSpecialtiesRow FindLink(int doctorId, int specialtyId)
        {
            foreach (DentalOfficeDataSet.DoctorSpecialtiesRow link in dentalOfficeDataSet.DoctorSpecialties)
            {
                DataRowVersion version = link.RowState == DataRowState.Deleted
                    ? DataRowVersion.Original : DataRowVersion.Current;
                if ((int)link["DoctorId", version] == doctorId && (int)link["SpecialtyId", version] == specialtyId)
                    return link;
            }
            return null;
        }

        // Отмечаем специальности выбранного врача
        private void ShowSpecialties()
        {
            showingChecks = true;
            DentalOfficeDataSet.DoctorsRow doctor = CurrentDoctor();
            for (int i = 0; i < clbSpecialties.Items.Count; i++)
            {
                int specialtyId = (int)((DataRowView)clbSpecialties.Items[i])["SpecialtyId"];
                bool has = false;
                if (doctor != null && doctor.RowState != DataRowState.Deleted)
                {
                    DentalOfficeDataSet.DoctorSpecialtiesRow link = FindLink(doctor.DoctorId, specialtyId);
                    has = link != null && link.RowState != DataRowState.Deleted;
                }
                clbSpecialties.SetItemChecked(i, has);
            }
            showingChecks = false;
        }

        private void doctorsBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            ShowSpecialties();
        }

        // Отметка или снятие специальности у врача
        private void clbSpecialties_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (showingChecks) return;

            DentalOfficeDataSet.DoctorsRow doctor = CurrentDoctor();
            if (doctor == null || doctor.RowState == DataRowState.Added)
            {
                e.NewValue = e.CurrentValue;
                Ui.ShowError("Сначала сохраните врача, затем выберите специальности.");
                return;
            }

            int specialtyId = (int)((DataRowView)clbSpecialties.Items[e.Index])["SpecialtyId"];
            if (specialtyId < 0)
            {
                e.NewValue = e.CurrentValue;
                Ui.ShowError("Сначала сохраните новую специальность.");
                return;
            }

            DentalOfficeDataSet.DoctorSpecialtiesRow link = FindLink(doctor.DoctorId, specialtyId);
            if (e.NewValue == CheckState.Checked)
            {
                if (link == null)
                    dentalOfficeDataSet.DoctorSpecialties.AddDoctorSpecialtiesRow(doctor.DoctorId, specialtyId);
                else if (link.RowState == DataRowState.Deleted)
                    link.RejectChanges();   // вернуть удалённую связь
            }
            else if (link != null && link.RowState != DataRowState.Deleted)
            {
                link.Delete();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); return; }

            DentalOfficeDataSet.DoctorsRow row = dentalOfficeDataSet.Doctors.NewDoctorsRow();
            row.LastName = "";
            row.FirstName = "";
            row.Phone = "";
            row.Cabinet = "";
            row.IsActive = true;
            dentalOfficeDataSet.Doctors.AddDoctorsRow(row);

            doctorsBindingSource.Position = doctorsBindingSource.Find("DoctorId", row.DoctorId);
            doctorsDataGridView.CurrentCell = doctorsDataGridView.CurrentRow.Cells[colLastName.Index];
            doctorsDataGridView.BeginEdit(true);
        }

        // Врача, который уже есть в записях, не удаляем, а делаем неактивным
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); return; }

            DentalOfficeDataSet.DoctorsRow doctor = CurrentDoctor();
            if (doctor == null) return;

            if (doctor.RowState == DataRowState.Added)
            {
                doctor.Delete();   // новая строка ещё не в БД
                return;
            }

            int used = doctorsTableAdapter.CountAppointments(doctor.DoctorId) ?? 0;
            bool hasUser = false;
            foreach (DentalOfficeDataSet.UsersRow user in dentalOfficeDataSet.Users)
            {
                if (!user.IsDoctorIdNull() && user.DoctorId == doctor.DoctorId)
                    hasUser = true;
            }

            if (used > 0 || hasUser)
            {
                doctor.IsActive = false;
                Ui.ShowInfo("Врач уже есть в записях на приём или у него есть учётная запись, " +
                            "поэтому он не удалён, а отмечен как неработающий.\nНажмите «Сохранить».");
                return;
            }

            if (!Ui.Ask("Удалить врача " + doctor.LastName + " " + doctor.FirstName + "?"))
                return;

            // Сначала удаляем связи со специальностями
            foreach (DentalOfficeDataSet.DoctorSpecialtiesRow link in dentalOfficeDataSet.DoctorSpecialties)
            {
                if (link.RowState != DataRowState.Deleted && link.DoctorId == doctor.DoctorId)
                    link.Delete();
            }
            doctor.Delete();
        }

        private void btnAddSpecialty_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); return; }

            DentalOfficeDataSet.SpecialtiesRow row = dentalOfficeDataSet.Specialties.NewSpecialtiesRow();
            row.SpecialtyName = "Новая специальность";
            dentalOfficeDataSet.Specialties.AddSpecialtiesRow(row);

            specialtiesBindingSource.Position = specialtiesBindingSource.Find("SpecialtyId", row.SpecialtyId);
            specialtiesDataGridView.CurrentCell = specialtiesDataGridView.CurrentRow.Cells[0];
            specialtiesDataGridView.BeginEdit(true);
        }

        // Проверка обязательных полей перед сохранением
        private string CheckData()
        {
            foreach (DentalOfficeDataSet.DoctorsRow d in dentalOfficeDataSet.Doctors)
            {
                if (d.RowState == DataRowState.Deleted) continue;
                if (d.LastName.Trim() == "" || d.FirstName.Trim() == "" ||
                    d.Phone.Trim() == "" || d.Cabinet.Trim() == "")
                    return "У врача должны быть заполнены фамилия, имя, телефон и кабинет.";
            }
            foreach (DentalOfficeDataSet.SpecialtiesRow s in dentalOfficeDataSet.Specialties)
            {
                if (s.RowState != DataRowState.Deleted && s.SpecialtyName.Trim() == "")
                    return "Название специальности не может быть пустым.";
            }
            return null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); return; }

            Validate();
            doctorsBindingSource.EndEdit();
            specialtiesBindingSource.EndEdit();

            string error = CheckData();
            if (error != null)
            {
                Ui.ShowError(error);
                return;
            }

            try
            {
                // Врачи, специальности и связи сохраняются в одной транзакции
                tableAdapterManager.UpdateAll(dentalOfficeDataSet);
                ShowSpecialties();
                Ui.ShowInfo("Изменения сохранены.");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    Ui.ShowError("Такая специальность уже есть в справочнике.");
                else
                    Ui.ShowError("Ошибка сохранения.\n" + ex.Message);
            }
        }

        private void grid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
            Ui.ShowError("Значение введено неверно.");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void DoctorsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CurrentUser.IsAdmin && dentalOfficeDataSet.HasChanges() &&
                !Ui.Ask("Есть несохранённые изменения. Закрыть без сохранения?"))
                e.Cancel = true;
        }
    }
}
