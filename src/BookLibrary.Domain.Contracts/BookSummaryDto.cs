namespace BookLibrary.Domain.Contracts;

public record BookSummaryDto(
    Guid Id,
    string Isbn,
    string Title,
    string Author,
    string Description,
    string Genre,
    int AvailableCount,
    int BorrowedCount,
    double? EstimatedReadDays);
