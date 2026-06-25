using BookLibrary.Common;

namespace BookLibrary.DataAccess.Entities;

public class Genre : IAuditableEntity
{
    public int Id { get; set; }
    public string Description { get; set; } = null!;

    public ICollection<Book> Books { get; set; } = new List<Book>();

    public string CreatedBy { get; set; } = null!;
    public DateTime CreatedUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public byte[] RowVersion { get; set; } = null!;
}
