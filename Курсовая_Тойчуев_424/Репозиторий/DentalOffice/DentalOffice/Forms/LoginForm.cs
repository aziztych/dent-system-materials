using System;
using System.Windows.Forms;

namespace DentalOffice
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

            // Ищем пользователя по логину
            try
            {
                usersTableAdapter.FillByLogin(dentalOfficeDataSet.Users, login);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Нет связи с базой данных.\n" + ex.Message);
                return;
            }

            // Сравниваем хеш введённого пароля с хешем из БД
            if (dentalOfficeDataSet.Users.Count == 0 ||
                dentalOfficeDataSet.Users[0].PasswordHash != PasswordHasher.GetHash(password))
            {
                lblError.Text = "Неверный логин или пароль.";
                txtPassword.Clear();
                return;
            }

            DentalOfficeDataSet.UsersRow user = dentalOfficeDataSet.Users[0];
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
