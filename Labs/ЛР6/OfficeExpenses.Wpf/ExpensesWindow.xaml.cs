using System.Linq;
using System.Windows;
using OfficeExpenses.Wpf.Model;

namespace OfficeExpenses.Wpf
{
    /// <summary>Рабочее окно: список документов о расходах (сотрудник видит только свои).</summary>
    public partial class ExpensesWindow : Window
    {
        private readonly Пользователь currentUser;

        public ExpensesWindow(Пользователь user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            GreetingText.Text = "Здравствуйте, " + currentUser.Имя + " " + currentUser.Фамилия + " (" + currentUser.Роль + ")";
            using (OfficeExpensesContext context = new OfficeExpensesContext())
            {
                IQueryable<Расход> query = context.Расходы;
                bool isEmployee = currentUser.Роль == "Сотрудник";
                if (isEmployee)
                {
                    query = query.Where(r => r.КодСотрудника == currentUser.КодСотрудника);
                }
                ExpensesGrid.ItemsSource = query
                    .OrderBy(r => r.ДатаРасхода)
                    .Select(r => new
                    {
                        Дата = r.ДатаРасхода,
                        Отдел = r.Отдел.Название,
                        ВидРасхода = r.ВидРасхода.Название,
                        Сумма = r.Сумма,
                        Чек = r.НомерЧека
                    })
                    .ToList();
            }
        }
    }
}
