using System.Windows;
using CarServiceWPF.Models;
using CarServiceWPF.Views;

namespace CarServiceWPF.Views
{
    public partial class WorkerDashboard : Window
    {
        public WorkerDashboard(User user)
        {
            InitializeComponent();
            txtWorkerName.Text = user.FullName ?? user.Username;
        }

        // ОБРАБОТЧИК ВЫХОДА
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Открываем окно входа
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                // Закрываем текущее окно
                this.Close();
            }
        }
    }
}