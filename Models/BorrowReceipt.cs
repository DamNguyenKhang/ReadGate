using System;
using System.Collections.Generic;

namespace DataAccess;

public partial class BorrowReceipt
{
    public int ReceiptId { get; set; }

    public int? UserId { get; set; }

    public DateOnly BorrowDate { get; set; }

    public DateOnly DueDate { get; set; }

    public virtual ICollection<BorrowDetail> BorrowDetails { get; set; } = new List<BorrowDetail>();

    public virtual User? User { get; set; }
}
