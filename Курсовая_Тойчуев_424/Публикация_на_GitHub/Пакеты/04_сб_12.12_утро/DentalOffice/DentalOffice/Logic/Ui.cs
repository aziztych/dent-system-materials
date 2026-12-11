using System.Drawing;
using System.Windows.Forms;

namespace DentalOffice
{
    // Общие цвета интерфейса и окна сообщений
    public static class Ui
    {
        public static readonly Color Accent = Color.FromArgb(31, 111, 178);       // заголовки, кнопки
        public static readonly Color Panel = Color.FromArgb(232, 241, 250);       // фон панелей
        public static readonly Color Error = Color.FromArgb(192, 57, 43);         // текст ошибок
        public static readonly Color DoneRow = Color.FromArgb(227, 244, 225);     // завершённый приём
        public static readonly Color CanceledRow = Color.FromArgb(235, 235, 235); // отменённая запись
        public static readonly Color NoShowRow = Color.FromArgb(251, 227, 225);   // неявка

        public static void ShowError(string text)
        {
            MessageBox.Show(text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowInfo(string text)
        {
            MessageBox.Show(text, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Ask(string text)
        {
            return MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Сообщение при попытке выполнить операцию без прав
        public static void NoRights()
        {
            ShowError("Операция недоступна для вашей роли.");
        }
    }
}
