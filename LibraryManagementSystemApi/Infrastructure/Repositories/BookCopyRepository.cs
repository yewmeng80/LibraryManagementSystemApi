using LibraryManagementSystemApi.Application.BookCopies;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public class BookCopyRepository(ApplicationDbContext dbContext) : IBookCopyRepository
{
    public async Task<(List<BookCopy> Items, int TotalCount)> GetAllAsync(BookCopyQueryParameters query, CancellationToken cancellationToken = default)
    {
        var bookCopies = dbContext.BookCopies.AsNoTracking().AsQueryable();

        if (query.LibraryId.HasValue)
        {
            bookCopies = bookCopies.Where(bc => bc.LibraryId == query.LibraryId.Value);
        }

        if (query.BookId.HasValue)
        {
            bookCopies = bookCopies.Where(bc => bc.BookId == query.BookId.Value);
        }

        if (query.Status.HasValue)
        {
            bookCopies = bookCopies.Where(bc => bc.Status == query.Status.Value);
        }

        var totalCount = await bookCopies.CountAsync(cancellationToken);
        var items = await bookCopies
            .OrderBy(bc => bc.Barcode)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<BookCopy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.BookCopies.FirstOrDefaultAsync(bc => bc.Id == id, cancellationToken);

    public async Task AddAsync(BookCopy bookCopy, CancellationToken cancellationToken = default) =>
        await dbContext.BookCopies.AddAsync(bookCopy, cancellationToken);

    public void Update(BookCopy bookCopy) => dbContext.BookCopies.Update(bookCopy);

    public void Remove(BookCopy bookCopy) => dbContext.BookCopies.Remove(bookCopy);

    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.SaveChangesAsync(cancellationToken) >= 0;
}
