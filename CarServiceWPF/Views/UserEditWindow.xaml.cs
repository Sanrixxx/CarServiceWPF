using CarServiceWPF.Models;
using System.Windows;
using System.Windows.Controls;

namespace CarServiceWPF.Views
{
    public partial class UserEditWindow : Window
    {
        public User User { get; private set; }

        public UserEditWindow()
        {
            InitializeComponent();
            User = new User();
            cmbRole.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            // Сохраняем данные в отдельные поля ФИО
            User.LastName = txtLastName.Text.Trim();
            User.FirstName = txtFirstName.Text.Trim();
            User.MiddleName = txtMiddleName.Text.Trim();
            User.Phone = txtPhone.Text.Trim();
            User.Email = txtEmail.Text.Trim();
            User.Username = txtUsername.Text.Trim();
            User.Password = txtPassword.Password;
            User.Role = (cmbRole.SelectedItem as ComboBoxItem)?.Content.ToString();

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
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowError("Введите фамилию");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                ShowError("Введите имя");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                ShowError("Введите email");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowError("Введите логин");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                ShowError("Введите пароль");
                return false;
            }

            if (cmbRole.SelectedItem == null)
            {
                ShowError("Выберите роль");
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