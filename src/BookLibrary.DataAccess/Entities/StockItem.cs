using BookLibrary.Common;

namespace BookLibrary.DataAccess.Entities;

public class StockItem : IAuditableEntity
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; }
    public string BarCode { get; set; } = null!;
    public bool Available { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    public string CreatedBy { get; set; } = null!;
    public DateTime CreatedUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public byte[] RowVersion { get; set; } = null!;
}
