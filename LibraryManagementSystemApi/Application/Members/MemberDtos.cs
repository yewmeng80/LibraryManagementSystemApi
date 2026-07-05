namespace LibraryManagementSystemApi.Application.Members;

public record MemberDto(
    Guid Id,
    string FullName,
    string Email,
    string MembershipNo,
    Guid CreatedBy,
    DateTime CreatedAtUtc,
    Guid LastModifiedBy,
    DateTime LastModifiedAtUtc);

public record CreateMemberDto(string FullName, string Email, string MembershipNo);

public record UpdateMemberDto(string FullName, string Email, string MembershipNo);
