using System;
using System.Diagnostics;

namespace OfficeExpenses.Wpf.Debugging
{
    /// <summary>
    /// Отладочный класс (лекция «Отладочные классы»): методы с атрибутом Conditional("DEBUG")
    /// компилируются и вызываются только в конфигурации Debug; в Release их вызовы исчезают.
    /// Вывод идёт в окно «Вывод» (Output) Visual Studio.
    /// </summary>
    public static class DebugPrint
    {
        [Conditional("DEBUG")]
        public static void PrintEntry(string name)
        {
            Debug.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + " Начал работать метод " + name);
        }

        [Conditional("DEBUG")]
        public static void PrintExit(string name)
        {
            Debug.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + " Закончил работать метод " + name);
        }

        [Conditional("DEBUG")]
        public static void PrintObject(object obj, string name)
        {
            Debug.WriteLine(string.Format("Объект {0}: {1}", name, obj ?? "null"));
        }
    }
}
