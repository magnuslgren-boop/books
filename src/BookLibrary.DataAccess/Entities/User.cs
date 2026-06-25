using BookLibrary.Common;

namespace BookLibrary.DataAccess.Entities;

public class User : IAuditableEntity
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;
    public DateTime CreatedUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public byte[] RowVersion { get; set; } = null!;
}
