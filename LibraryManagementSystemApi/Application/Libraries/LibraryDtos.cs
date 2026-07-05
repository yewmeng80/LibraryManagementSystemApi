namespace LibraryManagementSystemApi.Application.Libraries;

public record LibraryDto(
    Guid Id,
    string Name,
    string Address,
    string Phone,
    Guid CreatedBy,
    DateTime CreatedAtUtc,
    Guid LastModifiedBy,
    DateTime LastModifiedAtUtc);

public record CreateLibraryDto(string Name, string Address, string Phone);

public record UpdateLibraryDto(string Name, string Address, string Phone);
