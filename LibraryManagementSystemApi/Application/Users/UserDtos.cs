using LibraryManagementSystemApi.Domain.Enums;

namespace LibraryManagementSystemApi.Application.Users;

public record UserDto(
    Guid Id,
    string Username,
    string Email,
    UserRole Role,
    Guid CreatedBy,
    DateTime CreatedAtUtc,
    Guid LastModifiedBy,
    DateTime LastModifiedAtUtc);

public record CreateUserDto(string Username, string Email, UserRole Role);

public record UpdateUserDto(string Username, string Email, UserRole Role);
