using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Repository
{
    public interface IBookRepository
    {
        public List<Book> FindAll();
        public List<Book> FindAll(Expression<Func<Book, bool>> predicate);
        public int FindTotalBook();
        public int FindTotalBorrowedBook();
        public int FindTotalBorrowedQuantityThisMonth();
        public int FindTotalReturnedQuantityThisMonth();
        public int FindTotalOverdueBook();

        List<Book> FindAllWithDetails();
        Book GetById(int bookId);

        Book FindById(int id);
        bool SoftDelete(int bookId);
        bool Restore(int bookId);
        bool AddBook(Book book);
        bool UpdateBook(Book book);
        bool IsBookTitleUnique(string title);
    }
}
