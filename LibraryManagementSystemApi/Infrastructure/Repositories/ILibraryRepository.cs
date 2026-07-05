using LibraryManagementSystemApi.Application.Libraries;
using LibraryManagementSystemApi.Domain.Entities;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public interface ILibraryRepository
{
    Task<(List<Library> Items, int TotalCount)> GetAllAsync(LibraryQueryParameters query, CancellationToken cancellationToken = default);
    Task<Library?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Library library, CancellationToken cancellationToken = default);
    void Update(Library library);
    void Remove(Library library);
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
}
