namespace BookLibrary.Domain.Contracts;

public record LoanDto(
    Guid BookId,
    string BookTitle,
    string Author,
    Guid StockItemId,
    DateTime StartDate,
    DateTime ExpireDate,
    DateTime? ReturnDate);
