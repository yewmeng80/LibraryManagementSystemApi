using LibraryManagementSystemApi.Domain.Common;
using LibraryManagementSystemApi.Domain.Enums;

namespace LibraryManagementSystemApi.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}
