using LibraryManagementSystemApi.Application.BookLoans;
using LibraryManagementSystemApi.Domain.Entities;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public interface IBookLoanRepository
{
    Task<(List<BookLoan> Items, int TotalCount)> GetAllAsync(BookLoanQueryParameters query, CancellationToken cancellationToken = default);
    Task<BookLoan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(BookLoan bookLoan, CancellationToken cancellationToken = default);
    void Update(BookLoan bookLoan);
    void Remove(BookLoan bookLoan);
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
}
