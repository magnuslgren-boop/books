using BookLibrary.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLibrary.DataAccess.Configurations;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("Loan");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.StartDate).IsRequired();
        builder.Property(e => e.ExpireDate).IsRequired();

        builder.HasOne(e => e.StockItem)
            .WithMany(s => s.Loans)
            .HasForeignKey(e => e.StockItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ConfigureAudit();
    }
}
