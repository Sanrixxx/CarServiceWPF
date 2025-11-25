using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using CarServiceWPF.Database;

namespace CarServiceWPF.Views
{
    public partial class RegisterWindow : Window
    {
        private DatabaseManager dbManager;

        public RegisterWindow()
        {
            InitializeComponent();
            dbManager = new DatabaseManager();

            // Добавляем обработчики для placeholder эффекта
            InitializePlaceholders();

            // Устанавливаем фокус на первое поле
            Loaded += (s, e) => txtLastName.Focus();
        }

        private void InitializePlaceholders()
        {
            // Для TextBox
            SetupTextBoxPlaceholder(txtLastName);
            SetupTextBoxPlaceholder(txtFirstName);
            SetupTextBoxPlaceholder(txtMiddleName);
            SetupTextBoxPlaceholder(txtPhone);
            SetupTextBoxPlaceholder(txtEmail);
            SetupTextBoxPlaceholder(txtUsername);
        }

        private void SetupTextBoxPlaceholder(TextBox textBox)
        {
            if (textBox.Tag != null)
            {
                // Устанавливаем текст placeholder при загрузке
                if (string.IsNullOrEmpty(textBox.Text))
                {
                    textBox.Text = textBox.Tag.ToString();
                    textBox.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x64, 0x74, 0x8B)); // #64748B
                }

                // Обработчик получения фокуса
                textBox.GotFocus += (s, e) =>
                {
                    if (textBox.Text == textBox.Tag.ToString())
                    {
                        textBox.Text = "";
                        textBox.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black);
                    }
                };

                // Обработчик потери фокуса
                textBox.LostFocus += (s, e) =>
                {
                    if (string.IsNullOrEmpty(textBox.Text))
                    {
                        textBox.Text = textBox.Tag.ToString();
                        textBox.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x64, 0x74, 0x8B));
                    }
                };
            }
        }

        private bool IsPlaceholderText(TextBox textBox)
        {
            return textBox.Tag != null && textBox.Text == textBox.Tag.ToString();
        }

        private string GetTextBoxValue(TextBox textBox)
        {
            return IsPlaceholderText(textBox) ? "" : textBox.Text.Trim();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            string lastName = GetTextBoxValue(txtLastName);
            string firstName = GetTextBoxValue(txtFirstName);
            string middleName = GetTextBoxValue(txtMiddleName);
            string phone = GetTextBoxValue(txtPhone);
            string email = GetTextBoxValue(txtEmail);
            string username = GetTextBoxValue(txtUsername);
            string password = txtPassword.Password;

            bool success = dbManager.RegisterUser(lastName, firstName, middleName, phone, email, username, password);

            if (success)
            {
                this.DialogResult = true;
                this.Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private bool ValidateInput()
        {
            // Сбрасываем ошибку
            txtError.Visibility = Visibility.Collapsed;

            // Проверка фамилии
            string lastName = GetTextBoxValue(txtLastName);
            if (string.IsNullOrWhiteSpace(lastName))
            {
                ShowError("Введите фамилию");
                txtLastName.Focus();
                return false;
            }

            if (lastName.Length < 2)
            {
                ShowError("Фамилия должна содержать минимум 2 символа");
                txtLastName.Focus();
                return false;
            }

            // Проверка имени
            string firstName = GetTextBoxValue(txtFirstName);
            if (string.IsNullOrWhiteSpace(firstName))
            {
                ShowError("Введите имя");
                txtFirstName.Focus();
                return false;
            }

            if (firstName.Length < 2)
            {
                ShowError("Имя должно содержать минимум 2 символа");
                txtFirstName.Focus();
                return false;
            }

            // Проверка телефона
            string phone = GetTextBoxValue(txtPhone);
            if (string.IsNullOrWhiteSpace(phone))
            {
                ShowError("Введите телефон");
                txtPhone.Focus();
                return false;
            }

            // Простая валидация телефона
            string phonePattern = @"^[\+]?[7|8]?[0-9\s\(\)\-]{10,15}$";
            string cleanPhone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            if (!Regex.IsMatch(cleanPhone, phonePattern))
            {
                ShowError("Введите корректный номер телефона");
                txtPhone.Focus();
                return false;
            }

            // Проверка email
            string email = GetTextBoxValue(txtEmail);
            if (string.IsNullOrWhiteSpace(email))
            {
                ShowError("Введите email");
                txtEmail.Focus();
                return false;
            }

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                ShowError("Введите корректный email адрес");
                txtEmail.Focus();
                return false;
            }

            // Проверка логина
            string username = GetTextBoxValue(txtUsername);
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Введите логин");
                txtUsername.Focus();
                return false;
            }

            if (username.Length < 3)
            {
                ShowError("Логин должен содержать минимум 3 символа");
                txtUsername.Focus();
                return false;
            }

            // Проверка пароля
            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                ShowError("Введите пароль");
                txtPassword.Focus();
                return false;
            }

            if (txtPassword.Password.Length < 6)
            {
                ShowError("Пароль должен содержать минимум 6 символов");
                txtPassword.Focus();
                return false;
            }

            // Проверка подтверждения пароля
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Password))
            {
                ShowError("Подтвердите пароль");
                txtConfirmPassword.Focus();
                return false;
            }

            if (txtPassword.Password != txtConfirmPassword.Password)
            {
                ShowError("Пароли не совпадают");
                txtConfirmPassword.Focus();
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }
    }
}