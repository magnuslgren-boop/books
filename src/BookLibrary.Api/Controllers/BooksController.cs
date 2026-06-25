using BookLibrary.Domain;
using BookLibrary.Domain.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Api.Controllers;

[ApiController]
[Route("books")]
public class BooksController(IBookCatalogService catalogService, ILoanService loanService) : ControllerBase
{
    [HttpGet("list")]
    public async Task<IReadOnlyList<BookSummaryDto>> List(CancellationToken cancellationToken) =>
        await catalogService.ListAsync(cancellationToken);

    [HttpGet("search")]
    public async Task<IReadOnlyList<BookSummaryDto>> Search([FromQuery] string queryString, CancellationToken cancellationToken) =>
        await catalogService.SearchAsync(queryString, cancellationToken);

    [HttpGet("toplist")]
    public async Task<IReadOnlyList<BookSummaryDto>> TopList(CancellationToken cancellationToken) =>
        await catalogService.GetTopListAsync(cancellationToken);

    [HttpGet("{id:guid}/details")]
    public async Task<BookSummaryDto> Details(Guid id, CancellationToken cancellationToken) =>
        await catalogService.GetDetailsAsync(id, cancellationToken);

    [HttpGet("{id:guid}/related")]
    public async Task<IReadOnlyList<BookSummaryDto>> Related(Guid id, CancellationToken cancellationToken) =>
        await catalogService.GetRelatedAsync(id, cancellationToken);

    [HttpPost("{id:guid}/borrow")]
    public async Task<LoanDto> Borrow(Guid id, CancellationToken cancellationToken) =>
        await loanService.BorrowAsync(id, cancellationToken);

    [HttpPost("{id:guid}/return")]
    public async Task<LoanDto> Return(Guid id, CancellationToken cancellationToken) =>
        await loanService.ReturnAsync(id, cancellationToken);
}
