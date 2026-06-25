using BookLibrary.Domain.Contracts;

namespace BookLibrary.Domain;

public interface IBookCatalogService
{
    Task<IReadOnlyList<BookSummaryDto>> ListAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<BookSummaryDto>> SearchAsync(string queryString, CancellationToken cancellationToken);
    Task<BookSummaryDto> GetDetailsAsync(Guid bookId, CancellationToken cancellationToken);
    Task<IReadOnlyList<BookSummaryDto>> GetRelatedAsync(Guid bookId, CancellationToken cancellationToken);
    Task<IReadOnlyList<BookSummaryDto>> GetTopListAsync(CancellationToken cancellationToken);
}
