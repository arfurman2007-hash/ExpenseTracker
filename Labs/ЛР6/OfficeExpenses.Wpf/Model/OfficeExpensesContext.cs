using System.Data.Entity;

namespace OfficeExpenses.Wpf.Model
{
    /// <summary>
    /// Модель данных (контекст Entity Framework 6) поверх существующей базы OfficeExpenses.
    /// Имя строки подключения берётся из App.config.
    /// </summary>
    public class OfficeExpensesContext : DbContext
    {
        public OfficeExpensesContext() : base("name=OfficeExpensesContext")
        {
            // База уже создана SQL-скриптом, поэтому EF не должен её пересоздавать
            Database.SetInitializer<OfficeExpensesContext>(null);
        }

        public DbSet<Пользователь> Пользователи { get; set; }
        public DbSet<СекретныйВопрос> СекретныеВопросы { get; set; }
        public DbSet<Отдел> Отделы { get; set; }
        public DbSet<ВидРасхода> ВидыРасходов { get; set; }
        public DbSet<Расход> Расходы { get; set; }
    }
}
