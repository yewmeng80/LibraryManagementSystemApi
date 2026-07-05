using LibraryManagementSystemApi.Application.Books;
using LibraryManagementSystemApi.Domain.Entities;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public interface IBookRepository
{
    Task<(List<Book> Items, int TotalCount)> GetAllAsync(BookQueryParameters query, CancellationToken cancellationToken = default);
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Book book, CancellationToken cancellationToken = default);
    void Update(Book book);
    void Remove(Book book);
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
}
