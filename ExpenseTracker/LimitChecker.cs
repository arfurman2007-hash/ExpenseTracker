namespace ExpenseTracker
{
    /// <summary>Проверка предельной суммы вида расхода за месяц.</summary>
    public static class LimitChecker
    {
        public static bool IsWithinLimit(decimal monthLimit, decimal alreadySpent, decimal newAmount)
        {
            return alreadySpent + newAmount <= monthLimit;
        }
    }
}
