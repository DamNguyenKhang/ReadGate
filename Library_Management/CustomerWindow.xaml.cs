using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using Service;
using DataAccess;

namespace View
{
    /// <summary>
    /// Interaction logic for CustomerWindow.xaml
    /// </summary>
    public partial class CustomerWindow : Window
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly BookService _bookService;
        public ObservableCollection<Book> Books { get; set; } = new();
        public ObservableCollection<BookCategory> Categories { get; set; } = new();
        public ObservableCollection<Publisher> Publishers { get; set; } = new();
        public int SelectedCategoryId { get; set; }
        public int SelectedPublisherId { get; set; }
        public string SearchText { get; set; }
        public string YearFrom { get; set; }
        public string YearTo { get; set; }
        public string CurrentUserName { get; set; } = "User"; // Giả định, thay bằng logic lấy tên thật

        public CustomerWindow(IServiceProvider serviceProvider, BookService bookService)
        {
            _serviceProvider = serviceProvider;
            _bookService = bookService;
            InitializeComponent();
            DataContext = this;
            LoadBooks();
            LoadCategories();
            LoadPublishers();
            // Giả định lấy tên người dùng từ service hoặc DI
            CurrentUserName = GetUserName(); // Thay bằng logic thật
        }

        private string GetUserName()
        {
            // Giả định: Lấy tên người dùng từ service hoặc DI
            // Ví dụ: _serviceProvider.GetRequiredService<UserService>().GetCurrentUserName();
            return "Customer"; // Thay bằng logic thật của bạn
        }

        private void LoadBooks(
            int? categoryId = null,
            int? publisherId = null,
            int? yearFrom = null,
            int? yearTo = null,
            string? searchText = null)
        {
            try
            {
                var books = _bookService.GetAllBook(categoryId, publisherId, yearFrom, yearTo, searchText);
                Books = new ObservableCollection<Book>(books);
                BookDataGrid.ItemsSource = Books;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách sách: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _bookService.GetBookCategories();
                Categories = new ObservableCollection<BookCategory>(categories);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh mục: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPublishers()
        {
            try
            {
                var publishers = _bookService.GetAllPublisher();
                Publishers = new ObservableCollection<Publisher>(publishers);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải nhà xuất bản: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewBooks_Click(object sender, RoutedEventArgs e)
        {
            LoadBooks();
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            int? categoryId = cmbFilterCategory.SelectedValue as int?;
            int? publisherId = cmbFilterPublisher.SelectedValue as int?;
            int? yearFrom = int.TryParse(txtYearFrom.Text, out int yf) ? yf : null;
            int? yearTo = int.TryParse(txtYearTo.Text, out int yt) ? yt : null;
            string? searchText = txtSearch.Text.Trim();

            LoadBooks(categoryId, publisherId, yearFrom, yearTo, searchText);
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            SelectedCategoryId = 0;
            SelectedPublisherId = 0;
            cmbFilterCategory.SelectedIndex = -1;
            cmbFilterPublisher.SelectedIndex = -1;
            txtYearFrom.Text = string.Empty;
            txtYearTo.Text = string.Empty;
            txtSearch.Text = string.Empty;
            LoadBooks();
        }

        private void BorrowBook_Click(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    var borrowBookWindow = _serviceProvider.GetRequiredService<BorrowBookWindow>();
            //    borrowBookWindow.Show();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Lỗi khi mở cửa sổ mượn sách: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }

        private void ViewInfo_Click(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    var userInfoWindow = _serviceProvider.GetRequiredService<UserInfoWindow>();
            //    userInfoWindow.Show();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Lỗi khi mở thông tin người dùng: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var loginWindow = _serviceProvider.GetRequiredService<Login>();
                loginWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đăng xuất: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}