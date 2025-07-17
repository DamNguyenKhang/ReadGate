using System.Windows;
using System.Windows.Controls;
using DataAccess;
using Microsoft.Extensions.DependencyInjection;
using Service;
using Utils;
using Validate = Utils.Validate;

namespace View
{
    /// <summary>
    /// Interaction logic for Register.xaml
    /// </summary>
    public partial class Register : Window
    {
        private readonly UserService _userService;
        private readonly IServiceProvider _serviceProvider;
        public Register(UserService userService, IServiceProvider serviceProvider)
        {
            _userService = userService;
            _serviceProvider = serviceProvider;
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string email = Validate.ValidateEmail(txtEmail.Text.Trim());
                string password = PasswordBox.Password;
                string rePassword = RePasswordBox.Password;
                string fullName = Validate.NormalizeName(txtFullName.Text.Trim());
                string role = txtRole.Text.Trim();

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(rePassword))
                {
                    MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!password.Equals(rePassword))
                {
                    MessageBox.Show("Re-password does not match entered password", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string passwordHash = PasswordEncoder.HashPassword(password);
                // Tạo đối tượng user
                User user = new User
                {
                    Email = email,
                    PasswordHash = passwordHash,
                    FullName = fullName,
                    Role = role
                };

                // Thêm user qua service
                bool isSuccess = _userService.AddUser(user);

                if (isSuccess)
                {
                    MessageBox.Show("Registered successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    var login = _serviceProvider.GetRequiredService<Login>();
                    login.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Registration failed. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                // Bắt và hiển thị lỗi
                MessageBox.Show($"Unexpected error: {ex.Message}", "Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Hyperlink_Login_Click(object sender, EventArgs e)
        {
            var login = _serviceProvider.GetRequiredService<Login>();
            login.Show();
            this.Close();
        }

    }
}
