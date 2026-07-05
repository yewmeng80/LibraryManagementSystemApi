using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.Libraries;

public class LibraryQueryParameters : PagedQueryParameters
{
    public string? Name { get; set; }
}
