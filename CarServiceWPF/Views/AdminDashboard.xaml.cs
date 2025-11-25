using System.Windows;
using System.Windows.Controls;
using CarServiceWPF.Models;
using CarServiceWPF.Database;
using System.Linq;
using CarServiceWPF.Views;

namespace CarServiceWPF.Views
{
    public partial class AdminDashboard : Window
    {
        private User currentUser;
        private DatabaseManager databaseManager;

        public AdminDashboard(User user)
        {
            InitializeComponent();
            currentUser = user;
            databaseManager = new DatabaseManager();
            txtAdminName.Text = user.FullName ?? user.Username;

            LoadStatistics();
            LoadServices();
            LoadUsers();
            LoadAppointments();
        }

        private void LoadStatistics()
        {
            var users = databaseManager.GetAllUsers();
            var services = databaseManager.GetServices();
            var appointments = databaseManager.GetAllAppointments();

            txtUsersCount.Text = users.Count.ToString();
            txtServicesCount.Text = services.Count.ToString();
            txtAppointmentsCount.Text = appointments.Count.ToString();
        }

        private void LoadServices()
        {
            var services = databaseManager.GetServices();
            dgServices.ItemsSource = services;
        }

        private void LoadUsers()
        {
            var users = databaseManager.GetAllUsers();
            dgUsers.ItemsSource = users;
        }

        private void LoadAppointments()
        {
            var appointments = databaseManager.GetAllAppointments();
            dgAppointments.ItemsSource = appointments;
        }

        // ОБРАБОТЧИКИ ДЛЯ УСЛУГ
        private void BtnAddService_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new ServiceEditWindow();
            bool? result = editWindow.ShowDialog();
            if (result == true)
            {
                bool success = databaseManager.AddService(editWindow.Service);
                if (success)
                {
                    MessageBox.Show("Услуга успешно добавлена!", "Успех");
                    LoadServices();
                    LoadStatistics();
                }
            }
        }

        private void BtnEditService_Click(object sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is Service selectedService)
            {
                var editWindow = new ServiceEditWindow(selectedService);
                bool? result = editWindow.ShowDialog();
                if (result == true)
                {
                    bool success = databaseManager.UpdateService(editWindow.Service);
                    if (success)
                    {
                        MessageBox.Show("Услуга успешно обновлена!", "Успех");
                        LoadServices();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите услугу для редактирования", "Внимание");
            }
        }

        private void BtnDeleteService_Click(object sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is Service selectedService)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить услугу \"{selectedService.Name}\"?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    bool success = databaseManager.DeleteService(selectedService.Id);
                    if (success)
                    {
                        MessageBox.Show("Услуга успешно удалена!", "Успех");
                        LoadServices();
                        LoadStatistics();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите услугу для удаления", "Внимание");
            }
        }

        private void BtnRefreshServices_Click(object sender, RoutedEventArgs e)
        {
            LoadServices();
        }

        // ОБРАБОТЧИКИ ДЛЯ ПОЛЬЗОВАТЕЛЕЙ
        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new UserEditWindow();
            bool? result = editWindow.ShowDialog();
            if (result == true)
            {
                bool success = databaseManager.AddUser(editWindow.User);
                if (success)
                {
                    MessageBox.Show("Пользователь успешно добавлен!", "Успех");
                    LoadUsers();
                    LoadStatistics();
                }
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                // Не даем удалить самого себя
                if (selectedUser.Id == currentUser.Id)
                {
                    MessageBox.Show("Нельзя удалить самого себя!", "Ошибка");
                    return;
                }

                var result = MessageBox.Show($"Вы уверены, что хотите удалить пользователя \"{selectedUser.Username}\"?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    bool success = databaseManager.DeleteUser(selectedUser.Id);
                    if (success)
                    {
                        MessageBox.Show("Пользователь успешно удален!", "Успех");
                        LoadUsers();
                        LoadStatistics();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления", "Внимание");
            }
        }

        private void BtnForceUpdate_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Это действие пересоздаст всю базу данных. Продолжить?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                databaseManager.ForceDatabaseUpdate();
                LoadStatistics();
                LoadServices();
                LoadUsers();
                LoadAppointments();
            }
        }
        private void BtnRefreshUsers_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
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