using BookLibrary.Domain.Contracts;

namespace BookLibrary.DataAccess.Repositories;

public interface IBookRepository
{
    Task<IReadOnlyList<BookSummaryDto>> ListAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<BookSummaryDto>> SearchAsync(string queryString, CancellationToken cancellationToken);
    Task<BookSummaryDto> GetDetailsAsync(Guid bookId, CancellationToken cancellationToken);
    Task<IReadOnlyList<BookSummaryDto>> GetRelatedAsync(Guid bookId, int take, CancellationToken cancellationToken);
    Task<IReadOnlyList<BookSummaryDto>> GetTopListAsync(int take, CancellationToken cancellationToken);
}
