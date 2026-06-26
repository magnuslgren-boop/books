using BookLibrary.Common;

namespace BookLibrary.DataAccess.Entities;

public class Genre : IAuditableEntity
{
    public int Id { get; set; }
    public required string Description { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();

    public required string CreatedBy { get; set; }
    public DateTime CreatedUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
