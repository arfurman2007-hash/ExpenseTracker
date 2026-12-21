# FurmanAO.OfficeExpenses

Учебный NuGet-пакет (ИСРПО, лабораторная работа № 5).

* `ExpenseCalculator.IsWithinLimit` — проверка предельной суммы вида расхода за месяц;
* `ExpenseCalculator.CalculateBalance` — остаток норматива отдела с переносом неиспользованных средств;
* `ExpenseCalculator.Total` — итоговая сумма расходов.

Классы `CarryOver` и `MoneyValidator` объявлены как `internal` и снаружи пакета недоступны.
