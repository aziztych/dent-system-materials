namespace DentalOffice
{
    // Коды состояний записи из таблицы AppointmentStatuses
    public static class Statuses
    {
        public const int Planned = 1;   // Запланирован
        public const int Done = 2;      // Завершён
        public const int Canceled = 3;  // Отменён
        public const int NoShow = 4;    // Неявка
    }
}
