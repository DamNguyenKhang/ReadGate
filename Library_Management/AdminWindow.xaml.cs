using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Library_Management;
using Microsoft.Extensions.DependencyInjection;
using Service;
using View.UserControls;

namespace View
{
    /// <summary>
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        private readonly BookManagementControl _bookManagementControl;
        private readonly UserInfoControl _userInfoControl;
        private readonly ReportsAndStatistics _reportsAndStatisticsControl;
        private readonly BorrowingManagementControl _borrowingManagementControl;
        //private readonly UserManagementControl _userManagementControl;

        public AdminWindow(BookManagementControl bookManagementControl,
                            UserInfoControl userInfoControl,
                            ReportsAndStatistics reportsAndStatistics,
                            BorrowingManagementControl borrowingManagementControl
                            )
        {
            InitializeComponent();
            _userInfoControl = userInfoControl;
            _bookManagementControl = bookManagementControl;
            _reportsAndStatisticsControl = reportsAndStatistics;
            _borrowingManagementControl = borrowingManagementControl;
            MainContentControl.Content = _bookManagementControl;
        }


        private void ManageBooks_Click(object sender, RoutedEventArgs e)
        {
            MainContentControl.Content = _bookManagementControl;
        }

        private void UserInfo_Click(object sender, RoutedEventArgs e)
        {
            MainContentControl.Content = _userInfoControl;
        }

        private void ReportsAndStatistics_Click(object sender, RoutedEventArgs e)
        {
            MainContentControl.Content = _reportsAndStatisticsControl;
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Do you want to logout?", "Confirm Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                SessionManager.Clear();

                var login = ((App)Application.Current)._serviceProvider.GetRequiredService<Login>();
                login.Show();

                this.Close();
            }
        }

        private void ManageBorrowing_Click(object sender, RoutedEventArgs e)
        {
            MainContentControl.Content = _borrowingManagementControl;
        }


    }
}
