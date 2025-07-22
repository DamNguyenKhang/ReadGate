using System;
using System.Windows;
using Service;
using DataAccess;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Data;
using System.Globalization;
using System.Collections.Generic;
using BCrypt.Net; // Thêm thư viện BCrypt
using System.Windows.Controls; // For Button, DataGridRow
using System.Windows.Media; // For VisualTreeHelper

namespace View
{
    public partial class EditProfile : Window
    {
        private readonly UserService _userService;
        private readonly IBorrowService _borrowService;
        private readonly IServiceProvider _serviceProvider;
        private readonly User _originalUser;

        public EditProfile(IServiceProvider serviceProvider, UserService userService, IBorrowService borrowService)
        {
            InitializeComponent();
            if (serviceProvider == null || userService == null || borrowService == null)
            {
                throw new ArgumentNullException("Dịch vụ không được cung cấp đầy đủ.");
            }
            _serviceProvider = serviceProvider;
            _userService = userService;
            _borrowService = borrowService;
            _originalUser = new User
            {
                UserId = _userService.GetCurrentUser().UserId,
                FullName = _userService.GetCurrentUser().FullName,
                Email = _userService.GetCurrentUser().Email,
                PasswordHash = _userService.GetCurrentUser().PasswordHash,
                Role = _userService.GetCurrentUser().Role
            };
            RefreshDataContext();
        }

        private void RefreshDataContext()
        {
            var user = _userService.GetCurrentUser();
            if (user == null)
            {
                MessageBox.Show("Vui lòng đăng nhập trước!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                NavigateToLogin();
                return;
            }
            DataContext = new
            {
                CurrentUser = user,
                CurrentUserName = user.FullName,
                BorrowHistory = _borrowService.GetUserBorrowHistory(user.UserId)
            };
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtPassword.Password != txtConfirmPassword.Password)
                {
                    txtErrorMessage.Text = "Mật khẩu và xác nhận mật khẩu không khớp.";
                    txtErrorMessage.Visibility = Visibility.Visible;
                    return;
                }

                var currentUser = _userService.GetCurrentUser();
                if (currentUser == null)
                {
                    txtErrorMessage.Text = "Người dùng không hợp lệ.";
                    txtErrorMessage.Visibility = Visibility.Visible;
                    return;
                }

                if (currentUser.Email != txtEmail.Text)
                {
                    var existingUser = _userService.GetAllUser().Find(u => u.Email == txtEmail.Text && u.UserId != currentUser.UserId);
                    if (existingUser != null)
                    {
                        txtErrorMessage.Text = "Email đã tồn tại.";
                        txtErrorMessage.Visibility = Visibility.Visible;
                        return;
                    }
                }

                currentUser.FullName = txtFullName.Text;
                currentUser.Email = txtEmail.Text;
                if (!string.IsNullOrEmpty(txtPassword.Password))
                {
                    currentUser.PasswordHash = HashPassword(txtPassword.Password); // Hash mật khẩu mới
                }

                _userService.UpdateUser(currentUser);
                MessageBox.Show("Cập nhật thông tin thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                txtErrorMessage.Visibility = Visibility.Collapsed;
                RefreshDataContext();
            }
            catch (Exception ex)
            {
                txtErrorMessage.Text = $"Lỗi: {ex.Message}";
                txtErrorMessage.Visibility = Visibility.Visible;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var currentUser = _userService.GetCurrentUser();
            if (currentUser != null)
            {
                currentUser.FullName = _originalUser.FullName;
                currentUser.Email = _originalUser.Email;
                currentUser.PasswordHash = _originalUser.PasswordHash;
            }
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtErrorMessage.Visibility = Visibility.Collapsed;
            RefreshDataContext();
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password); // Sử dụng BCrypt để hash mật khẩu
        }

        private void ViewBooks_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = _userService.GetCurrentUser();
                if (user == null)
                {
                    MessageBox.Show("Vui lòng đăng nhập trước khi xem danh sách sách!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigateToLogin();
                    return;
                }

                var customerWindow = _serviceProvider.GetRequiredService<CustomerWindow>();
                if (customerWindow != null)
                {
                    customerWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không thể mở cửa sổ danh sách sách!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở danh sách sách: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BorrowBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = _userService.GetCurrentUser();
                if (user == null)
                {
                    MessageBox.Show("Vui lòng đăng nhập trước khi mượn sách!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigateToLogin();
                    return;
                }

                var borrowBookWindow = _serviceProvider.GetRequiredService<BorrowBookWindow>();
                borrowBookWindow.SetUserId(user.UserId);
                borrowBookWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở cửa sổ mượn sách: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewInfo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RefreshDataContext();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi làm mới thông tin: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _userService.SetCurrentUser(null);
                NavigateToLogin();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đăng xuất: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NavigateToLogin()
        {
            var loginWindow = _serviceProvider.GetRequiredService<Login>();
            loginWindow.Show();
            this.Close();
        }

        private void ToggleDetails_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button button)
                {
                    // Find the DataGridRow by traversing the visual tree
                    var row = FindAncestor<DataGridRow>(button);
                    if (row != null)
                    {
                        // Toggle the row details visibility
                        row.DetailsVisibility = row.DetailsVisibility == Visibility.Visible
                            ? Visibility.Collapsed
                            : Visibility.Visible;
                    }
                    else
                    {
                        MessageBox.Show("Không thể tìm thấy hàng chứa nút.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Sự kiện không được kích hoạt từ một nút.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở/đóng chi tiết: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Helper method to find the ancestor of a specific type in the visual tree
        private static T FindAncestor<T>(DependencyObject current) where T : DependencyObject
        {
            while (current != null)
            {
                if (current is T ancestor)
                {
                    return ancestor;
                }
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }
    }

    // Giữ nguyên các converter
    public class BorrowDetailsToTitleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var details = value as IList<BorrowDetail>;
            return details?.Count > 0 && details[0].Book != null ? details[0].Book.Title : "Không rõ";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class BorrowDetailsToStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var details = value as IList<BorrowDetail>;
            return details?.Count > 0 ? details[0].Status : "Không rõ";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class BorrowDetailsToQuantityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var details = value as IList<BorrowDetail>;
            return details?.Count > 0 ? details[0].Quantity.ToString() : "0";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}