using BookLibrary.Common;

namespace BookLibrary.DataAccess.Entities;

public class Book : IAuditableEntity
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; }
    public required string Isbn { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required string Description { get; set; }

    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;

    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();

    public required string CreatedBy { get; set; }
    public DateTime CreatedUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
