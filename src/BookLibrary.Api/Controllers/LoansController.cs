using BookLibrary.Domain;
using BookLibrary.Domain.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Api.Controllers;

[ApiController]
[Route("loans")]
public class LoansController(ILoanService loanService) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<LoanDto>> GetMyLoans(CancellationToken cancellationToken) =>
        await loanService.GetMyLoansAsync(cancellationToken);
}
