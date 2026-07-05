using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.BookLoans;

public interface IBookLoanService
{
    Task<PagedResult<BookLoanDto>> GetAllAsync(BookLoanQueryParameters query, CancellationToken cancellationToken = default);
    Task<BookLoanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BookLoanDto> CreateAsync(CreateBookLoanDto dto, CancellationToken cancellationToken = default);
    Task<bool> ReturnAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
