using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using DataAccess;
using Microsoft.Extensions.DependencyInjection;
using Service;
using Utils;
using Validator = Utils.Validator;

namespace View
{
    /// <summary>
    /// Interaction logic for Register.xaml
    /// </summary>
    public partial class Register : Window
    {
        private readonly UserService _userService;
        private readonly EmailService _emailService;
        private readonly IServiceProvider _serviceProvider;
        public Register(UserService userService, IServiceProvider serviceProvider, EmailService emailService)
        {
            _userService = userService;
            _serviceProvider = serviceProvider;
            _emailService = emailService;
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Gọi tất cả validate và gom lại kết quả
            bool isEmailValid = ViewValidator.ValidateInput(txtEmail, txtEmailError, Validator.ValidateEmail);
            bool isPasswordValid = ViewValidator.ValidateInput(PasswordBox, txtPasswordError, Validator.ValidatePassword);
            bool isFullNameValid = ViewValidator.ValidateInput(txtFullName, txtFullNameError, val => Validator.ValidateRequired(val, "Full name"));
            bool isRePasswordValid = ViewValidator.ValidateInput(ConfirmPasswordBox, txtConfirmPasswordError, val => Validator.ValidateRequired(val, "Confirm password"));
            bool isPhoneValid = ViewValidator.ValidateInput(txtPhone, txtPhoneError, Validator.ValidatePhoneNumber);

            // Nếu có lỗi, thì dừng lại
            if (!isEmailValid || !isPasswordValid || !isFullNameValid || !isRePasswordValid || !isPhoneValid)
            {
                return;
            }

            // So sánh password và re-password
            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                txtConfirmPasswordError.Text = "Confirm password does not match entered password";
                txtConfirmPasswordError.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                string email = txtEmail.Text.Trim();
                string otp = txtOTP.Text;
                _emailService.VerifyOtp(email, otp);
                string password = PasswordBox.Password;
                string passwordHash = PasswordEncoder.HashPassword(password);
                string fullName = Validator.NormalizeName(txtFullName.Text.Trim());
                string phone = Validator.ValidatePhoneNumber(txtPhone.Text.Trim());

                User user = new User
                {
                    Email = email,
                    PasswordHash = passwordHash,
                    FullName = fullName,
                    Role = "CUSTOMER",
                    Phone = phone,
                    Status = "ACTIVE"
                };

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
                MessageBox.Show($"Unexpected error: {ex.Message}", "Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void Hyperlink_Login_Click(object sender, EventArgs e)
        {
            var login = _serviceProvider.GetRequiredService<Login>();
            login.Show();
            this.Close();
        }

        private void UniversalInputChanged(object sender, RoutedEventArgs e)
        {
            ViewValidator.UniversalInputChanged(sender, e);
        }

        private void SendOTP_Click(object sender, RoutedEventArgs e)
        {
            bool isEmailValid = ViewValidator.ValidateInput(txtEmail, txtEmailError, Validator.ValidateEmail);
            if (!isEmailValid)
            {
                return;
            }
            string email = txtEmail.Text.Trim();


            // Gửi OTP
            try
            {
                string otp = _emailService.GenerateOtp(6);
                _emailService.SendOtp(email, otp); // Gửi email OTP và lưu DB

                MessageBox.Show("Mã OTP đã được gửi về email của bạn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể gửi OTP: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OTP_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }

    }
}
