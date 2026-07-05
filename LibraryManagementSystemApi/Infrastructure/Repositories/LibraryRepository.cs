using LibraryManagementSystemApi.Application.Libraries;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public class LibraryRepository(ApplicationDbContext dbContext) : ILibraryRepository
{
    public async Task<(List<Library> Items, int TotalCount)> GetAllAsync(LibraryQueryParameters query, CancellationToken cancellationToken = default)
    {
        var libraries = dbContext.Libraries.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            libraries = libraries.Where(l => l.Name.Contains(query.Name));
        }

        var totalCount = await libraries.CountAsync(cancellationToken);
        var items = await libraries
            .OrderBy(l => l.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Library?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Libraries.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

    public async Task AddAsync(Library library, CancellationToken cancellationToken = default) =>
        await dbContext.Libraries.AddAsync(library, cancellationToken);

    public void Update(Library library) => dbContext.Libraries.Update(library);

    public void Remove(Library library) => dbContext.Libraries.Remove(library);

    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.SaveChangesAsync(cancellationToken) >= 0;
}
