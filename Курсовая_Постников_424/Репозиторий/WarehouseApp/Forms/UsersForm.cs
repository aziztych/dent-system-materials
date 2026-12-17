using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Учётные записи пользователей и их роли (ФТ-13)
    public partial class UsersForm : Form
    {
        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.CanManageUsers) { Ui.NoRights(); Close(); return; }
            try
            {
                rolesTableAdapter.Fill(warehouseDataSet.Roles);
                usersTableAdapter.Fill(warehouseDataSet.Users);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось загрузить пользователей.\n" + ex.Message);
            }
            Ui.SetDefaults(warehouseDataSet.Users);
            warehouseDataSet.Users.RoleIdColumn.DefaultValue = CurrentUser.Storekeeper;
        }

        private WarehouseDataSet.UsersRow CurrentRow()
        {
            DataRowView view = usersBindingSource.Current as DataRowView;
            return view == null ? null : (WarehouseDataSet.UsersRow)view.Row;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            WarehouseDataSet.UsersRow u = warehouseDataSet.Users.NewUsersRow();
            u.Login = "";
            u.FullName = "";
            u.RoleId = CurrentUser.Storekeeper;   // роль по умолчанию, меняется в списке
            u.IsActive = true;
            u.PasswordHash = "";
            u.PasswordSalt = "";
            warehouseDataSet.Users.AddUsersRow(u);
            usersBindingSource.Position = usersBindingSource.Find("UserId", u.UserId);
            txtPassword.Clear();
            txtLogin.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.CanManageUsers) { Ui.NoRights(); return; }
            Validate();
            usersBindingSource.EndEdit();
            WarehouseDataSet.UsersRow u = CurrentRow();
            if (u == null) return;

            string login = u.IsNull("Login") ? "" : u.Login.Trim();
            if (login.Length < 3) { Ui.ShowError("Логин должен содержать не менее 3 символов."); return; }
            if (u.IsNull("FullName") || u.FullName.Trim() == "") { Ui.ShowError("Укажите ФИО пользователя."); return; }
            if (u.UserId == CurrentUser.UserId && (!u.IsActive || u.RoleId != CurrentUser.Admin))
            {
                Ui.ShowError("Нельзя заблокировать свою учётную запись или снять с неё роль администратора.");
                return;
            }

            // Новый пароль обязателен для новой записи; для существующей — только если введён
            string password = txtPassword.Text;
            bool isNew = u.RowState == DataRowState.Added;
            if (isNew || password != "")
            {
                string weak = PasswordHasher.CheckStrength(password);
                if (weak != null) { Ui.ShowError(weak); return; }
                u.PasswordSalt = PasswordHasher.NewSalt();
                u.PasswordHash = PasswordHasher.GetHash(password, u.PasswordSalt);
            }
            u.Login = login;
            u.FullName = u.FullName.Trim();

            try
            {
                usersTableAdapter.Update(warehouseDataSet.Users);
                txtPassword.Clear();
                Ui.ShowInfo("Учётная запись сохранена.");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    Ui.ShowError("Пользователь с логином «" + login + "» уже есть.");
                else
                    Ui.ShowError("Ошибка сохранения.\n" + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            usersBindingSource.CancelEdit();
            warehouseDataSet.Users.RejectChanges();
            txtPassword.Clear();
        }

        private void UsersForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Validate();
            usersBindingSource.EndEdit();
            if (CurrentUser.CanManageUsers && Ui.HasRealChanges(warehouseDataSet) &&
                !Ui.Ask("Есть несохранённые изменения. Закрыть без сохранения?"))
                e.Cancel = true;
        }
    }
}
