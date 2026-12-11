using System;
using System.Windows.Forms;

namespace DentalOffice
{
    // Отчёт: завершённые приёмы и выручка по врачам за период (ФТ-17)
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin) { Ui.NoRights(); Close(); return; }

            // По умолчанию — с начала текущего месяца по сегодня
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
            BuildReport();
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            BuildReport();
        }

        private void BuildReport()
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;
            if (from > to)
            {
                Ui.ShowError("Дата начала периода больше даты окончания.");
                return;
            }

            try
            {
                reportTableAdapter.Fill(dentalOfficeDataSet.Report, from, to);
            }
            catch (Exception ex)
            {
                Ui.ShowError("Не удалось сформировать отчёт.\n" + ex.Message);
                return;
            }

            // Итоги по всем врачам
            int visits = 0;
            decimal revenue = 0, paid = 0;
            foreach (DentalOfficeDataSet.ReportRow row in dentalOfficeDataSet.Report)
            {
                visits += row.VisitCount;
                revenue += row.Revenue;
                paid += row.PaidSum;
            }

            if (visits == 0)
                lblTotal.Text = "За выбранный период завершённых приёмов нет.";
            else
                lblTotal.Text = "Итого: приёмов — " + visits + ", стоимость — " + revenue.ToString("N2") +
                                " руб., оплачено — " + paid.ToString("N2") + " руб., не оплачено — " +
                                (revenue - paid).ToString("N2") + " руб.";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
