using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Repositories;

namespace LibraryManagementSystemApi.Application.Users;

public class UserService(IUserRepository repository) : IUserService
{
    public async Task<PagedResult<UserDto>> GetAllAsync(UserQueryParameters query, CancellationToken cancellationToken = default)
    {
        var (users, totalCount) = await repository.GetAllAsync(query, cancellationToken);
        return new PagedResult<UserDto>(users.Select(ToDto).ToList(), totalCount, query.Page, query.PageSize);
    }

    public async Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : ToDto(user);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
    {
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            Role = dto.Role
        };

        await repository.AddAsync(user, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return ToDto(user);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken cancellationToken = default)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return false;
        }

        user.Username = dto.Username;
        user.Email = dto.Email;
        user.Role = dto.Role;

        repository.Update(user);
        return await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return false;
        }

        repository.Remove(user);
        return await repository.SaveChangesAsync(cancellationToken);
    }

    private static UserDto ToDto(User user) =>
        new(user.Id, user.Username, user.Email, user.Role, user.CreatedBy, user.CreatedAtUtc, user.LastModifiedBy, user.LastModifiedAtUtc);
}
