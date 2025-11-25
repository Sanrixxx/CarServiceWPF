using CarServiceWPF.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CarServiceWPF.Views
{
    public partial class ServiceEditWindow : Window
    {
        public Service Service { get; private set; }
        public bool IsEditMode { get; private set; }

        public ServiceEditWindow(Service service = null)
        {
            InitializeComponent();

            if (service != null)
            {
                // Режим редактирования
                Service = service;
                IsEditMode = true;
                WindowTitle = "Редактирование услуги";
                LoadServiceData();
            }
            else
            {
                // Режим добавления
                Service = new Service();
                IsEditMode = false;
                WindowTitle = "Добавление услуги";
            }

            // Устанавливаем заголовок окна
            this.Title = WindowTitle;
            cmbCategory.SelectedIndex = 0;
            cmbIcon.SelectedIndex = 0;
        }

        public string WindowTitle { get; private set; }

        private void LoadServiceData()
        {
            txtName.Text = Service.Name;
            txtDescription.Text = Service.Description;
            txtPrice.Text = Service.Price.ToString();
            txtDuration.Text = Service.Duration.ToString();

            // Устанавливаем категорию
            foreach (ComboBoxItem item in cmbCategory.Items)
            {
                if (item.Content.ToString() == Service.Category)
                {
                    cmbCategory.SelectedItem = item;
                    break;
                }
            }

            // Устанавливаем иконку
            foreach (ComboBoxItem item in cmbIcon.Items)
            {
                if (item.Content.ToString() == Service.Icon)
                {
                    cmbIcon.SelectedItem = item;
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            // Сохраняем данные
            Service.Name = txtName.Text.Trim();
            Service.Description = txtDescription.Text.Trim();
            Service.Price = decimal.Parse(txtPrice.Text);
            Service.Duration = int.Parse(txtDuration.Text);
            Service.Category = (cmbCategory.SelectedItem as ComboBoxItem)?.Content.ToString();
            Service.Icon = (cmbIcon.SelectedItem as ComboBoxItem)?.Content.ToString();

            this.DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowError("Введите название услуги");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                ShowError("Введите корректную цену");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDuration.Text) || !int.TryParse(txtDuration.Text, out int duration) || duration <= 0)
            {
                ShowError("Введите корректную длительность");
                return false;
            }

            if (cmbCategory.SelectedItem == null)
            {
                ShowError("Выберите категорию");
                return false;
            }

            txtError.Visibility = Visibility.Collapsed;
            return true;
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }
    }
}