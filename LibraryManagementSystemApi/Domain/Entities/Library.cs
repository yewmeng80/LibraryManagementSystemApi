using LibraryManagementSystemApi.Domain.Common;

namespace LibraryManagementSystemApi.Domain.Entities;

public class Library : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
}
