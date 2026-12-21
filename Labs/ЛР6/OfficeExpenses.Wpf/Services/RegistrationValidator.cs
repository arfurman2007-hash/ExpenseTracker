using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace OfficeExpenses.Wpf.Services
{
    /// <summary>Проверка данных формы регистрации до записи в БД (вместо try-catch — условные проверки).</summary>
    public static class RegistrationValidator
    {
        public const int MinPasswordLength = 6;

        /// <summary>Возвращает список ошибок; пустой список — данные корректны.</summary>
        public static List<string> Validate(string lastName, string firstName, string email,
                                            string password, string passwordRepeat, string codeWord,
                                            bool hasQuestion, string answer, bool isAgreed)
        {
            List<string> errors = new List<string>();
            if (string.IsNullOrWhiteSpace(lastName)) errors.Add("Не указана фамилия.");
            if (string.IsNullOrWhiteSpace(firstName)) errors.Add("Не указано имя.");
            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errors.Add("E-mail указан неверно.");
            }
            if (password == null || password.Length < MinPasswordLength)
            {
                errors.Add("Минимальная длина пароля — " + MinPasswordLength + " символов.");
            }
            else
            {
                bool hasDigit = password.Any(char.IsDigit);
                bool hasLetter = password.Any(char.IsLetter);
                if (!hasDigit || !hasLetter) errors.Add("Пароль должен содержать буквы и цифры.");
            }
            if (password != passwordRepeat) errors.Add("Пароли не совпадают.");
            if (string.IsNullOrWhiteSpace(codeWord) || codeWord.Trim().Contains(" "))
            {
                errors.Add("Кодовое слово должно состоять из одного слова.");
            }
            if (!hasQuestion) errors.Add("Не выбран секретный вопрос.");
            if (string.IsNullOrWhiteSpace(answer)) errors.Add("Не указан ответ на секретный вопрос.");
            if (!isAgreed) errors.Add("Необходимо согласиться с условиями.");
            return errors;
        }
    }
}
