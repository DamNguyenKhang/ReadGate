using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class BorrowReceiptRepository : IBorrowReceiptRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowReceiptRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public void Add(BorrowReceipt receipt)
        {
            _context.BorrowReceipts.Add(receipt);
            _context.SaveChanges();
        }

        public List<BorrowReceipt> GetByUserId(int userId)
        {
            return _context.BorrowReceipts
                .Include(r => r.BorrowDetails)
                .ThenInclude(d => d.Book)
                .Where(r => r.UserId == userId)
                .ToList();
        }
    }
}
