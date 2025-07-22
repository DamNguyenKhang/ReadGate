using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using Repository;

namespace Service
{
    public class BookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IBookCategoryRepository _bookCategoryRepository;
        private readonly IPublisherRepository _publisherRepository;


        public BookService(IBookRepository bookRepository, IBookCategoryRepository bookCategoryRepository, IPublisherRepository publisherRepository) 
        {
            _bookRepository = bookRepository;
            _bookCategoryRepository = bookCategoryRepository;
            _publisherRepository = publisherRepository;
        }

        public List<Book> GetAllBook() => _bookRepository.FindAll();

        public List<Book> GetAllBook(int? categoryId, int? publisherId, int? yearFrom, int? yearTo, string? searchText = null, string? status = null)
        {
            return _bookRepository.FindAll(b =>
                (!categoryId.HasValue || b.CategoryId == categoryId) &&
                (!publisherId.HasValue || b.PublisherId == publisherId) &&
                (!yearFrom.HasValue || b.PublishYear >= yearFrom) &&
                (!yearTo.HasValue || b.PublishYear <= yearTo) &&
                (string.IsNullOrEmpty(searchText) || b.Title.ToLower().Contains(searchText.ToLower())) &&
                (status == null || (b.Status != null && b.Status.ToLower() == status.ToLower()))

            );
        }


        public int GetTotalBook() => _bookRepository.FindTotalBook();

        public int GetTotalBorrowedBook() => _bookRepository.FindTotalBorrowedBook();
        public int GetTotalAvailableBook() => _bookRepository.FindTotalBook() - _bookRepository.FindTotalBorrowedBook();
        public int GetTotalOverdueBook() => _bookRepository.FindTotalOverdueBook();
        public List<BookCategory> GetBookCategories() => _bookCategoryRepository.FindAll();

        public List<Publisher> GetAllPublisher() => _publisherRepository.FindAll();
        public int GetTotalBorrowedQuantityThisMonth() => _bookRepository.FindTotalBorrowedQuantityThisMonth();
        public int GetTotalReturnedQuantityThisMonth() => _bookRepository.FindTotalReturnedQuantityThisMonth();

        public List<Book> GetAllBookWithDetails()
        {
            // Giả định IBookRepository.FindAll() hỗ trợ eager loading (Include Category, Publisher)
            // Nếu không, bạn cần sửa repository để Include Category và Publisher
            var books = _bookRepository.FindAllWithDetails(); // Hàm giả định, cần implement trong repository
            return books;
        }

        public Book GetBookById(int id) => _bookRepository.FindById(id);

        public bool SoftDeleteBook(int bookId) => _bookRepository.SoftDelete(bookId);
        public bool RestoreBook(int bookId) => _bookRepository.Restore(bookId);

        public bool AddBook(Book book)
        {

            return _bookRepository.AddBook(book);
        }

        public bool UpdateBook(Book book)
        {

            return _bookRepository.UpdateBook(book);
        }
        public bool IsBookTitleUnique(string title)
        {
            return _bookRepository.IsBookTitleUnique(title);
        }

    }
}
