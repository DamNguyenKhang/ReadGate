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

namespace View.UserControls
{
    public partial class BookManagementControl : UserControl
    {
        private readonly BookService _bookService;
        private int _currentPage = 1;
        private const int PageSize = 10;
        public ObservableCollection<Book> Books { get; set; } = new();
        public ObservableCollection<BookCategory> Categories { get; set; } = new();
        public ObservableCollection<Publisher> Publishers { get; set; } = new();
        public int SelectedCategoryId { get; set; }
        public int SelectedPublisherId { get; set; }
        public string SearchText { get; set; }
        public string SelectedStatus { get; set; }
        public int? YearFrom { get; set; }
        public int? YearTo { get; set; }

        public static readonly DependencyProperty TotalBooksCountProperty =
            DependencyProperty.Register(nameof(TotalBooksCount), typeof(int), typeof(BookManagementControl),
                new PropertyMetadata(0));

        public int TotalBooksCount
        {
            get => (int)GetValue(TotalBooksCountProperty);
            set => SetValue(TotalBooksCountProperty, value);
        }
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                LoadBooks(); // Tải lại sách khi thay đổi trang
            }
        }

        public bool CanGoPreviousPage => CurrentPage > 1;
        public bool CanGoNextPage => CurrentPage * PageSize < TotalBooksCount;
        public string CurrentPageInfo => $"Page {CurrentPage}";
        public BookManagementControl(BookService bookService)
        {
            _bookService = bookService;
            InitializeComponent();
            LoadBooks();
            LoadCategories();
            LoadPublishers();
            DataContext = this;
        }

        private void LoadBooks(int? categoryId = null, int? publisherId = null, int? yearFrom = null, int? yearTo = null, string? searchText = null, string? status = null)
        {
            var allBooks = _bookService.GetAllBook(categoryId, publisherId, yearFrom, yearTo, searchText, status);
            TotalBooksCount = allBooks.Count;

            // Áp dụng phân trang
            int startIndex = (CurrentPage - 1) * PageSize;
            var pagedBooks = allBooks.Skip(startIndex).Take(PageSize).ToList();

            Books.Clear();
            foreach (var book in pagedBooks)
            {
                Books.Add(book);
            }
            dgBooks.ItemsSource = Books;
            PreviousPageButton.GetBindingExpression(Button.IsEnabledProperty)?.UpdateTarget();
            NextPageButton.GetBindingExpression(Button.IsEnabledProperty)?.UpdateTarget();
            PageTextBlock.GetBindingExpression(TextBlock.TextProperty)?.UpdateTarget();
        }

        private void LoadCategories()
        {
            var categories = _bookService.GetBookCategories();
            Categories.Clear();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }
        }

        private void LoadPublishers()
        {
            var publishers = _bookService.GetAllPublisher();
            Publishers.Clear();
            foreach (var publisher in publishers)
            {
                Publishers.Add(publisher);
            }
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            SelectedCategoryId = 0;
            SelectedPublisherId = 0;
            SelectedStatus = null;
            cmbFilterCategory.SelectedIndex = -1;
            cmbFilterPublisher.SelectedIndex = -1;
            cmbFilterStatus.SelectedIndex = 0; // Chọn "Tất cả"
            txtYearFrom.Text = string.Empty;
            txtYearTo.Text = string.Empty;
            txtSearch.Text = string.Empty;
            SearchText = string.Empty;
            YearFrom = null;
            YearTo = null;
            CurrentPage = 1;
            LoadBooks();
        }


        private void Search_Click(object sender, RoutedEventArgs e)
        {
            int? categoryId = cmbFilterCategory.SelectedValue as int?;
            int? publisherId = cmbFilterPublisher.SelectedValue as int?;
            int? yearFrom = int.TryParse(txtYearFrom.Text, out int yf) ? yf : null;
            int? yearTo = int.TryParse(txtYearTo.Text, out int yt) ? yt : null;
            string? searchText = string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text.Trim();
            string? status = null;
            if (cmbFilterStatus.SelectedIndex == 1) status = "AVAILABLE"; // Index 1 là Available
            else if (cmbFilterStatus.SelectedIndex == 2) status = "UNAVAILABLE"; // Index 2 là Unavailable

            SearchText = searchText;
            YearFrom = yearFrom;
            YearTo = yearTo;
            SelectedStatus = status; // Gán giá trị cho SelectedStatus
            CurrentPage = 1;
            LoadBooks(categoryId, publisherId, yearFrom, yearTo, searchText, status);
        }
        private void PreviousPage_Click(object sender, RoutedEventArgs e)
        {
            if (CanGoPreviousPage)
            {
                CurrentPage--;
                LoadBooks();
                PreviousPageButton.GetBindingExpression(Button.IsEnabledProperty)?.UpdateTarget();
                NextPageButton.GetBindingExpression(Button.IsEnabledProperty)?.UpdateTarget();
                PageTextBlock.GetBindingExpression(TextBlock.TextProperty)?.UpdateTarget();
            }
        }
        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            if (CanGoNextPage)
            {
                CurrentPage++;
                LoadBooks(); // Tải lại sách cho trang tiếp theo
                PreviousPageButton.GetBindingExpression(Button.IsEnabledProperty)?.UpdateTarget();
                NextPageButton.GetBindingExpression(Button.IsEnabledProperty)?.UpdateTarget();
                PageTextBlock.GetBindingExpression(TextBlock.TextProperty)?.UpdateTarget();
            }
        }
        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Book book)
            {
                var result = MessageBox.Show($"Are you sure you want to delete '{book.Title}'?",
                                            "Confirm Delete",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    bool success = _bookService.SoftDeleteBook(book.BookId);
                    if (success)
                    {
                        MessageBox.Show("Book deleted successfully.",
                                        "Success",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Information);
                        ResetFilter_Click(null, null);
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete book.",
                                        "Error",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error);
                    }
                }
            }
            ResetFilter_Click(null, null);
        }

        private void RestoreBook_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Book book)
            {
                var result = MessageBox.Show($"Are you sure you want to restore '{book.Title}'?",
                                            "Confirm Restore",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    bool success = _bookService.RestoreBook(book.BookId);
                    if (success)
                    {
                        MessageBox.Show("Book restored successfully.",
                                        "Success",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Information);
                        ResetFilter_Click(null, null);
                    }

                }
            }
            ResetFilter_Click(null, null);

        }

        private Book _currentBook;
        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Book book)
            {
                _currentBook = book;

                // Điền dữ liệu sách vào các trường trong popup
                txtEditBookTitle.Text = book.Title;
                txtEditBookAuthor.Text = book.Author ?? string.Empty;
                txtEditBookQuantity.Text = book.Quantity.ToString();
                txtEditBookPublishYear.Text = book.PublishYear?.ToString() ?? string.Empty;
                cmbEditBookCategory.SelectedValue = book.CategoryId;
                cmbEditBookPublisher.SelectedValue = book.PublisherId;
                txtEditBookImageUrl.Text = book.ImageUrl ?? string.Empty;
                cmbEditBookStatus.SelectedItem = cmbEditBookStatus.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(item => item.Content.ToString() == book.Status);

                EditBookPopup.IsOpen = true;
            }
        }

        private void SaveEditBook_Click(object sender, RoutedEventArgs e)
        {
            if (_currentBook == null)
            {
                EditBookPopup.IsOpen = false;
                MessageBox.Show("No book is selected.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
                return;
            }

            // Input validation
            if (string.IsNullOrWhiteSpace(txtEditBookTitle.Text))
            {
                EditBookPopup.IsOpen = false;
                MessageBox.Show("Please enter the book title.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
                return;
            }

            // Check for unique title, ignore if unchanged
            if (txtEditBookTitle.Text.Trim() != _currentBook.Title && !_bookService.IsBookTitleUnique(txtEditBookTitle.Text.Trim()))
            {
                EditBookPopup.IsOpen = false;
                MessageBox.Show("Book title already exists. Please choose another title.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEditBookAuthor.Text))
            {
                EditBookPopup.IsOpen = false;
                MessageBox.Show("Please enter the author.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
                return;
            }

            if (!int.TryParse(txtEditBookQuantity.Text, out int quantity) || quantity < 0)
            {
                EditBookPopup.IsOpen = false;
                MessageBox.Show("Quantity must be a non-negative number.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
                return;
            }

            if (!int.TryParse(txtEditBookPublishYear.Text, out int publishYear) || publishYear < 0)
            {
                EditBookPopup.IsOpen = false;
                MessageBox.Show("Please enter a valid publication year.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
                return;
            }

            if (cmbEditBookCategory.SelectedValue == null)
            {
                EditBookPopup.IsOpen = false;
                MessageBox.Show("Please select a category.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
                return;
            }

            if (cmbEditBookPublisher.SelectedValue == null)
            {
                EditBookPopup.IsOpen = false;
                MessageBox.Show("Please select a publisher.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
                return;
            }

            if (cmbEditBookStatus.SelectedItem == null)
            {
                EditBookPopup.IsOpen = false;
                MessageBox.Show("Please select a status.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
                return;
            }

            // Update book info
            _currentBook.Title = txtEditBookTitle.Text.Trim();
            _currentBook.Author = txtEditBookAuthor.Text.Trim();
            _currentBook.Quantity = quantity;
            _currentBook.PublishYear = publishYear;
            _currentBook.CategoryId = (int)cmbEditBookCategory.SelectedValue;
            _currentBook.PublisherId = (int)cmbEditBookPublisher.SelectedValue;
            _currentBook.ImageUrl = txtEditBookImageUrl.Text.Trim();
            _currentBook.Status = (cmbEditBookStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "AVAILABLE";

            // Call BookService to update book
            bool success = _bookService.UpdateBook(_currentBook);
            EditBookPopup.IsOpen = false;
            if (success)
            {
                MessageBox.Show("Book updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                ResetFilter_Click(null, null); // Refresh book list
            }
            else
            {
                MessageBox.Show("Failed to update book.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                EditBookPopup.IsOpen = true;
            }
        }

        private void CancelEditBook_Click(object sender, RoutedEventArgs e)
        {
            EditBookPopup.IsOpen = false;
            _currentBook = null;
        }

        private void ViewBook_Click(object sender, RoutedEventArgs e)
        {
            // View book logic (not implemented)
        }

        private void AddNewBook_Click(object sender, RoutedEventArgs e)
        {
            txtNewBookTitle.Text = string.Empty;
            txtNewBookAuthor.Text = string.Empty;
            txtNewBookQuantity.Text = string.Empty;
            txtNewBookPublishYear.Text = string.Empty;
            cmbNewBookCategory.SelectedIndex = -1;
            cmbNewBookPublisher.SelectedIndex = -1;
            txtNewBookImageUrl.Text = string.Empty;
            cmbNewBookStatus.SelectedIndex = 0;
            AddBookPopup.IsOpen = true;
        }

        private void SaveNewBook_Click(object sender, RoutedEventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(txtNewBookTitle.Text))
            {
                AddBookPopup.IsOpen = false;
                MessageBox.Show("Please enter the book title.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AddBookPopup.IsOpen = true;
                return;
            }

            if (!_bookService.IsBookTitleUnique(txtNewBookTitle.Text.Trim()))
            {
                AddBookPopup.IsOpen = false;
                MessageBox.Show("Book title already exists. Please choose another title.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AddBookPopup.IsOpen = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewBookAuthor.Text))
            {
                AddBookPopup.IsOpen = false;
                MessageBox.Show("Please enter the author.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AddBookPopup.IsOpen = true;
                return;
            }

            if (!int.TryParse(txtNewBookQuantity.Text, out int quantity) || quantity < 0)
            {
                AddBookPopup.IsOpen = false;
                MessageBox.Show("Quantity must be non-negative.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AddBookPopup.IsOpen = true;
                return;
            }

            if (!int.TryParse(txtNewBookPublishYear.Text, out int publishYear) || publishYear < 0)
            {
                AddBookPopup.IsOpen = false;
                MessageBox.Show("Please enter a valid publication year.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AddBookPopup.IsOpen = true;
                return;
            }

            if (cmbNewBookCategory.SelectedValue == null)
            {
                AddBookPopup.IsOpen = false;
                MessageBox.Show("Please select a category.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AddBookPopup.IsOpen = true;
                return;
            }

            if (cmbNewBookPublisher.SelectedValue == null)
            {
                AddBookPopup.IsOpen = false;
                MessageBox.Show("Please select a publisher.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AddBookPopup.IsOpen = true;
                return;
            }

            if (cmbNewBookStatus.SelectedItem == null)
            {
                AddBookPopup.IsOpen = false;
                MessageBox.Show("Please select a status.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AddBookPopup.IsOpen = true;
                return;
            }

            var newBook = new Book
            {
                Title = txtNewBookTitle.Text.Trim(),
                Author = txtNewBookAuthor.Text.Trim(),
                Quantity = quantity,
                PublishYear = publishYear,
                CategoryId = (int)cmbNewBookCategory.SelectedValue,
                PublisherId = (int)cmbNewBookPublisher.SelectedValue,
                ImageUrl = txtNewBookImageUrl.Text.Trim(),
                Status = (cmbNewBookStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "AVAILABLE"
            };

            // Call BookService to add book
            bool success = _bookService.AddBook(newBook);
            AddBookPopup.IsOpen = false;
            if (success)
            {
                MessageBox.Show("Book added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                ResetFilter_Click(null, null); // Refresh book list
            }
            else
            {
                MessageBox.Show("Failed to add book.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                AddBookPopup.IsOpen = true;
            }
        }

        private void CancelAddBook_Click(object sender, RoutedEventArgs e)
        {
            AddBookPopup.IsOpen = false;
        }

        private void Image_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Book selectedBook && !string.IsNullOrEmpty(selectedBook.ImageUrl))
            {
                var imageWindow = new Window
                {
                    Title = "Image",
                    Width = 400,
                    Height = 500,
                    Content = new Image
                    {
                        Source = new BitmapImage(new Uri(selectedBook.ImageUrl, UriKind.RelativeOrAbsolute)),
                        Stretch = Stretch.Uniform
                    }
                };

                imageWindow.ShowDialog();
            }
        }
    }

}