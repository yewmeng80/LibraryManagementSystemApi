using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Domain.Enums;

namespace LibraryManagementSystemApi.Application.Users;

public class UserQueryParameters : PagedQueryParameters
{
    public string? Username { get; set; }
    public string? Email { get; set; }
    public UserRole? Role { get; set; }
}
