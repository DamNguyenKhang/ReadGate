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
using DataAccess;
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
        //private readonly UserManagementControl _userManagementControl;

        public AdminWindow(BookManagementControl bookManagementControl)
        {
            InitializeComponent();

            _bookManagementControl = bookManagementControl;

            MainContentControl.Content = _bookManagementControl;
        }


        private void ManageBooks_Click(object sender, RoutedEventArgs e)
        {
            MainContentControl.Content = _bookManagementControl;
        }

        //private void ManageUsers_Click(object sender, RoutedEventArgs e)
        //{
        //    MainContentControl.Content = _bookManagementControl;
        //}

    }
}
