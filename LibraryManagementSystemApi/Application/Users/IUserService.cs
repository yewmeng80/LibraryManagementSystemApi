using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.Users;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetAllAsync(UserQueryParameters query, CancellationToken cancellationToken = default);
    Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
