using BookLibrary.Common;

namespace BookLibrary.DataAccess.Entities;

public class Loan : IAuditableEntity
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public int StockItemId { get; set; }
    public StockItem StockItem { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public required string CreatedBy { get; set; }
    public DateTime CreatedUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
