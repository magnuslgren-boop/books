using BookLibrary.DataAccess.Repositories;
using BookLibrary.Domain.Contracts;

namespace BookLibrary.Domain;

public class BookCatalogService(IBookRepository bookRepository) : IBookCatalogService
{
    private const int RelatedTake = 5;
    private const int TopListTake = 10;

    public Task<IReadOnlyList<BookSummaryDto>> ListAsync(CancellationToken cancellationToken) =>
        bookRepository.ListAsync(cancellationToken);

    public Task<IReadOnlyList<BookSummaryDto>> SearchAsync(string queryString, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queryString);
        return bookRepository.SearchAsync(queryString, cancellationToken);
    }

    public Task<BookSummaryDto> GetDetailsAsync(Guid bookId, CancellationToken cancellationToken) =>
        bookRepository.GetDetailsAsync(bookId, cancellationToken);

    public Task<IReadOnlyList<BookSummaryDto>> GetRelatedAsync(Guid bookId, CancellationToken cancellationToken) =>
        bookRepository.GetRelatedAsync(bookId, RelatedTake, cancellationToken);

    public Task<IReadOnlyList<BookSummaryDto>> GetTopListAsync(CancellationToken cancellationToken) =>
        bookRepository.GetTopListAsync(TopListTake, cancellationToken);
}
