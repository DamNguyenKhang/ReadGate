using System.Windows;
using System.Windows.Controls;
using Core;
using Service;

namespace View.UserControls
{
    /// <summary>
    /// Interaction logic for UserInfoControl.xaml
    /// </summary>
    public partial class UserInfoControl : UserControl
    {
        private readonly UserService _userService;

        public UserInfoControl(UserService userService)
        {
            _userService = userService;
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            var user = SessionManager.CurrentUser;
            if (user == null)
            {
                MessageBox.Show("No user is currently logged in.", "error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            FullNameText.Text = user.FullName;
            EmailText.Text = user.Email;
            PhoneText.Text = user.Phone;
            StatusText.Text = user.Status;
        }

        private void EditProfile_Click(object sender, RoutedEventArgs e)
        {
            var user = SessionManager.CurrentUser!;
            txtFullName.Text = user.FullName;
            txtPhoneNumber.Text = user.Phone;
            EditPopup.Visibility = Visibility.Visible;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            EditPopup.Visibility = Visibility.Collapsed;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var user = SessionManager.CurrentUser!;
            user.FullName = txtFullName.Text.Trim();
            user.Phone = txtPhoneNumber.Text.Trim();

            MessageBox.Show("Profile updated!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            EditPopup.Visibility = Visibility.Collapsed;
            LoadUserData(); // cập nhật lại UI chính
        }
    }
}
