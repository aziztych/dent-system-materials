using System.Data;

namespace DentalOffice
{
    // Расчёт стоимости приёма и проверка строк с услугами
    public static class VisitCalculator
    {
        // Сумма по одной строке: цена × количество
        public static decimal LineSum(decimal price, int quantity)
        {
            return price * quantity;
        }

        // Стоимость приёма — сумма всех строк (ФТ-12)
        public static decimal Total(DentalOfficeDataSet.AppointmentServicesDataTable lines)
        {
            decimal total = 0;
            foreach (DentalOfficeDataSet.AppointmentServicesRow row in lines)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;   // удалённые строки не считаем
                total += LineSum(row.Price, row.Quantity);
            }
            return total;
        }

        // Номер зуба по международной схеме: 11–18, 21–28, 31–38, 41–48
        public static bool IsToothValid(int tooth)
        {
            int quarter = tooth / 10;   // четверть челюсти
            int number = tooth % 10;    // номер зуба в четверти
            return quarter >= 1 && quarter <= 4 && number >= 1 && number <= 8;
        }

        // Проверка одной строки. tooth = null, если услуга не относится к зубу
        public static string CheckLine(int? tooth, int quantity)
        {
            if (tooth != null && !IsToothValid(tooth.Value))
                return "Номер зуба " + tooth + " указан неверно (допустимо 11–18, 21–28, 31–38, 41–48).";
            if (quantity < 1)
                return "Количество должно быть не меньше 1.";
            return null;
        }

        // Проверка приёма перед завершением
        public static string CheckVisit(string diagnosis, int lineCount)
        {
            if (string.IsNullOrWhiteSpace(diagnosis))
                return "Укажите диагноз.";
            if (lineCount == 0)
                return "Добавьте хотя бы одну оказанную услугу.";
            return null;
        }
    }
}
