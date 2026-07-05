using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Domain.Enums;
using LibraryManagementSystemApi.Infrastructure.Repositories;

namespace LibraryManagementSystemApi.Application.BookLoans;

public class BookLoanService(
    IBookLoanRepository bookLoanRepository,
    IBookCopyRepository bookCopyRepository,
    IMemberRepository memberRepository) : IBookLoanService
{
    public async Task<PagedResult<BookLoanDto>> GetAllAsync(BookLoanQueryParameters query, CancellationToken cancellationToken = default)
    {
        var (bookLoans, totalCount) = await bookLoanRepository.GetAllAsync(query, cancellationToken);
        return new PagedResult<BookLoanDto>(bookLoans.Select(ToDto).ToList(), totalCount, query.Page, query.PageSize);
    }

    public async Task<BookLoanDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bookLoan = await bookLoanRepository.GetByIdAsync(id, cancellationToken);
        return bookLoan is null ? null : ToDto(bookLoan);
    }

    public async Task<BookLoanDto> CreateAsync(CreateBookLoanDto dto, CancellationToken cancellationToken = default)
    {
        _ = await memberRepository.GetByIdAsync(dto.MemberId, cancellationToken)
            ?? throw new ArgumentException($"Member '{dto.MemberId}' was not found.");

        var bookCopy = await bookCopyRepository.GetByIdAsync(dto.BookCopyId, cancellationToken)
            ?? throw new ArgumentException($"Book copy '{dto.BookCopyId}' was not found.");

        if (bookCopy.Status != BookCopyStatus.Available)
        {
            throw new InvalidOperationException($"Book copy '{dto.BookCopyId}' is not available for loan (current status: {bookCopy.Status}).");
        }

        var bookLoan = new BookLoan
        {
            MemberId = dto.MemberId,
            BookCopyId = dto.BookCopyId,
            LoanDate = DateTime.UtcNow,
            DueDate = dto.DueDate,
            ReturnedAtUtc = null
        };

        bookCopy.Status = BookCopyStatus.Borrowed;
        bookCopyRepository.Update(bookCopy);

        await bookLoanRepository.AddAsync(bookLoan, cancellationToken);
        await bookLoanRepository.SaveChangesAsync(cancellationToken);

        return ToDto(bookLoan);
    }

    public async Task<bool> ReturnAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bookLoan = await bookLoanRepository.GetByIdAsync(id, cancellationToken);
        if (bookLoan is null)
        {
            return false;
        }

        if (bookLoan.ReturnedAtUtc is not null)
        {
            throw new InvalidOperationException($"Book loan '{id}' has already been returned.");
        }

        var bookCopy = await bookCopyRepository.GetByIdAsync(bookLoan.BookCopyId, cancellationToken)
            ?? throw new InvalidOperationException($"Book copy '{bookLoan.BookCopyId}' was not found.");

        bookLoan.ReturnedAtUtc = DateTime.UtcNow;
        bookCopy.Status = BookCopyStatus.Available;

        bookLoanRepository.Update(bookLoan);
        bookCopyRepository.Update(bookCopy);

        return await bookLoanRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bookLoan = await bookLoanRepository.GetByIdAsync(id, cancellationToken);
        if (bookLoan is null)
        {
            return false;
        }

        bookLoanRepository.Remove(bookLoan);
        return await bookLoanRepository.SaveChangesAsync(cancellationToken);
    }

    private static BookLoanDto ToDto(BookLoan bookLoan) =>
        new(bookLoan.Id, bookLoan.MemberId, bookLoan.BookCopyId, bookLoan.LoanDate, bookLoan.DueDate, bookLoan.ReturnedAtUtc,
            bookLoan.CreatedBy, bookLoan.CreatedAtUtc, bookLoan.LastModifiedBy, bookLoan.LastModifiedAtUtc);
}
