using LibraryManagementSystemApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystemApi.Infrastructure.Persistence.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.FullName).IsRequired().HasMaxLength(200);
        builder.Property(m => m.Email).IsRequired().HasMaxLength(256);
        builder.Property(m => m.MembershipNo).IsRequired().HasMaxLength(50);
        builder.Property(m => m.CreatedBy).IsRequired();
        builder.Property(m => m.CreatedAtUtc).IsRequired();
        builder.Property(m => m.LastModifiedBy).IsRequired();
        builder.Property(m => m.LastModifiedAtUtc).IsRequired();
        builder.Property(m => m.IsDeleted).IsRequired().HasColumnType("bit").HasDefaultValue(false);

        builder.HasIndex(m => m.Email).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(m => m.MembershipNo).IsUnique().HasFilter("[IsDeleted] = 0");

        builder.HasQueryFilter(m => !m.IsDeleted);
    }
}
