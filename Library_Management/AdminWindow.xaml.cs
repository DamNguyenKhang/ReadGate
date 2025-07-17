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

namespace View
{
    /// <summary>
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        private readonly BookService _bookService;
        private readonly UserService _userService;

        public ObservableCollection<Book> Books { get; set; } = new();
        public ObservableCollection<BookCategory> Categories { get; set; } = new();
        public ObservableCollection<Publisher> Publishers { get; set; } 
        public int SelectedCategoryId { get; set; }
        public int SelectedPublisherId { get; set; }
        public AdminWindow(UserService userService, BookService bookService)
        {
            _userService = userService;
            _bookService = bookService;
            InitializeComponent();
            LoadBooks();
            LoadCategoies();
            LoadPublishers();
            DataContext = this;
        }


        private void LoadBooks(
            int? categoryId = null,
            int? publisherId = null,
            int? yearFrom = null,
            int? yearTo = null,
            string? searchText = null
            )
        {
            var books = _bookService.GetAllBook(categoryId, publisherId, yearFrom, yearTo, searchText);
            Books = new ObservableCollection<Book>(books);
            dgBooks.ItemsSource = Books;
        }


        private void LoadCategoies()
        {
            var categories = _bookService.GetBookCategories();
            Categories = new ObservableCollection<BookCategory>(categories);
        }

        private void LoadPublishers()
        {
            var publisher = _bookService.GetAllPublisher();
            Publishers = new ObservableCollection<Publisher>(publisher);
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


        private void Search_Click(object sender, RoutedEventArgs e)
        {
            int? categoryId = cmbFilterCategory.SelectedValue as int?;
            int? publisherId = cmbFilterPublisher.SelectedValue as int?;

            int? yearFrom = int.TryParse(txtYearFrom.Text, out int yf) ? yf : null;
            int? yearTo = int.TryParse(txtYearTo.Text, out int yt) ? yt : null;
            
            string? searchText = txtSearch.Text.Trim();
            
            LoadBooks(categoryId, publisherId, yearFrom, yearTo, searchText);
        }
    }
}
