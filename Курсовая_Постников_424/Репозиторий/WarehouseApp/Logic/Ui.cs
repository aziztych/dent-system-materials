using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WarehouseApp
{
    // Общие цвета интерфейса и окна сообщений
    public static class Ui
    {
        public static readonly Color Accent = Color.FromArgb(38, 110, 90);       // заголовки, кнопки
        public static readonly Color Panel = Color.FromArgb(234, 244, 239);      // фон панелей
        public static readonly Color Error = Color.FromArgb(192, 57, 43);        // текст ошибок
        public static readonly Color LowStock = Color.FromArgb(253, 236, 206);   // остаток ниже минимального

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

        public static void NoRights()
        {
            ShowError("Операция недоступна для вашей роли.");
        }

        // Значения по умолчанию для новой строки: пустой текст, ноль, «истина»,
        // чтобы строка, добавленная через BindingSource.AddNew, не содержала NULL в обязательных столбцах
        public static void SetDefaults(DataTable table)
        {
            foreach (DataColumn c in table.Columns)
            {
                if (c.AllowDBNull || c.AutoIncrement || c.Expression != "") continue;
                if (c.DataType == typeof(string)) c.DefaultValue = "";
                else if (c.DataType == typeof(decimal)) c.DefaultValue = 0m;
                else if (c.DataType == typeof(bool)) c.DefaultValue = true;
            }
        }

        // Количество без лишних нулей: 12, 30,5, 0,125
        public static string Qty(decimal value)
        {
            return value.ToString("0.###");
        }

        /// <summary>
        /// Есть ли в наборе данных настоящие изменения. Привязанные поля при простом
        /// просмотре записи могут переписать то же значение, и строка получает признак
        /// Modified без фактической правки; такие строки не считаются изменёнными.
        /// </summary>
        public static bool HasRealChanges(DataSet data)
        {
            foreach (DataTable table in data.Tables)
            {
                foreach (DataRow row in table.Rows)
                {
                    if (row.RowState == DataRowState.Added || row.RowState == DataRowState.Deleted)
                        return true;
                    if (row.RowState != DataRowState.Modified)
                        continue;
                    foreach (DataColumn col in table.Columns)
                    {
                        if (col.Expression.Length > 0)
                            continue;
                        if (!Equals(row[col, DataRowVersion.Original], row[col, DataRowVersion.Current]))
                            return true;
                    }
                }
            }
            return false;
        }
    }
}
