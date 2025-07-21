using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using Service;
using DataAccess;
using System.Linq;
using Library_Management;

namespace View
    {
        public partial class BorrowBookWindow : Window
        {
            private readonly IServiceProvider _serviceProvider;
            private readonly BookService _bookService;
            private readonly IBorrowService _borrowService;
            private readonly UserService _userService;
            public ObservableCollection<Book> Books { get; set; } = new ObservableCollection<Book>();
            public ObservableCollection<Book> CartBooks { get; set; } = new ObservableCollection<Book>();
            public ObservableCollection<BookCategory> Categories { get; set; } = new ObservableCollection<BookCategory>();
            public ObservableCollection<Publisher> Publishers { get; set; } = new ObservableCollection<Publisher>();
            public int SelectedCategoryId { get; set; }
            public int SelectedPublisherId { get; set; }
            public string SearchText { get; set; } = string.Empty;
            public string YearFrom { get; set; } = string.Empty;
            public string YearTo { get; set; } = string.Empty;
            public string CurrentUserName { get; set; } = "Guest";
            private int? _userId;

            public BorrowBookWindow(
                IServiceProvider serviceProvider,
                BookService bookService,
                IBorrowService borrowService,
                UserService userService)
            {
                _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
                _bookService = bookService ?? throw new ArgumentNullException(nameof(bookService));
                _borrowService = borrowService ?? throw new ArgumentNullException(nameof(borrowService));
                _userService = userService ?? throw new ArgumentNullException(nameof(userService));
                InitializeComponent();
                DataContext = this;
                LoadBooks();
                LoadCategories();
                LoadPublishers();
            }

            public void SetUserId(int userId)
            {
                _userId = userId;
                try
                {
                    var user = _userService.GetUserById(userId);
                    CurrentUserName = user?.FullName ?? "Guest";
                    _userService.SetCurrentUser(user);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lấy thông tin người dùng: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    CurrentUserName = "Guest";
                }
                DataContext = null;
                DataContext = this;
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
                    Books.Clear();
                    foreach (var book in books)
                    {
                        Books.Add(book);
                    }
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
                    Categories.Clear();
                    foreach (var category in categories)
                    {
                        Categories.Add(category);
                    }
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
                    Publishers.Clear();
                    foreach (var publisher in publishers)
                    {
                        Publishers.Add(publisher);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tải nhà xuất bản: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void Search_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    int? categoryId = cmbFilterCategory.SelectedValue as int?;
                    int? publisherId = cmbFilterPublisher.SelectedValue as int?;
                    int? yearFrom = int.TryParse(txtYearFrom.Text, out int yf) ? yf : null;
                    int? yearTo = int.TryParse(txtYearTo.Text, out int yt) ? yt : null;
                    string? searchText = string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text.Trim();

                    LoadBooks(categoryId, publisherId, yearFrom, yearTo, searchText);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void ResetFilter_Click(object sender, RoutedEventArgs e)
            {
                try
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
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi đặt lại bộ lọc: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void AddToCart_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    if (sender is Button button && button.CommandParameter is Book book)
                    {
                        if (book.Status == "Unavailable" || book.Quantity < 1)
                        {
                            MessageBox.Show("Sách này không khả dụng hoặc đã hết!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (CartBooks.Any(b => b.BookId == book.BookId))
                        {
                            MessageBox.Show("Sách này đã có trong giỏ!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }

                        CartBooks.Add(book);
                        CartDataGrid.ItemsSource = null;
                        CartDataGrid.ItemsSource = CartBooks;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi thêm sách vào giỏ: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    if (sender is Button button && button.CommandParameter is Book book)
                    {
                        CartBooks.Remove(book);
                        CartDataGrid.ItemsSource = null;
                        CartDataGrid.ItemsSource = CartBooks;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa sách khỏi giỏ: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void ConfirmBorrow_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    if (!CartBooks.Any())
                    {
                        MessageBox.Show("Giỏ sách trống! Vui lòng thêm sách để mượn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    if (!_userId.HasValue)
                    {
                        MessageBox.Show("Vui lòng đăng nhập trước khi mượn sách!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    foreach (var book in CartBooks)
                    {
                        var latestBook = _bookService.GetBookById(book.BookId);
                        if (latestBook == null || latestBook.Quantity <= 0 || latestBook.Status == "Unavailable")
                        {
                            MessageBox.Show($"Sách {book.Title} không còn khả dụng.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }

                    var bookIds = CartBooks.Select(b => b.BookId).ToList();
                    _borrowService.BorrowBooks(_userId.Value, bookIds);

                    MessageBox.Show("Mượn sách thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    CartBooks.Clear();
                    CartDataGrid.ItemsSource = null;
                    CartDataGrid.ItemsSource = CartBooks;
                    LoadBooks(
                        cmbFilterCategory.SelectedValue as int?,
                        cmbFilterPublisher.SelectedValue as int?,
                        int.TryParse(txtYearFrom.Text, out int yf) ? yf : null,
                        int.TryParse(txtYearTo.Text, out int yt) ? yt : null,
                        string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text.Trim());
                }
                catch (Exception ex)
                {
                    string errorMessage = $"Lỗi khi mượn sách: {ex.Message}";
                    if (ex.InnerException != null)
                    {
                        errorMessage += $"\nChi tiết: {ex.InnerException.Message}";
                    }
                    MessageBox.Show(errorMessage, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void Cancel_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    CartBooks.Clear();
                    CartDataGrid.ItemsSource = null;
                    CartDataGrid.ItemsSource = CartBooks;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi hủy: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private void ViewBooks_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    if (!_userId.HasValue)
                    {
                        MessageBox.Show("Vui lòng đăng nhập trước khi xem danh sách sách!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var customerWindow = _serviceProvider.GetService<CustomerWindow>();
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
                    LoadBooks();
                    CartBooks.Clear();
                    CartDataGrid.ItemsSource = null;
                    CartDataGrid.ItemsSource = CartBooks;
                    ResetFilter_Click(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi làm mới cửa sổ mượn sách: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        private void ViewInfo_Click(object sender, RoutedEventArgs e)
            {
            //    try
            //    {
            //        if (!_userId.HasValue)
            //        {
            //            MessageBox.Show("Vui lòng đăng nhập trước khi xem thông tin người dùng!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            //            return;
            //        }

            //        var userInfoWindow = _serviceProvider.GetService<UserInfoWindow>();
            //        if (userInfoWindow != null)
            //        {
            //            userInfoWindow.SetUserId(_userId.Value);
            //            userInfoWindow.Show();
            //            this.Close();
            //        }
            //        else
            //        {
            //            MessageBox.Show("Không thể mở cửa sổ thông tin người dùng!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show($"Lỗi khi mở thông tin người dùng: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            //    }
            }

            private void Logout_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    _userService.SetCurrentUser(null);
                    var loginWindow = _serviceProvider.GetService<Login>();
                    if (loginWindow != null)
                    {
                        loginWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Không thể mở cửa sổ đăng nhập!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi đăng xuất: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }