using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Repository
{
    public class BookCategoryRepository : GenericRepository<BookCategory>, IBookCategoryRepository
    {
        private readonly LibraryDbContext _context;
        public BookCategoryRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }
        
        public List<BookCategory> FindAll() => base.FindAll();
    }
}
