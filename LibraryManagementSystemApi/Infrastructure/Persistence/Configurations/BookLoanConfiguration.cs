using LibraryManagementSystemApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystemApi.Infrastructure.Persistence.Configurations;

public class BookLoanConfiguration : IEntityTypeConfiguration<BookLoan>
{
    public void Configure(EntityTypeBuilder<BookLoan> builder)
    {
        builder.ToTable("BookLoans");
        builder.HasKey(bl => bl.Id);
        builder.Property(bl => bl.LoanDate).IsRequired();
        builder.Property(bl => bl.DueDate).IsRequired();
        builder.Property(bl => bl.ReturnedAtUtc);
        builder.Property(bl => bl.CreatedBy).IsRequired();
        builder.Property(bl => bl.CreatedAtUtc).IsRequired();
        builder.Property(bl => bl.LastModifiedBy).IsRequired();
        builder.Property(bl => bl.LastModifiedAtUtc).IsRequired();
        builder.Property(bl => bl.IsDeleted).IsRequired().HasColumnType("bit").HasDefaultValue(false);

        builder.HasOne(bl => bl.Member)
            .WithMany(m => m.BookLoans)
            .HasForeignKey(bl => bl.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(bl => bl.BookCopy)
            .WithMany(bc => bc.BookLoans)
            .HasForeignKey(bl => bl.BookCopyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(bl => !bl.IsDeleted);
    }
}
