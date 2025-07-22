using System;
using System.Collections.Generic;

namespace DataAccess;

public partial class Book
{
    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    public string? Author { get; set; }

    public int Quantity { get; set; }

    public int? PublishYear { get; set; }

    public string? ImageUrl { get; set; }

    public string? Status { get; set; }

    public int? CategoryId { get; set; }

    public int? PublisherId { get; set; }

    public virtual ICollection<BorrowDetail> BorrowDetails { get; set; } = new List<BorrowDetail>();

    public virtual BookCategory? Category { get; set; }

    public virtual Publisher? Publisher { get; set; }
}
