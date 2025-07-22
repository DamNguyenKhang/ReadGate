using System;
using System.Collections.Generic;
using Models;

namespace DataAccess;

public partial class BorrowDetail
{
    public int ReceiptId { get; set; }

    public int BookId { get; set; }

    public int Quantity { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public decimal? FineAmount { get; set; }

    public bool? IsPaid { get; set; }

    public BorrowStatus? Status { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual BorrowReceipt Receipt { get; set; } = null!;
}

