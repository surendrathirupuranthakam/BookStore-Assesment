using BookStore.Domain.BookAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Persistence.Configurations;

internal sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title).HasMaxLength(500).IsRequired();
        builder.Property(b => b.Author).HasMaxLength(500).IsRequired();
        builder.Property(b => b.Isbn).HasMaxLength(13).IsRequired();
        builder.Property(b => b.CoverUrl).HasMaxLength(500);
        builder.Property(b => b.OpenLibraryKey).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Description).HasMaxLength(4000);


        builder.Property(b => b.Genre).HasConversion<string>().HasMaxLength(30).IsRequired();

        builder.Property(b => b.Price).HasConversion<double>();

        builder.HasIndex(b => b.OpenLibraryKey).IsUnique();
        builder.HasIndex(b => b.Isbn);
        builder.HasIndex(b => b.Genre);
    }
}