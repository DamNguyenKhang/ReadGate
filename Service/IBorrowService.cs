using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Service
{
    public interface IBorrowService
    {
        void BorrowBooks(int userId, List<int> bookIds);
        List<BorrowReceipt> GetUserBorrowHistory(int userId);
    }
}
