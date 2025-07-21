using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Repository
{
    public interface IBorrowDetailRepository
    {
        void Add(BorrowDetail detail);
        List<BorrowDetail> GetByReceiptId(int receiptId);
    }
}
