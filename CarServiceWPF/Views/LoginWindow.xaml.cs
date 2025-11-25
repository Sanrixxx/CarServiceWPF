using System.Windows;
using CarServiceWPF.Database;
using CarServiceWPF.Models;
using CarServiceWPF.Views;

namespace CarServiceWPF.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("⚠️ Пожалуйста, заполните все поля");
                return;
            }

            var dbManager = new DatabaseManager();
            User user = dbManager.AuthenticateUser(username, password);

            if (user != null)
            {
                OpenDashboard(user);
            }
            else
            {
                ShowError("❌ Неверное имя пользователя или пароль");
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно регистрации
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            registerWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            bool? result = registerWindow.ShowDialog();

            // Если регистрация успешна, можно показать сообщение
            if (result == true)
            {
                ShowSuccess("✅ Регистрация успешна! Теперь войдите в систему.");
            }
        }

        private void OpenDashboard(User user)
        {
            Window dashboard;
            if (user.Role == "Admin")
                dashboard = new AdminDashboard(user);
            else if (user.Role == "Worker")
                dashboard = new WorkerDashboard(user);
            else
                dashboard = new ClientDashboard(user);

            // Показываем новое окно и закрываем текущее
            dashboard.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Foreground = System.Windows.Media.Brushes.Red;
            txtError.Visibility = Visibility.Visible;
        }

        private void ShowSuccess(string message)
        {
            txtError.Text = message;
            txtError.Foreground = System.Windows.Media.Brushes.Green;
            txtError.Visibility = Visibility.Visible;
        }
    }
}