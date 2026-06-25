using BookLibrary.Domain.Contracts;

namespace BookLibrary.Domain;

public interface ILoanService
{
    Task<LoanDto> BorrowAsync(Guid bookId, CancellationToken cancellationToken);
    Task<LoanDto> ReturnAsync(Guid stockItemId, CancellationToken cancellationToken);
    Task<IReadOnlyList<LoanDto>> GetMyLoansAsync(CancellationToken cancellationToken);
}
