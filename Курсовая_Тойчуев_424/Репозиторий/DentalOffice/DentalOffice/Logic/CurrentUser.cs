namespace DentalOffice
{
    // Сведения о пользователе, который вошёл в программу
    public static class CurrentUser
    {
        // Коды ролей из таблицы Roles
        public const int Admin = 1;
        public const int Registrar = 2;
        public const int Doctor = 3;

        public static int UserId { get; private set; }
        public static int RoleId { get; private set; }
        public static int DoctorId { get; private set; }   // 0, если пользователь не врач
        public static string FullName { get; private set; }

        public static bool IsAdmin { get { return RoleId == Admin; } }
        public static bool IsRegistrar { get { return RoleId == Registrar; } }
        public static bool IsDoctor { get { return RoleId == Doctor; } }

        // Запоминаем пользователя после успешного входа
        public static void SignIn(DentalOfficeDataSet.UsersRow user)
        {
            UserId = user.UserId;
            RoleId = user.RoleId;
            DoctorId = user.IsDoctorIdNull() ? 0 : user.DoctorId;
            FullName = user.LastName + " " + user.FirstName;
        }

        public static string RoleName
        {
            get
            {
                if (IsAdmin) return "Администратор";
                if (IsRegistrar) return "Регистратор";
                if (IsDoctor) return "Врач";
                return "";
            }
        }
    }
}
