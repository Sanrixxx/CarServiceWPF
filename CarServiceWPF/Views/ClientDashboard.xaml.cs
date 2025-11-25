using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CarServiceWPF.Database;
using CarServiceWPF.Models;
using CarServiceWPF.Views;

namespace CarServiceWPF.Views
{
    public partial class ClientDashboard : Window
    {
        private User currentUser;
        private DatabaseManager dbManager;

        public ClientDashboard(User user)
        {
            InitializeComponent();
            currentUser = user;
            dbManager = new DatabaseManager();

            // Подключаем обработчики событий
            btnCreateAppointment.Click += BtnCreateAppointment_Click;
            btnShowAppointments.Click += BtnShowAppointments_Click;
            btnShowServices.Click += BtnShowServices_Click;
            btnRefreshAppointments.Click += BtnRefreshAppointments_Click;
            btnNewAppointment.Click += BtnCreateAppointment_Click;
            btnCreateFirstAppointment.Click += BtnCreateAppointment_Click;
            btnLogout.Click += BtnLogout_Click;

            LoadUserData();
            LoadAppointments();
            LoadServices();
            UpdateStatistics();
        }

        private void LoadUserData()
        {
            // Используем вычисляемое свойство FullName
            txtClientName.Text = currentUser.FullName ?? currentUser.Username;

            // Заполняем отдельные поля ФИО
            txtProfileLastName.Text = currentUser.LastName ?? "Не указано";
            txtProfileFirstName.Text = currentUser.FirstName ?? "Не указано";
            txtProfileMiddleName.Text = currentUser.MiddleName ?? "Не указано";
            txtProfilePhone.Text = currentUser.Phone ?? "Не указан";
            txtProfileEmail.Text = currentUser.Email ?? "Не указан";
            txtProfileUsername.Text = currentUser.Username;
        }

        private void LoadAppointments()
        {
            var appointments = dbManager.GetClientAppointments(currentUser.Id);
            txtAppointmentsCount.Text = $"Всего записей: {appointments.Count}";
            AppointmentsItemsControl.ItemsSource = appointments;

            var recentAppointments = appointments.Take(3).ToList();
            RecentAppointmentsItemsControl.ItemsSource = recentAppointments;

            NoAppointmentsBorder.Visibility = recentAppointments.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            NoAppointmentsListBorder.Visibility = appointments.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadServices()
        {
            var services = dbManager.GetServices();
            ServicesItemsControl.ItemsSource = services;
        }

        private void UpdateStatistics()
        {
            var appointments = dbManager.GetClientAppointments(currentUser.Id);

            txtTotalAppointments.Text = appointments.Count.ToString();
            txtCompletedAppointments.Text = appointments.Count(a => a.Status == "Выполнено").ToString();
            txtPendingAppointments.Text = appointments.Count(a => a.Status == "Запланирован").ToString();

            string statsText = $"• Всего записей: {appointments.Count}\n";
            statsText += $"• Выполнено: {appointments.Count(a => a.Status == "Выполнено")}\n";
            statsText += $"• Запланировано: {appointments.Count(a => a.Status == "Запланирован")}\n";
            statsText += $"• Отменено: {appointments.Count(a => a.Status == "Отменено")}\n";

            if (appointments.Count > 0)
            {
                var lastAppointment = appointments.OrderByDescending(a => a.AppointmentDate).First();
                statsText += $"\nПоследняя запись:\n{lastAppointment.ServiceName}\n{lastAppointment.FormattedDate}";
            }

            txtProfileStats.Text = statsText;
        }

        private void BtnCreateAppointment_Click(object sender, RoutedEventArgs e)
        {
            CreateAppointment();
        }

        private void BtnShowAppointments_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 1;
        }

        private void BtnShowServices_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 2;
        }

        private void BtnRefreshAppointments_Click(object sender, RoutedEventArgs e)
        {
            LoadAppointments();
            UpdateStatistics();
            MessageBox.Show("Список записей обновлен!", "Обновление",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnBookService_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                int serviceId = Convert.ToInt32(button.Tag);
                var services = dbManager.GetServices();
                var selectedService = services.FirstOrDefault(s => s.Id == serviceId);

                if (selectedService != null)
                {
                    CreateAppointment();
                }
            }
        }

        private void CreateAppointment()
        {
            var createWindow = new CreateAppointmentWindow(currentUser);
            bool? result = createWindow.ShowDialog();
            if (result == true)
            {
                LoadAppointments();
                UpdateStatistics();
                MessageBox.Show("Запись успешно создана!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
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