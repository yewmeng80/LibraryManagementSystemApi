using LibraryManagementSystemApi.Application.Books;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public class BookRepository(ApplicationDbContext dbContext) : IBookRepository
{
    public async Task<(List<Book> Items, int TotalCount)> GetAllAsync(BookQueryParameters query, CancellationToken cancellationToken = default)
    {
        var books = dbContext.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Title))
        {
            books = books.Where(b => b.Title.Contains(query.Title));
        }

        if (!string.IsNullOrWhiteSpace(query.Author))
        {
            books = books.Where(b => b.Author.Contains(query.Author));
        }

        if (!string.IsNullOrWhiteSpace(query.Isbn))
        {
            books = books.Where(b => b.Isbn.Contains(query.Isbn));
        }

        var totalCount = await books.CountAsync(cancellationToken);
        var items = await books
            .OrderBy(b => b.Title)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task AddAsync(Book book, CancellationToken cancellationToken = default) =>
        await dbContext.Books.AddAsync(book, cancellationToken);

    public void Update(Book book) => dbContext.Books.Update(book);

    public void Remove(Book book) => dbContext.Books.Remove(book);

    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.SaveChangesAsync(cancellationToken) >= 0;
}
