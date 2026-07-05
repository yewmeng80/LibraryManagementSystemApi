using LibraryManagementSystemApi.Domain.Common;

namespace LibraryManagementSystemApi.Domain.Entities;

public class Member : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MembershipNo { get; set; } = string.Empty;

    public ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();
}
