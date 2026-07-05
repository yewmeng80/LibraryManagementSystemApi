using LibraryManagementSystemApi.Application.BookLoans;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public class BookLoanRepository(ApplicationDbContext dbContext) : IBookLoanRepository
{
    public async Task<(List<BookLoan> Items, int TotalCount)> GetAllAsync(BookLoanQueryParameters query, CancellationToken cancellationToken = default)
    {
        var bookLoans = dbContext.BookLoans.AsNoTracking().AsQueryable();

        if (query.MemberId.HasValue)
        {
            bookLoans = bookLoans.Where(bl => bl.MemberId == query.MemberId.Value);
        }

        if (query.BookCopyId.HasValue)
        {
            bookLoans = bookLoans.Where(bl => bl.BookCopyId == query.BookCopyId.Value);
        }

        if (query.IsReturned.HasValue)
        {
            bookLoans = query.IsReturned.Value
                ? bookLoans.Where(bl => bl.ReturnedAtUtc != null)
                : bookLoans.Where(bl => bl.ReturnedAtUtc == null);
        }

        var totalCount = await bookLoans.CountAsync(cancellationToken);
        var items = await bookLoans
            .OrderByDescending(bl => bl.LoanDate)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<BookLoan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.BookLoans.FirstOrDefaultAsync(bl => bl.Id == id, cancellationToken);

    public async Task AddAsync(BookLoan bookLoan, CancellationToken cancellationToken = default) =>
        await dbContext.BookLoans.AddAsync(bookLoan, cancellationToken);

    public void Update(BookLoan bookLoan) => dbContext.BookLoans.Update(bookLoan);

    public void Remove(BookLoan bookLoan) => dbContext.BookLoans.Remove(bookLoan);

    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.SaveChangesAsync(cancellationToken) >= 0;
}
