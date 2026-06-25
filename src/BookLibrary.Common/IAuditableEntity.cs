namespace BookLibrary.Common;

public interface IAuditableEntity
{
    string CreatedBy { get; set; }
    DateTime CreatedUtc { get; set; }
    string? UpdatedBy { get; set; }
    DateTime? UpdatedUtc { get; set; }
    byte[] RowVersion { get; set; }
}
