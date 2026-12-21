using System;
using FurmanAO.OfficeExpenses;

namespace OfficeExpenses.Demo
{
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ExpenseCalculator calculator = new ExpenseCalculator();

            // Вид расхода «Канцелярские товары»: лимит 5000 руб. в месяц, уже потрачено 3200 руб.
            Console.WriteLine("Покупка на 1500 руб. в пределах лимита: " + calculator.IsWithinLimit(5000m, 3200m, 1500m));
            Console.WriteLine("Покупка на 2500 руб. в пределах лимита: " + calculator.IsWithinLimit(5000m, 3200m, 2500m));

            // Норматив отдела: январь 20000, февраль 20000, март 22000; расходы: 15000, 18500, 25000
            decimal balance = calculator.CalculateBalance(
                new decimal[] { 20000m, 20000m, 22000m },
                new decimal[] { 15000m, 18500m, 25000m });
            Console.WriteLine("Остаток норматива с переносом на конец марта: " + balance + " руб.");

            Console.WriteLine("Итого расходов сотрудника: " + calculator.Total(new decimal[] { 350m, 1200m, 640m }) + " руб.");

            // Строка ниже не скомпилируется: класс CarryOver объявлен как internal
            // decimal next = CarryOver.Next(0m, 20000m, 15000m);   // ошибка CS0122
        }
    }
}
