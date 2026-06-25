using BookLibrary.Common;

namespace BookLibrary.DataAccess.Entities;

public class Book : IAuditableEntity
{
    public int Id { get; set; }
    public Guid ExternalId { get; set; }
    public string Isbn { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public string Description { get; set; } = null!;

    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;

    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();

    public string CreatedBy { get; set; } = null!;
    public DateTime CreatedUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public byte[] RowVersion { get; set; } = null!;
}
