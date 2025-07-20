using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Core;
using DataAccess;
using Microsoft.Extensions.DependencyInjection;
using Service;
using Utils;

namespace View
{
    /// <summary>
    /// Interaction logic for ForgotPassword.xaml
    /// </summary>
    public partial class ForgotPassword : Window
    {
        private readonly UserService _userService;
        private readonly EmailService _emailService;
        private readonly IServiceProvider _serviceProvider;
        public ForgotPassword(UserService userService, IServiceProvider serviceProvider, EmailService emailService)
        {
            _userService = userService;
            _serviceProvider = serviceProvider;
            _emailService = emailService;
            InitializeComponent();
        }

        private void Change_Click(object sender, RoutedEventArgs e)
        {
            // Gọi tất cả validate và gom lại kết quả
            bool isEmailValid = ViewValidator.ValidateInput(txtEmail, txtEmailError, Validator.ValidateEmail);
            bool isPasswordValid = ViewValidator.ValidateInput(PasswordBox, txtPasswordError, Validator.ValidatePassword);
            bool isRePasswordValid = ViewValidator.ValidateInput(ConfirmPasswordBox, txtConfirmPasswordError, val => Validator.ValidateRequired(val, "Confirm password"));
            bool isOTPValid = ViewValidator.ValidateInput(txtOTP, txtOTPError, val => Validator.ValidateRequired(val, "OTP"));
            // Nếu có lỗi, thì dừng lại
            if (!isEmailValid || !isPasswordValid || !isRePasswordValid || !isOTPValid)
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
                var user = SessionManager.CurrentUser;
                user.PasswordHash = passwordHash;

                bool isSuccess = _userService.UpdateUser(user);

                if (isSuccess)
                {
                    MessageBox.Show("Changed Password successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    var login = _serviceProvider.GetRequiredService<Login>();
                    login.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Change password failed. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
                _emailService.SendOtp(email, otp, true); // Gửi email OTP và lưu DB
                var user = _userService.GetUserByEmail(email);
                if (user == null)
                {
                    MessageBox.Show("Can Not Find email", "error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                SessionManager.SetCurrentUser(user);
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
