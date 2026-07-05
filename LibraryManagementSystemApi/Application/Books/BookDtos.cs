namespace LibraryManagementSystemApi.Application.Books;

public record BookDto(
    Guid Id,
    string Title,
    string Author,
    string Isbn,
    Guid CreatedBy,
    DateTime CreatedAtUtc,
    Guid LastModifiedBy,
    DateTime LastModifiedAtUtc);

public record CreateBookDto(string Title, string Author, string Isbn);

public record UpdateBookDto(string Title, string Author, string Isbn);
