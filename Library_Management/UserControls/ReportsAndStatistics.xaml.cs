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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Service;

namespace View.UserControls
{
    /// <summary>
    /// Interaction logic for ReportsAndStatistics.xaml
    /// </summary>
    public partial class ReportsAndStatistics : UserControl
    {
        private readonly BookService _bookService;
        private readonly UserService _userService;
        public ReportsAndStatistics(UserService userService, BookService bookService)
        {
            InitializeComponent();
            _userService = userService;
            _bookService = bookService;
            LoadOverview();
            LoadMonthlyStatistic();
        }
        private void LoadOverview()
        {
            TotalBooksText.Text = _bookService.GetTotalBook().ToString();
            AvailableBooksText.Text = _bookService.GetTotalAvailableBook().ToString();
            BorrowedBooksText.Text = _bookService.GetTotalBorrowedBook().ToString();
            TotalUsersText.Text = _userService.GetTotalCustomer().ToString();
        }

        private void LoadMonthlyStatistic()
        {
            MonthlyBorrowedText.Text = _bookService.GetTotalBorrowedQuantityThisMonth().ToString();
            MonthlyReturnedText.Text = _bookService.GetTotalReturnedQuantityThisMonth().ToString();
            OverdueBooksText.Text = _bookService.GetTotalOverdueBook().ToString();
        }

        private void BorrowingTrends_Click(object sender, RoutedEventArgs e)
        {

        }
        private void PopularBooks_Click(object sender, RoutedEventArgs e)
        {
        }

        private void UserActivity_Click(object sender, RoutedEventArgs e)
        {
        }

        private void ExportMonthlyPDF_Click(object sender, RoutedEventArgs e)
        {
        }
        private void ExportExcel_Click(object sender, RoutedEventArgs e)
        {
        }
        private void ExportUserCSV_Click(object sender, RoutedEventArgs e)
        {
        }

    }
}
