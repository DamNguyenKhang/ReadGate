using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Repository
{
    public interface IBorrowReceiptRepository
    {
        void Add(BorrowReceipt receipt);
        List<BorrowReceipt> GetByUserId(int userId);
    }
}
