using LibraryManagementSystemApi.Domain.Common;
using LibraryManagementSystemApi.Domain.Enums;

namespace LibraryManagementSystemApi.Domain.Entities;

public class BookCopy : BaseEntity
{
    public Guid LibraryId { get; set; }
    public Library Library { get; set; } = null!;

    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;

    public string Barcode { get; set; } = string.Empty;
    public BookCopyStatus Status { get; set; } = BookCopyStatus.Available;

    public ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();
}
