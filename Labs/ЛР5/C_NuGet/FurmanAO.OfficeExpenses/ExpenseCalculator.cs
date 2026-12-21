using System;
using System.Collections.Generic;
using System.Linq;

namespace FurmanAO.OfficeExpenses
{
    /// <summary>
    /// Публичный класс пакета: расчёты по внутриофисным расходам отдела.
    /// Доступен в любом проекте, который подключил NuGet-пакет.
    /// </summary>
    public class ExpenseCalculator
    {
        /// <summary>
        /// Проверяет, укладывается ли новая покупка в предельную сумму вида расхода за месяц.
        /// </summary>
        /// <param name="monthLimit">Предельная сумма по виду расхода в месяц.</param>
        /// <param name="alreadySpent">Сколько уже потрачено по этому виду расхода в месяце.</param>
        /// <param name="newAmount">Сумма новой покупки.</param>
        /// <returns>true, если лимит не будет превышен.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Отрицательные суммы.</exception>
        public bool IsWithinLimit(decimal monthLimit, decimal alreadySpent, decimal newAmount)
        {
            MoneyValidator.CheckNotNegative(monthLimit, nameof(monthLimit));
            MoneyValidator.CheckNotNegative(alreadySpent, nameof(alreadySpent));
            MoneyValidator.CheckNotNegative(newAmount, nameof(newAmount));
            return alreadySpent + newAmount <= monthLimit;
        }

        /// <summary>
        /// Рассчитывает остаток норматива отдела на конец периода с учётом переноса:
        /// неиспользованные в месяце деньги переходят на следующие месяцы.
        /// </summary>
        /// <param name="monthNorms">Нормативы отдела по месяцам (по порядку).</param>
        /// <param name="monthSpent">Фактические расходы отдела по тем же месяцам.</param>
        /// <returns>Остаток (может быть отрицательным при перерасходе).</returns>
        public decimal CalculateBalance(IList<decimal> monthNorms, IList<decimal> monthSpent)
        {
            if (monthNorms == null) throw new ArgumentNullException(nameof(monthNorms));
            if (monthSpent == null) throw new ArgumentNullException(nameof(monthSpent));
            if (monthNorms.Count != monthSpent.Count)
            {
                throw new ArgumentException("Количество месяцев в нормативах и расходах должно совпадать.");
            }

            decimal balance = 0m;
            for (int i = 0; i < monthNorms.Count; i++)
            {
                balance = CarryOver.Next(balance, monthNorms[i], monthSpent[i]);
            }
            return balance;
        }

        /// <summary>
        /// Возвращает итоговую сумму расходов (например, по сотруднику за месяц).
        /// </summary>
        public decimal Total(IEnumerable<decimal> amounts)
        {
            return amounts?.Sum() ?? 0m;
        }
    }

    /// <summary>
    /// Внутренний (internal) класс: виден только внутри сборки пакета.
    /// Подключивший пакет проект обратиться к нему не сможет — ошибка компиляции CS0122.
    /// </summary>
    internal static class CarryOver
    {
        /// <summary>Остаток после очередного месяца: прошлый остаток + норматив - расходы.</summary>
        internal static decimal Next(decimal previousBalance, decimal monthNorm, decimal spent)
        {
            return previousBalance + monthNorm - spent;
        }
    }

    /// <summary>
    /// Внутренний класс проверки денежных сумм.
    /// </summary>
    internal static class MoneyValidator
    {
        internal static void CheckNotNegative(decimal value, string parameterName)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(parameterName, "Сумма не может быть отрицательной.");
            }
        }
    }
}
