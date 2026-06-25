using BookLibrary.DataAccess.Entities;
using BookLibrary.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.DataAccess.Repositories;

public class BookRepository(ILibraryDbContext dbContext) : IBookRepository
{
    public async Task<IReadOnlyList<BookSummaryDto>> ListAsync(CancellationToken cancellationToken) =>
        await ProjectToSummary(dbContext.Books.OrderBy(b => b.Title)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BookSummaryDto>> SearchAsync(string queryString, CancellationToken cancellationToken)
    {
        var query = dbContext.Books
            .Where(b => b.Title.Contains(queryString) || b.Author.Contains(queryString) || b.Isbn.Contains(queryString))
            .OrderBy(b => b.Title);

        return await ProjectToSummary(query).ToListAsync(cancellationToken);
    }

    public async Task<BookSummaryDto> GetDetailsAsync(Guid bookId, CancellationToken cancellationToken)
    {
        var book = await ProjectToSummary(dbContext.Books.Where(b => b.ExternalId == bookId))
            .FirstOrDefaultAsync(cancellationToken);

        return book ?? throw new ArgumentException($"Book '{bookId}' was not found.");
    }

    public async Task<IReadOnlyList<BookSummaryDto>> GetRelatedAsync(Guid bookId, int take, CancellationToken cancellationToken)
    {
        var coBorrowerUserIds = dbContext.Loans
            .Where(l => l.StockItem.Book.ExternalId == bookId)
            .Select(l => l.UserId);

        var query = dbContext.Books
            .Where(b => b.ExternalId != bookId)
            .Where(b => b.StockItems.SelectMany(s => s.Loans).Any(l => coBorrowerUserIds.Contains(l.UserId)))
            .OrderByDescending(b => b.StockItems.SelectMany(s => s.Loans).Count(l => coBorrowerUserIds.Contains(l.UserId)))
            .Take(take);

        return await ProjectToSummary(query).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BookSummaryDto>> GetTopListAsync(int take, CancellationToken cancellationToken)
    {
        var query = dbContext.Books
            .Where(b => b.StockItems.Any(s => s.Loans.Any()))
            .OrderByDescending(b => b.StockItems.SelectMany(s => s.Loans).Count())
            .Take(take);

        return await ProjectToSummary(query).ToListAsync(cancellationToken);
    }

    private static IQueryable<BookSummaryDto> ProjectToSummary(IQueryable<Book> books) =>
        books.Select(b => new BookSummaryDto(
            b.ExternalId,
            b.Isbn,
            b.Title,
            b.Author,
            b.Description,
            b.Genre.Description,
            b.StockItems.Count(s => s.Available),
            b.StockItems.Count(s => !s.Available),
            b.StockItems
                .SelectMany(s => s.Loans)
                .Where(l => l.ReturnDate != null)
                .Select(l => (double?)EF.Functions.DateDiffDay(l.StartDate, l.ReturnDate!.Value))
                .Average()));
}
