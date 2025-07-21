using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class BorrowDetailRepository : IBorrowDetailRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowDetailRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public void Add(BorrowDetail detail)
        {
            _context.BorrowDetails.Add(detail);
            _context.SaveChanges();
        }

        public List<BorrowDetail> GetByReceiptId(int receiptId)
        {
            return _context.BorrowDetails
                .Include(d => d.Book)
                .Where(d => d.ReceiptId == receiptId)
                .ToList();
        }
    }
}
