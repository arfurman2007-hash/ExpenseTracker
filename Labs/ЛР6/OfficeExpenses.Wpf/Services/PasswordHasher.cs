using System.Security.Cryptography;
using System.Text;

namespace OfficeExpenses.Wpf.Services
{
    /// <summary>Хеширование паролей: в БД хранится только SHA-256, а не сам пароль.</summary>
    public static class PasswordHasher
    {
        /// <summary>Возвращает SHA-256 строки в виде 64 шестнадцатеричных символов (верхний регистр).</summary>
        public static string ComputeHash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
                StringBuilder result = new StringBuilder(64);
                foreach (byte b in bytes)
                {
                    result.Append(b.ToString("X2"));
                }
                return result.ToString();
            }
        }
    }
}
