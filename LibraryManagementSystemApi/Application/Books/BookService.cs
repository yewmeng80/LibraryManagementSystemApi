using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Repositories;

namespace LibraryManagementSystemApi.Application.Books;

public class BookService(IBookRepository repository) : IBookService
{
    public async Task<PagedResult<BookDto>> GetAllAsync(BookQueryParameters query, CancellationToken cancellationToken = default)
    {
        var (books, totalCount) = await repository.GetAllAsync(query, cancellationToken);
        return new PagedResult<BookDto>(books.Select(ToDto).ToList(), totalCount, query.Page, query.PageSize);
    }

    public async Task<BookDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await repository.GetByIdAsync(id, cancellationToken);
        return book is null ? null : ToDto(book);
    }

    public async Task<BookDto> CreateAsync(CreateBookDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Isbn))
        {
            throw new ArgumentException("ISBN cannot be null or empty.");
        }

        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Isbn = dto.Isbn
        };

        await repository.AddAsync(book, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return ToDto(book);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateBookDto dto, CancellationToken cancellationToken = default)
    {
        var book = await repository.GetByIdAsync(id, cancellationToken);
        if (book is null)
        {
            return false;
        }

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.Isbn = dto.Isbn;

        repository.Update(book);
        return await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await repository.GetByIdAsync(id, cancellationToken);
        if (book is null)
        {
            return false;
        }

        repository.Remove(book);
        return await repository.SaveChangesAsync(cancellationToken);
    }

    private static BookDto ToDto(Book book) =>
        new(book.Id, book.Title, book.Author, book.Isbn, book.CreatedBy, book.CreatedAtUtc, book.LastModifiedBy, book.LastModifiedAtUtc);
}
