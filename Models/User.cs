using System;
using System.Collections.Generic;

namespace DataAccess;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    public string? Role { get; set; }

    public string? Phone { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<BorrowReceipt> BorrowReceipts { get; set; } = new List<BorrowReceipt>();
}
