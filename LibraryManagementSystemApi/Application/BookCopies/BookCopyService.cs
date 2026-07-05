using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Repositories;

namespace LibraryManagementSystemApi.Application.BookCopies;

public class BookCopyService(
    IBookCopyRepository bookCopyRepository,
    ILibraryRepository libraryRepository,
    IBookRepository bookRepository) : IBookCopyService
{
    public async Task<PagedResult<BookCopyDto>> GetAllAsync(BookCopyQueryParameters query, CancellationToken cancellationToken = default)
    {
        var (bookCopies, totalCount) = await bookCopyRepository.GetAllAsync(query, cancellationToken);
        return new PagedResult<BookCopyDto>(bookCopies.Select(ToDto).ToList(), totalCount, query.Page, query.PageSize);
    }

    public async Task<BookCopyDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bookCopy = await bookCopyRepository.GetByIdAsync(id, cancellationToken);
        return bookCopy is null ? null : ToDto(bookCopy);
    }

    public async Task<BookCopyDto> CreateAsync(CreateBookCopyDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Barcode))
        {
            throw new ArgumentException("Barcode cannot be null or empty.");
        }

        var library = await libraryRepository.GetByIdAsync(dto.LibraryId, cancellationToken)
            ?? throw new ArgumentException($"Library '{dto.LibraryId}' was not found.");

        var book = await bookRepository.GetByIdAsync(dto.BookId, cancellationToken)
            ?? throw new ArgumentException($"Book '{dto.BookId}' was not found.");

        var bookCopy = new BookCopy
        {
            LibraryId = library.Id,
            BookId = book.Id,
            Barcode = dto.Barcode
        };

        await bookCopyRepository.AddAsync(bookCopy, cancellationToken);
        await bookCopyRepository.SaveChangesAsync(cancellationToken);

        return ToDto(bookCopy);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateBookCopyDto dto, CancellationToken cancellationToken = default)
    {
        var bookCopy = await bookCopyRepository.GetByIdAsync(id, cancellationToken);
        if (bookCopy is null)
        {
            return false;
        }

        bookCopy.Barcode = dto.Barcode;
        bookCopy.Status = dto.Status;

        bookCopyRepository.Update(bookCopy);
        return await bookCopyRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bookCopy = await bookCopyRepository.GetByIdAsync(id, cancellationToken);
        if (bookCopy is null)
        {
            return false;
        }

        bookCopyRepository.Remove(bookCopy);
        return await bookCopyRepository.SaveChangesAsync(cancellationToken);
    }

    private static BookCopyDto ToDto(BookCopy bookCopy) =>
        new(bookCopy.Id, bookCopy.LibraryId, bookCopy.BookId, bookCopy.Barcode, bookCopy.Status,
            bookCopy.CreatedBy, bookCopy.CreatedAtUtc, bookCopy.LastModifiedBy, bookCopy.LastModifiedAtUtc);
}
