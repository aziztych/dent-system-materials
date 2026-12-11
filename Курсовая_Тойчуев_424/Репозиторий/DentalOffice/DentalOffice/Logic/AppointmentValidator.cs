using System;

namespace DentalOffice
{
    // Проверка записи на приём: рабочее время и занятость врача
    public static class AppointmentValidator
    {
        public const int WorkStartHour = 9;   // начало рабочего дня
        public const int WorkEndHour = 20;    // конец рабочего дня

        // Проверка времени записи (ФТ-07).
        // Возвращает текст ошибки или null, если всё правильно
        public static string CheckTime(DateTime start, int minutes, DateTime now)
        {
            if (minutes <= 0)
                return "Длительность приёма должна быть больше нуля.";

            if (start < now)
                return "Нельзя записать пациента на прошедшее время.";

            DateTime end = start.AddMinutes(minutes);
            DateTime dayStart = start.Date.AddHours(WorkStartHour);
            DateTime dayEnd = start.Date.AddHours(WorkEndHour);

            if (start < dayStart || end > dayEnd)
                return "Приём должен быть в рабочее время с 9:00 до 20:00.";

            return null;
        }

        // Полная проверка записи (ФТ-06, ФТ-07).
        // overlaps — сколько запланированных записей врача пересекаются с интервалом
        public static string Check(DateTime start, int minutes, DateTime now, int overlaps)
        {
            string error = CheckTime(start, minutes, now);
            if (error != null)
                return error;

            if (overlaps > 0)
                return "У врача уже есть запись на это время.";

            return null;
        }
    }
}
