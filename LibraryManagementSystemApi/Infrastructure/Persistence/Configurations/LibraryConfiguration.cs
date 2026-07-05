using LibraryManagementSystemApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystemApi.Infrastructure.Persistence.Configurations;

public class LibraryConfiguration : IEntityTypeConfiguration<Library>
{
    public void Configure(EntityTypeBuilder<Library> builder)
    {
        builder.ToTable("Libraries");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Name).IsRequired().HasMaxLength(200);
        builder.Property(l => l.Address).IsRequired().HasMaxLength(300);
        builder.Property(l => l.Phone).IsRequired().HasMaxLength(30);
        builder.Property(l => l.CreatedBy).IsRequired();
        builder.Property(l => l.CreatedAtUtc).IsRequired();
        builder.Property(l => l.LastModifiedBy).IsRequired();
        builder.Property(l => l.LastModifiedAtUtc).IsRequired();
        builder.Property(l => l.IsDeleted).IsRequired().HasColumnType("bit").HasDefaultValue(false);
        builder.HasQueryFilter(l => !l.IsDeleted);
    }
}
