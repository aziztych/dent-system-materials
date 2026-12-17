namespace WarehouseApp
{
    // Сведения о пользователе, который вошёл в программу, и права его роли
    public static class CurrentUser
    {
        // Коды ролей из таблицы Roles
        public const int Admin = 1;
        public const int Storekeeper = 2;
        public const int Manager = 3;

        public static int UserId { get; private set; }
        public static int RoleId { get; private set; }
        public static string FullName { get; private set; }

        public static bool IsAdmin { get { return RoleId == Admin; } }
        public static bool IsStorekeeper { get { return RoleId == Storekeeper; } }
        public static bool IsManager { get { return RoleId == Manager; } }

        // Матрица прав (таблица прав доступа в пояснительной записке)
        public static bool CanEditProducts { get { return IsStorekeeper; } }
        public static bool CanPostDocuments { get { return IsStorekeeper; } }
        public static bool CanViewDocuments { get { return IsStorekeeper || IsManager; } }
        public static bool CanEditFirms { get { return IsManager; } }
        public static bool CanViewFirms { get { return IsStorekeeper || IsManager; } }
        public static bool CanViewReports { get { return IsStorekeeper || IsManager; } }
        public static bool CanManageUsers { get { return IsAdmin; } }

        public static void SignIn(WarehouseDataSet.UsersRow user)
        {
            UserId = user.UserId;
            RoleId = user.RoleId;
            FullName = user.FullName;
        }

        public static string RoleName
        {
            get
            {
                if (IsAdmin) return "Администратор";
                if (IsStorekeeper) return "Кладовщик";
                if (IsManager) return "Менеджер";
                return "";
            }
        }
    }
}
