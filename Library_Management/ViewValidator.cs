using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;
using Utils;

namespace View
{
    public static class ViewValidator
    {
        public static bool ValidateInput(TextBox input, TextBlock errorBlock, Func<string, string> validator)
        {
            try
            {
                string result = validator(input.Text.Trim());
                errorBlock.Text = "";
                errorBlock.Visibility = Visibility.Collapsed;
                input.BorderBrush = new SolidColorBrush(Color.FromRgb(224, 224, 224));
                input.BorderThickness = new Thickness(1);
                return true;
            }
            catch (Exception ex)
            {
                errorBlock.Text = ex.Message;
                errorBlock.Visibility = Visibility.Visible;
                input.BorderBrush = Brushes.Red;
                input.BorderThickness = new Thickness(1.5);
                return false;
            }
        }

        public static bool ValidateInput(PasswordBox input, TextBlock errorBlock, Func<string, string> validator)
        {
            try
            {
                string result = validator(input.Password);
                errorBlock.Text = "";
                errorBlock.Visibility = Visibility.Collapsed;
                input.BorderBrush = new SolidColorBrush(Color.FromRgb(224, 224, 224));
                input.BorderThickness = new Thickness(1);
                return true;
            }
            catch (Exception ex)
            {
                errorBlock.Text = ex.Message;
                errorBlock.Visibility = Visibility.Visible;
                input.BorderBrush = Brushes.Red;
                input.BorderThickness = new Thickness(1.5);
                return false;
            }
        }

        public static void UniversalInputChanged(object sender, RoutedEventArgs e)
        {
            TextBlock errorBlock = null;

            if (sender is TextBox textBox && textBox.Tag is TextBlock tbError)
            {
                errorBlock = tbError;
                switch (textBox.Name)
                {
                    case "txtEmail":
                        ValidateInput(textBox, errorBlock, Validator.ValidateEmail);
                        break;
                    case "txtFullName":
                        ValidateInput(textBox, errorBlock, val => Validator.ValidateRequired(val, "Full Name"));
                        break;
                    case "txtPhone":
                        ValidateInput(textBox, errorBlock, Validator.ValidatePhoneNumber);
                        break;
                }
            }
            else if (sender is PasswordBox passwordBox && passwordBox.Tag is TextBlock pbError)
            {
                errorBlock = pbError;
                switch (passwordBox.Name)
                {
                    case "PasswordBox":
                        ValidateInput(passwordBox, errorBlock, Validator.ValidatePassword);
                        break;
                    case "ConfirmPasswordBox":
                        ValidateInput(passwordBox, errorBlock, val => Validator.ValidateRequired(val, "Confirm Password"));
                        break;
                }
            }
        }
    }
}
