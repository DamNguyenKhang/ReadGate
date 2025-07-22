using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repository
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        private readonly LibraryDbContext _context;
        public BookRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public List<Book> FindAllWithDetails()
        {
            return _context.Books
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .ToList();
        }
        public List<Book> FindAll() => base.FindAll();
        public List<Book> FindAll(Expression<Func<Book, bool>> predicate) => base.FindAll(predicate);
        public int FindTotalBook() => _context.Books.Sum(b => b.Quantity);
        public int FindTotalBorrowedBook() => _context.BorrowDetails.Where(bd => bd.Status == BorrowStatus.Borrowed).Sum(bd => (int?)bd.Quantity) ?? 0;
        public int FindTotalOverdueBook() => _context.BorrowDetails.Where(bd => bd.Status == BorrowStatus.Overdue).Sum(bd => (int?)bd.Quantity) ?? 0;
        public int FindTotalBorrowedQuantityThisMonth()
        {
            var current = DateTime.Now;
            return _context.BorrowReceipts
                .Where(br => br.BorrowDate.Month == current.Month && br.BorrowDate.Year == current.Year)
                .SelectMany(br => br.BorrowDetails)
                .Where(bd => bd.Status == BorrowStatus.Borrowed)
                .Sum(bd => (int?)bd.Quantity) ?? 0;
        }

        public int FindTotalReturnedQuantityThisMonth()
        {
            var current = DateTime.Now;
            return _context.BorrowDetails
                    .Where(bd => bd.ReturnDate.HasValue &&
                                 bd.ReturnDate.Value.Month == current.Month &&
                                 bd.ReturnDate.Value.Year == current.Year &&
                                 bd.Status == BorrowStatus.Returned)
                    .Sum(bd => (int?)bd.Quantity) ?? 0;
        }


        
    

    public Book? GetById(int bookId)
        {
            return _context.Books
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .FirstOrDefault(b => b.BookId == bookId);
        }


        public Book FindById(int id)
        {
            return _context.Books.FirstOrDefault(b => b.BookId == id);
        }

        public bool SoftDelete(int bookId)
        {
            var book = _context.Books.Find(bookId);
            if (book == null) return false;
            book.Status = "UNAVAILABLE";
            _context.SaveChanges();
            return true;
        }
        public bool Restore(int bookId)
        {
            var book = _context.Books.Find(bookId);
            if (book == null) return false;
            book.Status = "AVAILABLE";
            _context.SaveChanges();
            return true;

        }

        public bool AddBook(Book book)
        {

            return base.Add(book);
        }
        public bool UpdateBook(Book book)
        {
            return base.Update(book);
        }
        public bool IsBookTitleUnique(string title)
        {
            return !_context.Books.Any(b => b.Title.ToLower() == title.ToLower());
        }
    }
}
