using LibraryManagementSystemApi.Application.Users;
using LibraryManagementSystemApi.Domain.Entities;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public interface IUserRepository
{
    Task<(List<User> Items, int TotalCount)> GetAllAsync(UserQueryParameters query, CancellationToken cancellationToken = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    void Update(User user);
    void Remove(User user);
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
}
