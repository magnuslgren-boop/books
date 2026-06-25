using BookLibrary.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLibrary.DataAccess.Configurations;

public static class AuditConfigurationExtensions
{
    public static void ConfigureAudit<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : class, IAuditableEntity
    {
        builder.Property(e => e.CreatedBy).HasMaxLength(256).IsRequired();
        builder.Property(e => e.CreatedUtc).IsRequired();
        builder.Property(e => e.UpdatedBy).HasMaxLength(256);
        builder.Property(e => e.RowVersion).IsRowVersion();
    }
}
