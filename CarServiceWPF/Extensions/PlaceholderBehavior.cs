using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CarServiceWPF.Extensions
{
    public static class PlaceholderBehavior
    {
        public static readonly DependencyProperty PlaceholderTextProperty =
            DependencyProperty.RegisterAttached(
                "PlaceholderText",
                typeof(string),
                typeof(PlaceholderBehavior),
                new PropertyMetadata(string.Empty, OnPlaceholderTextChanged));

        public static void SetPlaceholderText(TextBox textBox, string value)
        {
            textBox.SetValue(PlaceholderTextProperty, value);
        }

        public static string GetPlaceholderText(TextBox textBox)
        {
            return (string)textBox.GetValue(PlaceholderTextProperty);
        }

        private static void OnPlaceholderTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                if (e.NewValue != null)
                {
                    string placeholder = e.NewValue.ToString();

                    // Устанавливаем placeholder текст
                    if (string.IsNullOrEmpty(textBox.Text))
                    {
                        textBox.Text = placeholder;
                        textBox.Foreground = Brushes.Gray;
                    }

                    textBox.GotFocus += (s, args) =>
                    {
                        if (textBox.Text == placeholder)
                        {
                            textBox.Text = string.Empty;
                            textBox.Foreground = Brushes.Black;
                        }
                    };

                    textBox.LostFocus += (s, args) =>
                    {
                        if (string.IsNullOrEmpty(textBox.Text))
                        {
                            textBox.Text = placeholder;
                            textBox.Foreground = Brushes.Gray;
                        }
                    };
                }
            }
        }
    }
}