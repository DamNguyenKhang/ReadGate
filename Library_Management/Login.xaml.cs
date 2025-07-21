using System.Windows;
using System.Windows.Controls;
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
            try
            {
                string email = Validate.ValidateEmail(txtEmail.Text.Trim());
                string password = PasswordBox.Password;

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Email and Password can not be empty", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var user = _authenticationService.Login(email, password);
                if (user == null)
                {
                    MessageBox.Show("Invalid email or password", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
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
    }
}