using BookLibrary.Common;
using BookLibrary.DataAccess.Repositories;
using BookLibrary.Domain.Contracts;

namespace BookLibrary.Domain;

public class LoanService(ILoanRepository loanRepository, IBusinessContext businessContext) : ILoanService
{
    public Task<LoanDto> BorrowAsync(Guid bookId, CancellationToken cancellationToken) =>
        loanRepository.BorrowAsync(bookId, businessContext.UserId, cancellationToken);

    public Task<LoanDto> ReturnAsync(Guid stockItemId, CancellationToken cancellationToken) =>
        loanRepository.ReturnAsync(stockItemId, businessContext.UserId, cancellationToken);

    public Task<IReadOnlyList<LoanDto>> GetMyLoansAsync(CancellationToken cancellationToken) =>
        loanRepository.GetForUserAsync(businessContext.UserId, cancellationToken);
}
