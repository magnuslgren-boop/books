using BookLibrary.Domain.Contracts;

namespace BookLibrary.DataAccess.Repositories;

public interface ILoanRepository
{
    Task<LoanDto> BorrowAsync(Guid bookId, int userId, CancellationToken cancellationToken);
    Task<LoanDto> ReturnAsync(Guid stockItemId, int userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<LoanDto>> GetForUserAsync(int userId, CancellationToken cancellationToken);
}
