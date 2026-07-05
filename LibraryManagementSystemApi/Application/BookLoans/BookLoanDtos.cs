namespace LibraryManagementSystemApi.Application.BookLoans;

public record BookLoanDto(
    Guid Id,
    Guid MemberId,
    Guid BookCopyId,
    DateTime LoanDate,
    DateTime DueDate,
    DateTime? ReturnedAtUtc,
    Guid CreatedBy,
    DateTime CreatedAtUtc,
    Guid LastModifiedBy,
    DateTime LastModifiedAtUtc);

public record CreateBookLoanDto(Guid MemberId, Guid BookCopyId, DateTime DueDate);
