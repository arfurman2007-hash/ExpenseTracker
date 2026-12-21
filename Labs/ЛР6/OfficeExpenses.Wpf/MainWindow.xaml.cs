using System;
using System.Data.Entity.Core;
using System.Linq;
using System.Windows;
using OfficeExpenses.Wpf.Debugging;
using OfficeExpenses.Wpf.Model;
using OfficeExpenses.Wpf.Services;

namespace OfficeExpenses.Wpf
{
    /// <summary>Окно авторизации пользователя.</summary>
    public partial class MainWindow : Window
    {
        private const int MaxAttempts = 3;
        private int failedAttempts = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>Проверяет логин и пароль по таблице Пользователь и открывает рабочее окно.</summary>
        private void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            DebugPrint.PrintEntry("MainWindow.SignInButton_Click");
            ErrorText.Text = string.Empty;
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (login.Length == 0 || password.Length == 0)
            {
                ErrorText.Text = "Введите e-mail и пароль.";
                DebugPrint.PrintExit("MainWindow.SignInButton_Click");
                return;
            }

            try
            {
                string passwordHash = PasswordHasher.ComputeHash(password);
                DebugPrint.PrintObject(passwordHash, "passwordHash");
                using (OfficeExpensesContext context = new OfficeExpensesContext())
                {
                    Пользователь user = context.Пользователи
                        .FirstOrDefault(u => u.ЭлектроннаяПочта == login && u.Пароль == passwordHash);
                    if (user == null)
                    {
                        failedAttempts++;
                        ErrorText.Text = "Неверный e-mail или пароль. Осталось попыток: " + (MaxAttempts - failedAttempts);
                        if (failedAttempts >= MaxAttempts)
                        {
                            SignInButton.IsEnabled = false;
                            ErrorText.Text = "Превышено число попыток входа. Обратитесь к администратору.";
                        }
                    }
                    else
                    {
                        DebugPrint.PrintObject(user.Роль, "user.Роль");
                        ExpensesWindow expensesWindow = new ExpensesWindow(user);
                        expensesWindow.Show();
                        Close();
                    }
                }
            }
            catch (EntityException ex)
            {
                // Нет связи с SQL Server: сообщение пользователю, подробности — в окно «Вывод»
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                MessageBox.Show("Нет подключения к базе данных. Проверьте строку подключения в App.config.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            DebugPrint.PrintExit("MainWindow.SignInButton_Click");
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationWindow = new RegistrationWindow();
            registrationWindow.Owner = this;
            registrationWindow.ShowDialog();
        }
    }
}
