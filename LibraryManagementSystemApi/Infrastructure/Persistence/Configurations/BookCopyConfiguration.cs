using LibraryManagementSystemApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystemApi.Infrastructure.Persistence.Configurations;

public class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
{
    public void Configure(EntityTypeBuilder<BookCopy> builder)
    {
        builder.ToTable("BookCopies");
        builder.HasKey(bc => bc.Id);
        builder.Property(bc => bc.Barcode).IsRequired().HasMaxLength(50);
        builder.Property(bc => bc.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(bc => bc.CreatedBy).IsRequired();
        builder.Property(bc => bc.CreatedAtUtc).IsRequired();
        builder.Property(bc => bc.LastModifiedBy).IsRequired();
        builder.Property(bc => bc.LastModifiedAtUtc).IsRequired();
        builder.Property(bc => bc.IsDeleted).IsRequired().HasColumnType("bit").HasDefaultValue(false);

        builder.HasIndex(bc => bc.Barcode).IsUnique().HasFilter("[IsDeleted] = 0");

        builder.HasOne(bc => bc.Library)
            .WithMany(l => l.BookCopies)
            .HasForeignKey(bc => bc.LibraryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(bc => bc.Book)
            .WithMany(b => b.BookCopies)
            .HasForeignKey(bc => bc.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(bc => !bc.IsDeleted);
    }
}
