using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using Microsoft.EntityFrameworkCore;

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
        
    

    public Book? GetById(int bookId)
        {
            return _context.Books
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .FirstOrDefault(b => b.BookId == bookId);
        }

        public void UpdateBook(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public Book FindById(int id)
        {
            return _context.Books.FirstOrDefault(b => b.BookId == id);
        }
    }
}
