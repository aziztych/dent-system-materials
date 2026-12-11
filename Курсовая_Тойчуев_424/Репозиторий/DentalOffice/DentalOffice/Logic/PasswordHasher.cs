using System.Security.Cryptography;
using System.Text;

namespace DentalOffice
{
    // Хеширование пароля по алгоритму SHA-256 (в БД пароль не хранится)
    public static class PasswordHasher
    {
        // Возвращает хеш пароля строкой из 64 шестнадцатеричных символов
        public static string GetHash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
