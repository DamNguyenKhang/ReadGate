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

        public List<Book> GetAllBook(int? categoryId, int? publisherId, int? yearFrom, int? yearTo, string? searchText = null)
        {
            return _bookRepository.FindAll(b =>
                (!categoryId.HasValue || b.CategoryId == categoryId) &&
                (!publisherId.HasValue || b.PublisherId == publisherId) &&
                (!yearFrom.HasValue || b.PublishYear >= yearFrom) &&
                (!yearTo.HasValue || b.PublishYear <= yearTo) &&
                (string.IsNullOrEmpty(searchText) || b.Title.ToLower().Contains(searchText.ToLower()))
            );
        }



        public List<BookCategory> GetBookCategories()
        {
            // Giả định có repository hoặc DbContext để lấy danh mục
            return new List<BookCategory>
            {
                new BookCategory { CategoryId = 1, CategoryName = "Fiction" },
                new BookCategory { CategoryId = 2, CategoryName = "Non-Fiction" }
                // Thêm logic thật
            };
        }

        public List<Publisher> GetAllPublisher()
        {
            // Giả định có repository hoặc DbContext
            return new List<Publisher>
            {
                new Publisher { PublisherId = 1, PublisherName = "NXB Kim Đồng" },
                new Publisher { PublisherId = 2, PublisherName = "NXB Trẻ" }
                // Thêm logic thật
            };
        }

        public List<Book> GetAllBookWithDetails()
        {
            // Giả định IBookRepository.FindAll() hỗ trợ eager loading (Include Category, Publisher)
            // Nếu không, bạn cần sửa repository để Include Category và Publisher
            var books = _bookRepository.FindAllWithDetails(); // Hàm giả định, cần implement trong repository
            return books;
        }

        public Book GetBookById(int id) => _bookRepository.FindById(id);

    }
}
