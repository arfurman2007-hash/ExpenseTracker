// Каркас модульной структуры ИС учёта внутриофисных расходов (нисходящая разработка).
// Модули нижнего уровня пока заменены простыми имитаторами (заглушками),
// которые сообщают о своём вызове и возвращают «таблицу вход-отклик».
using System;
using System.Collections.Generic;

namespace OfficeExpenses.Modules
{
    /// <summary>Роль пользователя ИС.</summary>
    public enum UserRole { None, Employee, Accountant, ChiefAccountant, Administrator }

    /// <summary>Документ о расходе (данные, передаваемые между модулями).</summary>
    public class ExpenseDocument
    {
        public int EmployeeId;
        public int DepartmentId;
        public int ExpenseTypeId;
        public DateTime Date;
        public decimal Amount;
        public string ReceiptNumber;
    }

    /// <summary>Модуль данных ИС (общая область данных). Заглушка: данные в памяти.</summary>
    public static class ExpenseData
    {
        public static readonly Dictionary<int, decimal> TypeLimits = new Dictionary<int, decimal> { { 1, 5000m }, { 3, 10000m } };
        public static readonly Dictionary<int, decimal> SpentByType = new Dictionary<int, decimal> { { 1, 3200m }, { 3, 2400m } };
        public static readonly List<ExpenseDocument> Documents = new List<ExpenseDocument>();
    }

    /// <summary>Модуль авторизации (заглушка).</summary>
    public static class AuthModule
    {
        public static bool SignIn(string login, string password, out UserRole role)
        {
            Console.WriteLine("  [AuthModule.SignIn] вызов: login=" + login);
            role = login == "petrov@technooffice.ru" ? UserRole.Accountant : UserRole.Employee;
            return password.Length >= 6;            // признак авторизации (управляющий флаг)
        }
    }

    /// <summary>Модуль ведения справочников (заглушка).</summary>
    public static class ReferenceModule
    {
        public static void Open(UserRole role)
        {
            Console.WriteLine("  [ReferenceModule.Open] вызов: роль=" + role + " (заглушка)");
        }
    }

    /// <summary>Проверка лимита вида расхода (реализован).</summary>
    public static class CheckLimit
    {
        public static bool IsWithinLimit(int expenseTypeId, decimal amount, int month)
        {
            decimal limit = ExpenseData.TypeLimits[expenseTypeId];
            decimal spent = ExpenseData.SpentByType[expenseTypeId];
            bool ok = spent + amount <= limit;
            Console.WriteLine("  [CheckLimit] лимит " + limit + ", потрачено " + spent + ", сумма " + amount + " -> " + ok);
            return ok;
        }
    }

    /// <summary>Расчёт переноса остатка (заглушка с таблицей вход-отклик).</summary>
    public static class CalcCarryOver
    {
        public static decimal GetCarriedBalance(int departmentId, int month)
        {
            Console.WriteLine("  [CalcCarryOver] заглушка: отдел " + departmentId + ", месяц " + month + " -> 5000");
            return 5000m;
        }
    }

    /// <summary>Проверка остатка норматива отдела (заглушка).</summary>
    public static class CheckNormBalance
    {
        public static bool IsEnough(int departmentId, int month, decimal amount)
        {
            Console.WriteLine("  [CheckNormBalance] заглушка: отдел " + departmentId + ", сумма " + amount + " -> true");
            return true;
        }
    }

    /// <summary>Модуль регистрации расходов (реализован, вызывает модули нижнего уровня).</summary>
    public static class ExpenseModule
    {
        public static bool Register(ExpenseDocument doc)
        {
            Console.WriteLine("  [ExpenseModule.Register] документ: чек " + doc.ReceiptNumber + ", сумма " + doc.Amount);
            bool withinLimit = CheckLimit.IsWithinLimit(doc.ExpenseTypeId, doc.Amount, doc.Date.Month);
            bool normEnough = CheckNormBalance.IsEnough(doc.DepartmentId, doc.Date.Month, doc.Amount);
            bool accepted = withinLimit && normEnough;   // флаг «Документ принят»
            if (accepted)
            {
                ExpenseData.Documents.Add(doc);
                ExpenseData.SpentByType[doc.ExpenseTypeId] += doc.Amount;
            }
            return accepted;
        }
    }

    /// <summary>Модуль нормативов (заглушка, вызывает расчёт переноса).</summary>
    public static class NormModule
    {
        public static void SetNorm(int departmentId, int month, decimal sum)
        {
            decimal carried = CalcCarryOver.GetCarriedBalance(departmentId, month);
            Console.WriteLine("  [NormModule.SetNorm] норматив " + sum + " + перенос " + carried + " = " + (sum + carried));
        }
    }

    /// <summary>Модуль отчётов (заглушка).</summary>
    public static class ReportModule
    {
        public static string Build(int departmentId, int month)
        {
            Console.WriteLine("  [ReportModule.Build] заглушка: отчёт по отделу " + departmentId + " за месяц " + month);
            return "Отчёт (заглушка)";
        }
    }

    /// <summary>Головной модуль: общее управление поведением подсистемы.</summary>
    public static class MainModule
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("MainModule: запуск");
            UserRole role;
            if (!AuthModule.SignIn("petrov@technooffice.ru", "Buh2027!", out role))
            {
                Console.WriteLine("MainModule: авторизация не пройдена, завершение");
                return;
            }
            Console.WriteLine("MainModule: авторизация пройдена, роль " + role);
            ReferenceModule.Open(role);
            ExpenseDocument doc = new ExpenseDocument { EmployeeId = 2, DepartmentId = 1, ExpenseTypeId = 1, Date = new DateTime(2027, 1, 12), Amount = 1500m, ReceiptNumber = "ЧК-000154" };
            Console.WriteLine("MainModule: документ принят = " + ExpenseModule.Register(doc));
            doc = new ExpenseDocument { EmployeeId = 2, DepartmentId = 1, ExpenseTypeId = 1, Date = new DateTime(2027, 1, 20), Amount = 2500m, ReceiptNumber = "ЧК-000201" };
            Console.WriteLine("MainModule: документ принят = " + ExpenseModule.Register(doc));
            NormModule.SetNorm(1, 2, 8000m);
            Console.WriteLine("MainModule: " + ReportModule.Build(1, 1));
        }
    }
}
