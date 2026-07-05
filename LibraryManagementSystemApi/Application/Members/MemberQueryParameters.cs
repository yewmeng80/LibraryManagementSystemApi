using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.Members;

public class MemberQueryParameters : PagedQueryParameters
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? MembershipNo { get; set; }
}
