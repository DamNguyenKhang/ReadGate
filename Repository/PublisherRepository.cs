using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Repository
{
    public class PublisherRepository : GenericRepository<Publisher>, IPublisherRepository
    {
        private readonly LibraryDbContext _context;
        public PublisherRepository(LibraryDbContext context) : base(context) 
        {
            _context = context;
        }

        public List<Publisher> FindAll() => base.FindAll();
    }
}
