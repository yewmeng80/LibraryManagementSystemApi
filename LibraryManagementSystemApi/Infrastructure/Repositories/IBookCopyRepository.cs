using LibraryManagementSystemApi.Application.BookCopies;
using LibraryManagementSystemApi.Domain.Entities;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public interface IBookCopyRepository
{
    Task<(List<BookCopy> Items, int TotalCount)> GetAllAsync(BookCopyQueryParameters query, CancellationToken cancellationToken = default);
    Task<BookCopy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(BookCopy bookCopy, CancellationToken cancellationToken = default);
    void Update(BookCopy bookCopy);
    void Remove(BookCopy bookCopy);
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
}
