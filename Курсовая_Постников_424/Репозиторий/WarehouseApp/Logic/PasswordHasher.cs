using System;
using System.Security.Cryptography;
using System.Text;

namespace WarehouseApp
{
    // Хеширование пароля: PBKDF2 (HMAC-SHA256, 10000 итераций) со случайной солью.
    // В БД хранятся только соль и хеш в виде шестнадцатеричных строк.
    public static class PasswordHasher
    {
        private const int Iterations = 10000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string NewSalt()
        {
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);
            return ToHex(salt);
        }

        public static string GetHash(string password, string saltHex)
        {
            using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(password),
                       FromHex(saltHex), Iterations, HashAlgorithmName.SHA256))
                return ToHex(kdf.GetBytes(HashSize));
        }

        public static bool Check(string password, string saltHex, string hashHex)
        {
            return string.Equals(GetHash(password, saltHex), hashHex, StringComparison.OrdinalIgnoreCase);
        }

        // Пароль: не меньше 6 символов, хотя бы одна буква и одна цифра
        public static string CheckStrength(string password)
        {
            bool letter = false, digit = false;
            foreach (char c in password)
            {
                if (char.IsLetter(c)) letter = true;
                if (char.IsDigit(c)) digit = true;
            }
            if (password.Length < 6 || !letter || !digit)
                return "Пароль должен содержать не менее 6 символов, в том числе буквы и цифры.";
            return null;
        }

        private static string ToHex(byte[] bytes)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        private static byte[] FromHex(string hex)
        {
            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }
    }
}
