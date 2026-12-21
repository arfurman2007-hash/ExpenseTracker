using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Windows;
using OfficeExpenses.Wpf.Debugging;
using OfficeExpenses.Wpf.Model;
using OfficeExpenses.Wpf.Services;

namespace OfficeExpenses.Wpf
{
    /// <summary>Окно регистрации: сохраняет нового пользователя в таблицу Пользователь через модель данных EF.</summary>
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        /// <summary>Заполняет список секретных вопросов из таблицы СекретныйВопрос.</summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            using (OfficeExpensesContext context = new OfficeExpensesContext())
            {
                QuestionBox.ItemsSource = context.СекретныеВопросы.OrderBy(q => q.КодСекретногоВопроса).ToList();
                QuestionBox.DisplayMemberPath = "ТекстВопроса";
                QuestionBox.SelectedValuePath = "КодСекретногоВопроса";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            DebugPrint.PrintEntry("RegistrationWindow.SaveButton_Click");
            List<string> errors = RegistrationValidator.Validate(LastNameBox.Text, FirstNameBox.Text, EmailBox.Text,
                PasswordBox.Password, PasswordRepeatBox.Password, CodeWordBox.Text,
                QuestionBox.SelectedValue != null, AnswerBox.Text, AgreeBox.IsChecked == true);
            if (errors.Count > 0)
            {
                ErrorText.Text = string.Join("\n", errors);
                DebugPrint.PrintObject(errors.Count, "errors.Count");
                return;
            }

            using (OfficeExpensesContext context = new OfficeExpensesContext())
            {
                string email = EmailBox.Text.Trim();
                if (context.Пользователи.Any(u => u.ЭлектроннаяПочта == email))
                {
                    ErrorText.Text = "Пользователь с таким e-mail уже зарегистрирован.";
                    return;
                }

                Пользователь user = new Пользователь
                {
                    Фамилия = LastNameBox.Text.Trim(),
                    Имя = FirstNameBox.Text.Trim(),
                    ЭлектроннаяПочта = email,
                    Пароль = PasswordHasher.ComputeHash(PasswordBox.Password),
                    КодовоеСлово = CodeWordBox.Text.Trim(),
                    КодСекретногоВопроса = (int)QuestionBox.SelectedValue,
                    ОтветНаСекретныйВопрос = AnswerBox.Text.Trim(),
                    Роль = "Сотрудник"
                };
                context.Пользователи.Add(user);
                try
                {
                    context.SaveChanges();
                }
                catch (DbUpdateException ex)
                {
                    ErrorText.Text = "Не удалось сохранить пользователя: " + ex.GetBaseException().Message;
                    return;
                }
                DebugPrint.PrintObject(user.КодПользователя, "user.КодПользователя");
                MessageBox.Show("Пользователь " + user.Фамилия + " добавлен (код " + user.КодПользователя + ").",
                    "Регистрация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            DebugPrint.PrintExit("RegistrationWindow.SaveButton_Click");
            Close();
        }
    }
}
