using System;
using System.Collections.Generic;

namespace DataAccess;

public partial class Fine
{
    public int FineId { get; set; }

    public int? ReceiptId { get; set; }

    public int? BookId { get; set; }

    public decimal Amount { get; set; }

    public bool? IsPaid { get; set; }

    public virtual BorrowDetail? BorrowDetail { get; set; }
}
