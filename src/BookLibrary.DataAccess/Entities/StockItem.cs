using BookLibrary.Common;

namespace BookLibrary.DataAccess.Entities;

public class StockItem : IAuditableEntity
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; }
    public required string BarCode { get; set; }
    public bool Available { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    public required string CreatedBy { get; set; }
    public DateTime CreatedUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
