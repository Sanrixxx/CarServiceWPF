using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CarServiceWPF.Database;
using CarServiceWPF.Models;

namespace CarServiceWPF.Views
{
    public partial class CreateAppointmentWindow : Window
    {
        private User currentUser;
        private DatabaseManager dbManager;
        private Service selectedService;

        public CreateAppointmentWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
            dbManager = new DatabaseManager();
            LoadServices();
            cmbTime.SelectedIndex = 0;
            dpDate.SelectedDate = DateTime.Today.AddDays(1);
        }

        private void LoadServices()
        {
            var services = dbManager.GetServices();
            cmbServices.ItemsSource = services;
            if (services.Count > 0)
                cmbServices.SelectedIndex = 0;
        }

        private void CmbServices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbServices.SelectedItem is Service service)
            {
                selectedService = service;
                serviceInfoBorder.Visibility = Visibility.Visible;
                txtServiceName.Text = $"{service.Icon} {service.Name}";
                txtServiceDescription.Text = service.Description;
                txtServicePrice.Text = $"💰 Стоимость: {service.Price:N0} ₽ | ⏱️ Длительность: {service.Duration} мин";
            }
        }

        private void BtnCreateAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (selectedService == null)
            {
                ShowError("❌ Выберите услугу");
                return;
            }

            if (dpDate.SelectedDate == null)
            {
                ShowError("❌ Выберите дату");
                return;
            }

            if (cmbTime.SelectedItem == null)
            {
                ShowError("❌ Выберите время");
                return;
            }

            string carModel = txtCarModel.Text.Trim();
            if (string.IsNullOrEmpty(carModel))
            {
                ShowError("❌ Введите марку автомобиля");
                return;
            }

            string carNumber = txtCarNumber.Text.Trim();
            if (string.IsNullOrEmpty(carNumber))
            {
                ShowError("❌ Введите госномер автомобиля");
                return;
            }

            DateTime selectedDate = dpDate.SelectedDate.Value;
            string time = (cmbTime.SelectedItem as ComboBoxItem).Content.ToString();
            DateTime appointmentDateTime = selectedDate.Add(TimeSpan.Parse(time));

            if (appointmentDateTime <= DateTime.Now)
            {
                ShowError("❌ Выберите дату и время в будущем");
                return;
            }

            bool success = dbManager.CreateAppointment(
                currentUser.Id,
                selectedService.Id,
                appointmentDateTime,
                carModel,
                carNumber,
                txtNotes.Text.Trim()
            );

            if (success)
            {
                MessageBox.Show($"✅ Вы успешно записаны на {appointmentDateTime:dd.MM.yyyy HH:mm}!\n\nУслуга: {selectedService.Name}\nАвтомобиль: {carModel} ({carNumber})",
                              "Запись создана", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                ShowError("❌ Ошибка при создании записи");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }
    }
}