using System.Windows;

namespace ExpenseTracker
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ExpensesButton_Click(object sender, RoutedEventArgs e)
        {
            new ExpensesWindow().Show();
            Close();
        }
    }
}
