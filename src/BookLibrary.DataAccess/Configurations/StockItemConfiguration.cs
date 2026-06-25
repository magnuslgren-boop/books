using BookLibrary.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLibrary.DataAccess.Configurations;

public class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("StockItem");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.ExternalId).IsRequired();
        builder.HasIndex(e => e.ExternalId).IsUnique();

        builder.Property(e => e.BarCode).HasMaxLength(64).IsRequired();
        builder.Property(e => e.Available).IsRequired();

        builder.HasOne(e => e.Book)
            .WithMany(b => b.StockItems)
            .HasForeignKey(e => e.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ConfigureAudit();
    }
}
