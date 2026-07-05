using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.BookLoans;

public class BookLoanQueryParameters : PagedQueryParameters
{
    public Guid? MemberId { get; set; }
    public Guid? BookCopyId { get; set; }
    public bool? IsReturned { get; set; }
}
