using DataAccess;
using Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Service
{
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowReceiptRepository _borrowReceiptRepository;
        private readonly IBorrowDetailRepository _borrowDetailRepository;
        private readonly IBookRepository _bookRepository;

        public BorrowService(
            IBorrowReceiptRepository borrowReceiptRepository,
            IBorrowDetailRepository borrowDetailRepository,
            IBookRepository bookRepository)
        {
            _borrowReceiptRepository = borrowReceiptRepository;
            _borrowDetailRepository = borrowDetailRepository;
            _bookRepository = bookRepository;
        }

        public void BorrowBooks(int userId, List<int> bookIds)
        {
            // Validate books
            var books = _bookRepository.FindAll(b => bookIds.Contains(b.BookId));
            foreach (var book in books)
            {
                if (book.Status == "Unavailable" || book.Quantity < 1)
                {
                    throw new Exception($"Sách {book.Title} không khả dụng hoặc đã hết.");
                }
            }

            // Create BorrowReceipt
            var receipt = new BorrowReceipt
            {
                UserId = userId,
                BorrowDate = DateOnly.FromDateTime(DateTime.Now),
                DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(15)),
                BorrowDetails = new List<BorrowDetail>()
            };

            // Create BorrowDetails and update Book.Quantity
            foreach (var bookId in bookIds)
            {
                var book = books.First(b => b.BookId == bookId);
                receipt.BorrowDetails.Add(new BorrowDetail
                {
                    BookId = bookId,
                    Quantity = 1,
                    ReturnDate = null,
                    FineAmount = null,
                    IsPaid = false,
                    Status = BorrowStatus.Borrowed
                });

                book.Quantity -= 1;
                _bookRepository.UpdateBook(book);
            }

            // Save to database
            _borrowReceiptRepository.Add(receipt);
        }

        public List<BorrowReceipt> GetUserBorrowHistory(int userId)
        {
            return _borrowReceiptRepository.GetByUserId(userId);
        }
    }
}