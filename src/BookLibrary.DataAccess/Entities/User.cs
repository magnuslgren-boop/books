using BookLibrary.Common;

namespace BookLibrary.DataAccess.Entities;

public class User : IAuditableEntity
{
    public int Id { get; set; }
    public required string Email { get; set; }

    public required string CreatedBy { get; set; }
    public DateTime CreatedUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
