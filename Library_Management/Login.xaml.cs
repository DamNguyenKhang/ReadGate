using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Core;
using Microsoft.Extensions.DependencyInjection;
using Service;
using Utils;

namespace View
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        private readonly AuthenticationService _authenticationService;
        private readonly IServiceProvider _serviceProvider;
        private readonly UserService _userService;

        public Login(AuthenticationService authenticationService, IServiceProvider serviceProvider, UserService userService)
        {
            _authenticationService = authenticationService;
            _serviceProvider = serviceProvider;
            _userService = userService;
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            bool isEmailValid = ViewValidator.ValidateInput(txtEmail, txtEmailError, val => Validator.ValidateRequired(val, "Email"));
            bool isPasswordValid = ViewValidator.ValidateInput(PasswordBox, txtPasswordError, val => Validator.ValidateRequired(val, "Password"));
            if (!isEmailValid || !isPasswordValid) return;
            try
            {
                string email = txtEmail.Text.Trim();
                string password = PasswordBox.Password;

                var user = _authenticationService.Login(email, password);
                if (user == null)
                {
                    MessageBox.Show("Invalid email or password", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    SessionManager.SetCurrentUser(user);
                    _userService.SetCurrentUser(user); // Lưu thông tin người dùng hiện tại
                    if (user.Role.ToLower().Equals("admin"))
                    {
                        var adminWindow = _serviceProvider.GetRequiredService<AdminWindow>();
                        adminWindow.Show();
                    }
                    else
                    {
                        var customerWindow = _serviceProvider.GetRequiredService<CustomerWindow>();
                        customerWindow.Show();
                    }
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Hyperlink_Register_Click(object sender, RoutedEventArgs e)
        {
            var register = _serviceProvider.GetRequiredService<Register>();
            register.Show();
            this.Close();
        }

        private void UniversalInputChanged(object sender, RoutedEventArgs e)
        {
            ViewValidator.UniversalInputChanged(sender, e);
        }

        private void ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            var forgotPassword = _serviceProvider.GetRequiredService<ForgotPassword>();
            forgotPassword.Show();
            this.Close();
        }

    }


}



