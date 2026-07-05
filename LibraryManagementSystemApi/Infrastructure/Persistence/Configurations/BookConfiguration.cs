using LibraryManagementSystemApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystemApi.Infrastructure.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Title).IsRequired().HasMaxLength(300);
        builder.Property(b => b.Author).IsRequired().HasMaxLength(200);
        builder.Property(b => b.Isbn).IsRequired().HasMaxLength(20);
        builder.Property(b => b.CreatedBy).IsRequired();
        builder.Property(b => b.CreatedAtUtc).IsRequired();
        builder.Property(b => b.LastModifiedBy).IsRequired();
        builder.Property(b => b.LastModifiedAtUtc).IsRequired();
        builder.Property(b => b.IsDeleted).IsRequired().HasColumnType("bit").HasDefaultValue(false);
        builder.HasIndex(b => b.Isbn).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasQueryFilter(b => !b.IsDeleted);
    }
}
