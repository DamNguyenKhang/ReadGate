using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public partial class LibraryDbContext : DbContext
{
    public LibraryDbContext()
    {
    }

    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<BookCategory> BookCategories { get; set; }

    public virtual DbSet<BorrowDetail> BorrowDetails { get; set; }

    public virtual DbSet<BorrowReceipt> BorrowReceipts { get; set; }

    public virtual DbSet<Fine> Fines { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DELLG15;Initial Catalog=LibraryManagement;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId).HasName("PK__Books__3DE0C2078B204838");

            entity.Property(e => e.Author).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.Category).WithMany(p => p.Books)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__Books__CategoryI__398D8EEE");
        });

        modelBuilder.Entity<BookCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__BookCate__19093A0BD7DCD080");

            entity.Property(e => e.CategoryName).HasMaxLength(100);
        });

        modelBuilder.Entity<BorrowDetail>(entity =>
        {
            entity.HasKey(e => new { e.ReceiptId, e.BookId }).HasName("PK__BorrowDe__AFD6C8003E82936A");

            entity.HasOne(d => d.Book).WithMany(p => p.BorrowDetails)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BorrowDet__BookI__4316F928");

            entity.HasOne(d => d.Receipt).WithMany(p => p.BorrowDetails)
                .HasForeignKey(d => d.ReceiptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BorrowDet__Recei__4222D4EF");
        });

        modelBuilder.Entity<BorrowReceipt>(entity =>
        {
            entity.HasKey(e => e.ReceiptId).HasName("PK__BorrowRe__CC08C420D8695CBF");

            entity.HasOne(d => d.User).WithMany(p => p.BorrowReceipts)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__BorrowRec__UserI__3F466844");
        });

        modelBuilder.Entity<Fine>(entity =>
        {
            entity.HasKey(e => e.FineId).HasName("PK__Fines__9D4A9B2CA8A458E9");

            entity.Property(e => e.Amount).HasColumnType("money");
            entity.Property(e => e.IsPaid).HasDefaultValue(false);

            entity.HasOne(d => d.BorrowDetail).WithMany(p => p.Fines)
                .HasForeignKey(d => new { d.ReceiptId, d.BookId })
                .HasConstraintName("FK__Fines__46E78A0C");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C93BC929A");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534FAC5B343").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
