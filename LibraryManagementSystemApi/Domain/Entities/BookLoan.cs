using LibraryManagementSystemApi.Domain.Common;

namespace LibraryManagementSystemApi.Domain.Entities;

public class BookLoan : BaseEntity
{
    public Guid MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public Guid BookCopyId { get; set; }
    public BookCopy BookCopy { get; set; } = null!;

    public DateTime LoanDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAtUtc { get; set; }
}
