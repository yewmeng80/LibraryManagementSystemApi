using LibraryManagementSystemApi.Application.Users;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    public async Task<(List<User> Items, int TotalCount)> GetAllAsync(UserQueryParameters query, CancellationToken cancellationToken = default)
    {
        var users = dbContext.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Username))
        {
            users = users.Where(u => u.Username.Contains(query.Username));
        }

        if (!string.IsNullOrWhiteSpace(query.Email))
        {
            users = users.Where(u => u.Email.Contains(query.Email));
        }

        if (query.Role.HasValue)
        {
            users = users.Where(u => u.Role == query.Role.Value);
        }

        var totalCount = await users.CountAsync(cancellationToken);
        var items = await users
            .OrderBy(u => u.Username)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        await dbContext.Users.AddAsync(user, cancellationToken);

    public void Update(User user) => dbContext.Users.Update(user);

    public void Remove(User user) => dbContext.Users.Remove(user);

    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.SaveChangesAsync(cancellationToken) >= 0;
}
