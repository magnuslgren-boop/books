using BookLibrary.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLibrary.DataAccess.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Book");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.ExternalId).IsRequired();
        builder.HasIndex(e => e.ExternalId).IsUnique();

        builder.Property(e => e.Isbn).HasMaxLength(32).IsRequired();
        builder.Property(e => e.Title).HasMaxLength(400).IsRequired();
        builder.Property(e => e.Author).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(4000).IsRequired();

        builder.HasOne(e => e.Genre)
            .WithMany(g => g.Books)
            .HasForeignKey(e => e.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ConfigureAudit();
    }
}
