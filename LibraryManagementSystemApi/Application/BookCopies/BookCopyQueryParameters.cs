using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Domain.Enums;

namespace LibraryManagementSystemApi.Application.BookCopies;

public class BookCopyQueryParameters : PagedQueryParameters
{
    public Guid? LibraryId { get; set; }
    public Guid? BookId { get; set; }
    public BookCopyStatus? Status { get; set; }
}
