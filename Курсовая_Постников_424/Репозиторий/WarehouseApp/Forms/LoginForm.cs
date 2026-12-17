using System;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Вход в систему по логину и паролю (ФТ-01)
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            if (login == "" || password == "")
            {
                lblError.Text = "Введите логин и пароль.";
                return;
            }

            try
            {
                usersTableAdapter.FillByLogin(warehouseDataSet.Users, login);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Нет связи с базой данных.\n" + ex.Message);
                return;
            }

            // Хеш введённого пароля с солью пользователя сравнивается с хешем из БД
            if (warehouseDataSet.Users.Count == 0 ||
                !PasswordHasher.Check(password, warehouseDataSet.Users[0].PasswordSalt, warehouseDataSet.Users[0].PasswordHash))
            {
                lblError.Text = "Неверный логин или пароль.";
                txtPassword.Clear();
                return;
            }

            WarehouseDataSet.UsersRow user = warehouseDataSet.Users[0];
            if (!user.IsActive)
            {
                lblError.Text = "Учётная запись заблокирована. Обратитесь к администратору.";
                return;
            }

            CurrentUser.SignIn(user);
            DialogResult = DialogResult.OK;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
