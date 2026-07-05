using LibraryManagementSystemApi.Domain.Enums;

namespace LibraryManagementSystemApi.Application.BookCopies;

public record BookCopyDto(
    Guid Id,
    Guid LibraryId,
    Guid BookId,
    string Barcode,
    BookCopyStatus Status,
    Guid CreatedBy,
    DateTime CreatedAtUtc,
    Guid LastModifiedBy,
    DateTime LastModifiedAtUtc);

public record CreateBookCopyDto(Guid LibraryId, Guid BookId, string Barcode);

public record UpdateBookCopyDto(string Barcode, BookCopyStatus Status);
