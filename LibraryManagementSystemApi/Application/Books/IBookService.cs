using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.Books;

public interface IBookService
{
    Task<PagedResult<BookDto>> GetAllAsync(BookQueryParameters query, CancellationToken cancellationToken = default);
    Task<BookDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BookDto> CreateAsync(CreateBookDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, UpdateBookDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
