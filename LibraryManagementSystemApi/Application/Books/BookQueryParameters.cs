using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.Books;

public class BookQueryParameters : PagedQueryParameters
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? Isbn { get; set; }
}
