using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.BookCopies;

public interface IBookCopyService
{
    Task<PagedResult<BookCopyDto>> GetAllAsync(BookCopyQueryParameters query, CancellationToken cancellationToken = default);
    Task<BookCopyDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BookCopyDto> CreateAsync(CreateBookCopyDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, UpdateBookCopyDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
