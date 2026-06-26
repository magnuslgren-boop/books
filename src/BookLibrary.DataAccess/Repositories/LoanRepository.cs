using BookLibrary.Common;
using BookLibrary.DataAccess.Entities;
using BookLibrary.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.DataAccess.Repositories;

public class LoanRepository(ILibraryDbContext dbContext) : ILoanRepository
{
    private const int LoanPeriodDays = 21;

    public async Task<LoanDto> BorrowAsync(Guid bookId, int userId, CancellationToken cancellationToken)
    {
        var stockItem = await dbContext.StockItems
            .Include(s => s.Book)
            .Where(s => s.Book.ExternalId == bookId && s.Available)
            .FirstOrDefaultAsync(cancellationToken);

        if (stockItem is null)
        {
            throw new ArgumentException($"No available copy of book '{bookId}' to borrow.");
        }

        stockItem.Available = false;

        var loan = new Loan
        {
            StockItem = stockItem,
            UserId = userId,
            StartDate = DateTime.UtcNow,
            ExpireDate = DateTime.UtcNow.AddDays(LoanPeriodDays),
            CreatedBy = string.Empty
        };
        dbContext.Loans.Add(loan);

        return ToDto(loan, stockItem);
    }

    public async Task<LoanDto> ReturnAsync(Guid stockItemId, int userId, CancellationToken cancellationToken)
    {
        var loan = await dbContext.Loans
            .Include(l => l.StockItem).ThenInclude(s => s.Book)
            .Where(l => l.StockItem.ExternalId == stockItemId && l.UserId == userId && l.ReturnDate == null)
            .FirstOrDefaultAsync(cancellationToken);

        if (loan is null)
        {
            throw new ArgumentException($"No active loan found for stock item '{stockItemId}'.");
        }

        loan.ReturnDate = DateTime.UtcNow;
        loan.StockItem.Available = true;

        return ToDto(loan, loan.StockItem);
    }

    public async Task<IReadOnlyList<LoanDto>> GetForUserAsync(int userId, CancellationToken cancellationToken) =>
        await dbContext.Loans
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.StartDate)
            .Select(l => new LoanDto(l.StockItem.Book.ExternalId, l.StockItem.Book.Title, l.StockItem.Book.Author, l.StockItem.ExternalId, l.StartDate, l.ExpireDate, l.ReturnDate))
            .ToListAsync(cancellationToken);

    private static LoanDto ToDto(Loan loan, StockItem stockItem) =>
        new(stockItem.Book.ExternalId, stockItem.Book.Title, stockItem.Book.Author, stockItem.ExternalId, loan.StartDate, loan.ExpireDate, loan.ReturnDate);
}
