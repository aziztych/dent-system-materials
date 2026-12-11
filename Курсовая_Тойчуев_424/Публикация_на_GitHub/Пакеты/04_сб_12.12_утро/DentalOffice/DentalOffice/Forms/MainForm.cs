using System;
using System.Windows.Forms;

namespace DentalOffice
{
    // Главное меню: набор кнопок зависит от роли (ФТ-02)
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = CurrentUser.FullName + " — " + CurrentUser.RoleName;

            // Регистратор и врач работают с пациентами и расписанием
            btnPatients.Visible = CurrentUser.IsRegistrar || CurrentUser.IsDoctor;
            btnSchedule.Visible = CurrentUser.IsRegistrar || CurrentUser.IsDoctor;

            // Администратор ведёт справочники, пользователей и смотрит отчёт
            btnDoctors.Visible = CurrentUser.IsAdmin;
            btnServices.Visible = CurrentUser.IsAdmin;
            btnUsers.Visible = CurrentUser.IsAdmin;
            btnReport.Visible = CurrentUser.IsAdmin;
        }

        // Открыть форму раздела как диалог
        private void OpenForm(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            OpenForm(new PatientsForm());
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            OpenForm(new AppointmentsForm());
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            OpenForm(new DoctorsForm());
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            OpenForm(new ServicesForm());
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            OpenForm(new UsersForm());
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            OpenForm(new ReportForm());
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
