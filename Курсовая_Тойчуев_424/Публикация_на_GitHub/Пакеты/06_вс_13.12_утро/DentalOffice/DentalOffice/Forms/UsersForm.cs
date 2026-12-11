using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DentalOffice
{
    // Учётные записи: создание, роль, блокировка (ФТ-16)
    public partial class UsersForm : Form
    {
        private bool isNew;   // заполняется новая учётная запись

        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); Close(); return; }
            try
            {
                rolesTableAdapter.Fill(dentalOfficeDataSet.Roles);
                doctorsTableAdapter.Fill(dentalOfficeDataSet.Doctors);
                usersTableAdapter.Fill(dentalOfficeDataSet.Users);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить данные.\n" + ex.Message);
            }
            ShowUser();
        }

        private DentalOfficeDataSet.UsersRow SelectedUser()
        {
            DataRowView view = usersBindingSource.Current as DataRowView;
            if (view == null) return null;
            return (DentalOfficeDataSet.UsersRow)view.Row;
        }

        // Показать выбранного пользователя в полях справа
        private void ShowUser()
        {
            isNew = false;
            txtPassword.Clear();
            DentalOfficeDataSet.UsersRow user = SelectedUser();
            if (user == null)
                return;
            txtLogin.Text = user.Login;
            txtLastName.Text = user.LastName;
            txtFirstName.Text = user.FirstName;
            txtMiddleName.Text = user.IsMiddleNameNull() ? "" : user.MiddleName;
            cbRole.SelectedValue = user.RoleId;
            if (user.IsDoctorIdNull())
                cbDoctor.SelectedIndex = -1;
            else
                cbDoctor.SelectedValue = user.DoctorId;
            chkActive.Checked = user.IsActive;
        }

        private void usersBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            ShowUser();
        }

        // Врача выбираем только для роли «Врач»
        private void cbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool doctorRole = cbRole.SelectedValue is int && (int)cbRole.SelectedValue == CurrentUser.Doctor;
            cbDoctor.Enabled = doctorRole;
            if (!doctorRole)
                cbDoctor.SelectedIndex = -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); return; }
            isNew = true;
            txtLogin.Clear();
            txtPassword.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            cbRole.SelectedValue = CurrentUser.Registrar;
            chkActive.Checked = true;
            txtLogin.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ShowUser();
        }

        // Проверка полей. Возвращает текст ошибки или null
        private string CheckFields(DentalOfficeDataSet.UsersRow current)
        {
            string login = txtLogin.Text.Trim();
            if (login == "" || txtLastName.Text.Trim() == "" || txtFirstName.Text.Trim() == "")
                return "Заполните логин, фамилию и имя.";
            if (cbRole.SelectedValue == null)
                return "Выберите роль.";
            int roleId = (int)cbRole.SelectedValue;
            if (roleId == CurrentUser.Doctor && cbDoctor.SelectedValue == null)
                return "Для роли «Врач» выберите врача.";
            if (isNew && txtPassword.Text == "")
                return "Укажите пароль для новой учётной записи.";
            if (txtPassword.Text != "" && txtPassword.Text.Length < 6)
                return "Пароль должен быть не короче 6 символов.";

            foreach (DentalOfficeDataSet.UsersRow other in dentalOfficeDataSet.Users)
            {
                if (other == current) continue;
                if (string.Equals(other.Login, login, StringComparison.OrdinalIgnoreCase))
                    return "Логин «" + login + "» уже занят.";
                if (roleId == CurrentUser.Doctor && !other.IsDoctorIdNull() &&
                    other.DoctorId == (int)cbDoctor.SelectedValue)
                    return "У этого врача уже есть учётная запись.";
            }

            // Администратор не может заблокировать себя или снять с себя роль
            if (current != null && current.UserId == CurrentUser.UserId &&
                (!chkActive.Checked || roleId != CurrentUser.Admin))
                return "Нельзя заблокировать свою учётную запись или изменить свою роль.";
            return null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); return; }

            DentalOfficeDataSet.UsersRow user = isNew ? null : SelectedUser();
            if (!isNew && user == null)
                return;

            string error = CheckFields(user);
            if (error != null)
            {
                Ui.ShowError(error);
                return;
            }

            if (isNew)
                user = dentalOfficeDataSet.Users.NewUsersRow();

            user.Login = txtLogin.Text.Trim();
            user.LastName = txtLastName.Text.Trim();
            user.FirstName = txtFirstName.Text.Trim();
            if (txtMiddleName.Text.Trim() == "")
                user.SetMiddleNameNull();
            else
                user.MiddleName = txtMiddleName.Text.Trim();
            user.RoleId = (int)cbRole.SelectedValue;
            if (user.RoleId == CurrentUser.Doctor)
                user.DoctorId = (int)cbDoctor.SelectedValue;
            else
                user.SetDoctorIdNull();
            user.IsActive = chkActive.Checked;

            // В БД хранится только хеш пароля (НФТ-02)
            if (txtPassword.Text != "")
                user.PasswordHash = PasswordHasher.GetHash(txtPassword.Text);

            if (isNew)
                dentalOfficeDataSet.Users.AddUsersRow(user);

            try
            {
                usersTableAdapter.Update(dentalOfficeDataSet.Users);
                usersBindingSource.Position = usersBindingSource.Find("UserId", user.UserId);
                ShowUser();
                Ui.ShowInfo("Учётная запись сохранена.");
            }
            catch (SqlException ex)
            {
                dentalOfficeDataSet.Users.RejectChanges();
                Ui.ShowError("Ошибка сохранения.\n" + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
